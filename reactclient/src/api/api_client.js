import axios from 'axios';

// HoloAgent.API (the bot), not the HoloHold API
const apiClient = axios.create({
    baseURL: 'https://city-strum-renovate.ngrok-free.dev/api',
    headers: {
        'Content-Type': 'application/json',
    },
});

export default apiClient;
