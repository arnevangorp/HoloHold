import apiClient from "./api_client";

const ChatService = {

    // data: only for a clicked button or submitted form in an Adaptive Card
    sendMessage(sessionId, message, data) {
        return apiClient.post('/chat', { sessionId, message, data });
    }
}

export default ChatService;
