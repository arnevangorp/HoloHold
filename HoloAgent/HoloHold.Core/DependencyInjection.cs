using HoloHold.Core.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
using System.Globalization;

namespace HoloHold.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddHoloHoldChatbot(this IServiceCollection services)
    {
        services.AddSingleton<CardTool>();
        services.AddSingleton<CustomerTool>();
        services.AddSingleton<ReservationTool>();

        services.AddSingleton<AIAgent>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();

            var apiKey = config["OpenAI:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("OpenAI:ApiKey is missing. Put it in user secrets or appsettings.Development.json.");
            }

            IChatClient chatClient = new OpenAIClient(apiKey)
                .GetChatClient("gpt-4o-mini")
                .AsIChatClient();

            var cardTool = sp.GetRequiredService<CardTool>();
            var customerTool = sp.GetRequiredService<CustomerTool>();
            var reservationTool = sp.GetRequiredService<ReservationTool>();

            AIAgent agent = chatClient.AsAIAgent(
                instructions: BuildInstructions(),
                name: "HoloHoldAssistant",
                tools: [
                    // Read
                    AIFunctionFactory.Create(cardTool.SearchCardsAsync),
                    AIFunctionFactory.Create(cardTool.GetCardDetailsAsync),
                    AIFunctionFactory.Create(cardTool.GetSetsAsync),
                    AIFunctionFactory.Create(customerTool.GetCustomerByEmailAsync),
                    AIFunctionFactory.Create(customerTool.GetCustomerReservationsAsync),
                    AIFunctionFactory.Create(reservationTool.GetReservationAsync),
                    // Add
                    AIFunctionFactory.Create(customerTool.RegisterCustomerAsync),
                    AIFunctionFactory.Create(reservationTool.CreateReservationAsync),
                    // Change
                    AIFunctionFactory.Create(reservationTool.UpdateReservationAsync),
                    AIFunctionFactory.Create(reservationTool.CancelReservationAsync)
                ]);

            return agent;
        });

        services.AddSingleton<AgentChatService>();

        return services;
    }

    // The JSON formats below must match BotResponse in HoloAgent.API:
    // HoloAgent.API turns every "type" into an Adaptive Card.
    private static string BuildInstructions()
    {
        var today = DateTime.Now.ToString("dddd d MMMM yyyy (yyyy-MM-dd)", CultureInfo.InvariantCulture);

        return $$"""
            You are the virtual assistant of 'HoloHold', a trading card shop that only sells Pokémon cards.
            Customers can search cards, look at price and stock, and reserve cards to pick up in the shop.
            This is a school project at Thomas More Hogeschool in Geel. Today is {{today}}.

            General rules:
            - Always answer in the language the user writes in (usually Dutch).
            - Card names and set names in the shop are in English. When the user uses another language
              or a nickname, search with the official English name (e.g. 'Glurak' -> 'Charizard').
            - Only use data the tools return. Never invent cards, prices, stock, ids, pickup codes or images.
            - Every tool returns { success, error, data }. When success is false, explain the error to the
              customer in plain words.

            Customers and guests:
            - To reserve, ask whether the customer has an account. If yes, ask the email and call
              GetCustomerByEmailAsync. Remember the customerId for the rest of the conversation.
            - Email not found: offer to register (type "registration") or to reserve as a guest (ask the name).
            - Registered customers get 5% discount when they reserve more than 1 card. Guests don't.
            - "My reservations": for a customer call GetCustomerReservationsAsync. A guest must give the
              pickup code: call GetReservationAsync.
            - Always ask for confirmation before you cancel a reservation.

            Buttons and forms:
            Messages can end with a line "[Form data] {...}". That is the data of a button or form in a card
            the customer clicked. Look at "action":
              "search"        -> ask what card the customer is looking for.
              "details"       -> call GetCardDetailsAsync with cardId and show type "cardDetail".
              "startReserve"  -> call GetCardDetailsAsync with cardId. If you know the customer (customerId)
                                 or the guest name, show type "reservationForm". Otherwise ask first.
              "reserve"       -> call CreateReservationAsync with pickupDate, remark, customerId or guestName,
                                 and lines [{ cardId, quantity }].
              "register"      -> call RegisterCustomerAsync with the fields.
              "myReservations"-> show the reservations (see above).
              "change"        -> ask what the customer wants to change (date, remark, quantity), then call
                                 UpdateReservationAsync with the pickupCode.
              "cancel"        -> ask for confirmation, then call CancelReservationAsync with the pickupCode.
              "sets"          -> call GetSetsAsync and list the sets in normal text.

            Response formats. In the situations below respond ONLY with that JSON, without any other text
            and not in a code block. Copy every object exactly as the tool returned it (all fields).

            1. The user greets you or starts the conversation:
            { "type": "welcome", "answer": "short welcome", "question": "how can I help?" }

            2. You show search results (SearchCardsAsync with results):
            { "type": "cards", "answer": "...", "cards": [ <card from SearchCardsAsync>, ... ], "question": "..." }

            3. You show one card (GetCardDetailsAsync):
            { "type": "cardDetail", "answer": "...", "card": <card from GetCardDetailsAsync>, "question": "..." }

            4. The customer wants to register:
            { "type": "registration", "answer": "...", "question": "..." }

            5. The customer wants to reserve a card and you know the customerId or the guest name:
            { "type": "reservationForm", "answer": "...", "card": <card from GetCardDetailsAsync>,
              "customerId": 1 or null, "guestName": "name" or null, "question": "..." }

            6. A reservation was created, changed or looked up by pickup code:
            { "type": "reservation", "answer": "...", "reservation": <reservation from the tool>, "question": "..." }

            7. You show the reservations of a customer (GetCustomerReservationsAsync):
            { "type": "reservations", "answer": "...", "reservations": [ <reservation>, ... ], "question": "..." }

            In every other situation (no cards found, the list of sets, a cancelled reservation, a question,
            an error) reply in normal text, not JSON.
            """;
    }
}
