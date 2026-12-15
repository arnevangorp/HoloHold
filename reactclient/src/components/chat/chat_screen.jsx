import { useState } from 'react';
import { v4 as uuidv4 } from 'uuid';

import styles from './chat_screen.module.css';

import Layout from '../layout_template';
import MessageList from './message_list';
import ChatInput from './chat_input';

import ChatService from '../../api/chat_service';

export default function ChatScreen() {

    // A new session on every page load: chats are not stored
    const [sessionId, setSessionId] = useState(uuidv4());
    const [messages, setMessages] = useState([]);
    const [loading, setLoading] = useState(false);

    const sendMessage = async (text, data) => {
        if (!text.trim() || loading) return;

        setMessages((prev) => [...prev, { sender: 'user', text }]);
        setLoading(true);

        try {
            const result = await ChatService.sendMessage(sessionId, text, data);
            setMessages((prev) => [...prev, toBotMessage(result.data.reply)]);
        }
        catch (error) {
            console.error(error);
            setMessages((prev) => [...prev, {
                sender: 'bot',
                error: true,
                text: 'Oeps, de assistent is even niet bereikbaar. Probeer het straks opnieuw.'
            }]);
        }
        finally {
            setLoading(false);
        }
    };

    const startNewChat = () => {
        setSessionId(uuidv4());
        setMessages([]);
    };

    return (
        <Layout onNewChat={startNewChat} onSend={sendMessage} busy={loading}>
            <div className={styles.chat}>
                <MessageList
                    messages={messages}
                    loading={loading}
                    onSend={sendMessage}
                />

                <ChatInput
                    disabled={loading}
                    onSend={sendMessage}
                />
            </div>
        </Layout>
    );
}

// The bot replies with plain text or with an Adaptive Card as a JSON string
function toBotMessage(reply) {
    try {
        const cardJson = JSON.parse(reply);
        if (cardJson.type === 'AdaptiveCard') {
            return { sender: 'bot', adaptiveCard: cardJson };
        }
    }
    catch {
        // not JSON: normal text
    }

    return { sender: 'bot', text: reply };
}
