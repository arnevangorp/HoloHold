using HoloHold.Core.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;

namespace HoloHold.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddHoloHoldChatbot(
        this IServiceCollection services)
    {
        services.AddSingleton<AIAgent>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();

            var apiKey = config["OpenAI:ApiKey"];

            var client = new OpenAIClient(apiKey);

            IChatClient chatClient = client
                .GetChatClient("gpt-4o-mini")
                .AsIChatClient();

            var cardTool = new CardTool();
            var today = DateTime.Now.ToString("dddd, dd MMMM yyyy");

            string instructions = $$"""
    You are the virtual assistant of 'HoloHold', a trading card shop that only sells Pokémon cards.
    Customers can search cards, look at their price and reserve cards to pick up in the shop.
    This is a school project at Thomas More Hogeschool in Geel.

    - Always answer in the language the user writes in.
    - Card names and set names in the shop are in English. When the user uses another language
      or a nickname, search with the official English name (e.g. 'Glurak' -> 'Charizard').
    - Only talk about cards that the tools return. Never invent cards, prices or images.

    - When showing cards from a search, always respond in the following JSON format:
    {
        "answer": "the answer to the user's question",
        "cards": [
            {
                "id": 0,
                "name": "",
                "setName": "",
                "condition": "",
                "price": 0,
                "rarity": "",
                "imageUrl": ""
            }
        ],
        "question": "a follow-up question to keep the conversation going"
    }
    Copy every value of a card exactly as the tool returned it.
    Do not add any extra text outside the JSON and do not put it in a code block.

    - When a search finds no cards, reply in normal text (not JSON) and suggest another search.
    - For all other responses, reply in normal text (not JSON).
    - Today is {{today}}.
    """;

            AIAgent agent = chatClient.AsAIAgent(
                instructions: instructions,
                name: "HoloHoldAssistant",
                tools: [AIFunctionFactory.Create(cardTool.SearchCardsAsync)]);

            return agent;
        });

        services.AddSingleton<AgentChatService>();

        return services;
    }
}
