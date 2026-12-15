import { useEffect, useRef } from 'react';
import * as AdaptiveCards from 'adaptivecards';

// Text colors that every container style uses (default text, subtle text and the named colors)
const foregroundColors = {
    default: { default: '#e8eaf6', subtle: '#a3abd0' },
    accent: { default: '#ffcb05', subtle: '#d9ad04' },
    good: { default: '#4ade9b', subtle: '#34b37b' },
    warning: { default: '#ffb347', subtle: '#e09a35' },
    attention: { default: '#ff6b6b', subtle: '#ee1515' },
    light: { default: '#ffffff', subtle: '#e8eaf6' },
    dark: { default: '#0d1020', subtle: '#161b30' }
};

// Colors of the HoloHold theme for the Adaptive Card renderer
const hostConfig = new AdaptiveCards.HostConfig({
    fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
    fontSizes: { small: 12, default: 14, medium: 16, large: 20, extraLarge: 28 },
    fontWeights: { lighter: 300, default: 400, bolder: 700 },
    spacing: { small: 6, default: 10, medium: 16, large: 22, extraLarge: 30, padding: 16 },
    separator: { lineThickness: 1, lineColor: '#2a3258' },
    imageSizes: { small: 44, medium: 80, large: 160 },
    containerStyles: {
        // The card itself
        default: { backgroundColor: '#161b30', foregroundColors },
        // Headers, the pickup code ticket and the reservations
        emphasis: { backgroundColor: '#1e2542', foregroundColors },
        // Header after a successful reservation
        good: { backgroundColor: '#123326', foregroundColors },
        accent: { backgroundColor: '#1f2a66', foregroundColors },
        warning: { backgroundColor: '#3a2e10', foregroundColors },
        attention: { backgroundColor: '#3a1520', foregroundColors }
    },
    factSet: {
        title: { color: 'default', isSubtle: true, weight: 'default', size: 'default', wrap: true, maxWidth: 150 },
        value: { color: 'default', weight: 'bolder', size: 'default', wrap: true },
        spacing: 10
    },
    actions: {
        maxActions: 5,
        buttonSpacing: 8,
        spacing: 'default',
        showCard: { actionMode: 'inline', inlineTopMargin: 12 },
        actionsOrientation: 'horizontal',
        actionAlignment: 'left'
    }
});

// Renders an Adaptive Card once. Buttons (Action.Submit) send data.message as a new chat message,
// together with all data (the button's fields + the values of the inputs in a form).
function AdaptiveCardView({ cardJson, onSend }) {
    const cardRef = useRef(null);

    // Keep the latest onSend without rendering the card again on every new message
    const onSendRef = useRef(onSend);
    useEffect(() => {
        onSendRef.current = onSend;
    }, [onSend]);

    useEffect(() => {
        const card = new AdaptiveCards.AdaptiveCard();
        card.hostConfig = hostConfig;

        card.onExecuteAction = (action) => {
            if (action instanceof AdaptiveCards.OpenUrlAction) {
                window.open(action.url, '_blank');
            }
            else if (action instanceof AdaptiveCards.SubmitAction && action.data?.message) {
                onSendRef.current(action.data.message, action.data);
            }
        };

        card.parse(cardJson);
        const renderedCard = card.render();

        if (cardRef.current) {
            cardRef.current.innerHTML = ''; // prevent duplicates
            cardRef.current.appendChild(renderedCard);
        }
    }, [cardJson]);

    return <div ref={cardRef} />;
}

export default AdaptiveCardView;
