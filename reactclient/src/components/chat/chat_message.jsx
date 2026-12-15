import styles from './chat_message.module.css';

import AdaptiveCardView from './adaptive_card_view';
import PokeBall from '../poke_ball';

function ChatMessage({ message, onSend }) {

    if (message.sender === 'user') {
        return (
            <div className={styles.userRow}>
                <div className={styles.userBubble}>{message.text}</div>
            </div>
        );
    }

    return (
        <div className={styles.botRow}>
            <div className={styles.avatar}>
                <PokeBall size={26} />
            </div>

            {message.adaptiveCard ? (
                <div className={styles.card}>
                    <AdaptiveCardView cardJson={message.adaptiveCard} onSend={onSend} />
                </div>
            ) : (
                <div className={message.error ? styles.errorBubble : styles.botBubble}>
                    {message.text}
                </div>
            )}
        </div>
    );
}

export default ChatMessage;
