import { BrowserRouter, Routes, Route } from 'react-router-dom';

import ChatScreen from './components/chat/chat_screen';

function Main() {
    return (
        <Routes>
            <Route path={'/'} element={<ChatScreen />} />
        </Routes>
    );
}

function App() {
    return (
        <BrowserRouter>
            <Main />
        </BrowserRouter>
    )
}

export default App;
