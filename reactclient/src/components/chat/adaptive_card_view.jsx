import { useEffect, useRef } from 'react';
import * as AdaptiveCards from 'adaptivecards';

// Colors of the HoloHold theme for the Adaptive Card renderer
const hostConfig = new AdaptiveCards.HostConfig({
    fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
    spacing: { small: 6, default: 10, medium: 16, large: 22, extraLarge: 30, padding: 16 },
    separator: { lineThickness: 1, lineColor: '#2a3258' },
    containerStyles: {
        default: {
            backgroundColor: '#161b30',
            foregroundColors: {
                default: { default: '#e8eaf6', subtle: '#9aa3c7' },
                accent: { default: '#ffcb05', subtle: '#c7a008' },
                good: { default: '#3ecf8e', subtle: '#2fa070' },
                warning: { default: '#ffcb05', subtle: '#c7a008' },
                attention: { default: '#ff5c5c', subtle: '#ee1515' },
                light: { default: '#ffffff', subtle: '#e8eaf6' },
                dark: { default: '#0d1020', subtle: '#161b30' }
            }
        },
        emphasis: {
            backgroundColor: '#1e2542',
            foregroundColors: {
                default: { default: '#e8eaf6', subtle: '#9aa3c7' },
                accent: { default: '#ffcb05', subtle: '#c7a008' },
                good: { default: '#3ecf8e', subtle: '#2fa070' }
            }
        }
    },
    factSet: {
        title: { color: 'accent', weight: 'bolder', size: 'default', wrap: true, maxWidth: 150 },
        value: { color: 'default', weight: 'default', size: 'default', wrap: true },
        spacing: 10
    },
    actions: {
        maxActions: 5,
        buttonSpacing: 8,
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
