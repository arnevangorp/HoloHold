import { useEffect, useRef } from 'react';

import styles from './message_list.module.css';

import WelcomeMessage from './welcome_message';
import ChatMessage from './chat_message';
import PokeBall from '../poke_ball';

function TypingIndicator() {
    return (
        <div className={styles.typing}>
            <PokeBall size={22} spinning />
            <span>De assistent zoekt in de kaartenkast...</span>
        </div>
    );
}

function MessageList({ messages, loading, onSend }) {
    const listRef = useRef(null);

    // Always scroll to the newest message
    useEffect(() => {
        if (listRef.current) {
            listRef.current.scrollTop = listRef.current.scrollHeight;
        }
    }, [messages, loading]);

    return (
        <div className={styles.list} ref={listRef}>
            <WelcomeMessage onSend={onSend} />

            {messages.map((message, index) => (
                <ChatMessage key={index} message={message} onSend={onSend} />
            ))}

            {loading && <TypingIndicator />}
        </div>
    );
}

export default MessageList;
