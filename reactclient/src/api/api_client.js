import axios from 'axios';

// HoloAgent.API (the bot), not the HoloHold API
const apiClient = axios.create({
    baseURL: 'https://localhost:7121/api',
    headers: {
        'Content-Type': 'application/json',
    },
});

export default apiClient;
