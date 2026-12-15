import { useState } from 'react';

import styles from './chat_input.module.css';

function ChatInput({ disabled, onSend }) {
    const [input, setInput] = useState('');

    const send = () => {
        if (!input.trim() || disabled) return;
        onSend(input);
        setInput('');
    };

    return (
        <div className={styles.inputArea}>
            <div className={styles.inputRow}>
                <input
                    className={styles.input}
                    value={input}
                    onChange={(e) => setInput(e.target.value)}
                    onKeyDown={(e) => e.key === 'Enter' && send()}
                    placeholder="Vraag naar een kaart, set of je reservatie..."
                />
                <button
                    className={styles.send}
                    onClick={send}
                    disabled={disabled || !input.trim()}
                    aria-label="Verstuur"
                >
                    <i className="bi bi-arrow-right" />
                </button>
            </div>
        </div>
    );
}

export default ChatInput;
