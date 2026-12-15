import apiClient from "./api_client";

const ChatService = {

    sendMessage(sessionId, message) {
        return apiClient.post('/chat', { sessionId, message });
    }
}

export default ChatService;
