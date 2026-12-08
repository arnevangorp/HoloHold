import React, { useState, useRef, useEffect } from "react";
import { v4 as uuidv4 } from "uuid";
import * as AdaptiveCards from "adaptivecards";

// Component om Adaptive Card netjes één keer te renderen
function AdaptiveCardComponent({ cardJson }) {
  const cardRef = useRef(null);

  useEffect(() => {
    const card = new AdaptiveCards.AdaptiveCard();
    card.parse(cardJson);
    const renderedCard = card.render();

    if (cardRef.current) {
      cardRef.current.innerHTML = ""; // voorkom duplicaten
      cardRef.current.appendChild(renderedCard);
    }
  }, [cardJson]);

  return <div ref={cardRef} />;
}

function App() {
  const [sessionId] = useState(uuidv4());
  const [messages, setMessages] = useState([]);
  const [input, setInput] = useState("");
  const chatBoxRef = useRef(null);

  async function sendMessage() {
    if (!input.trim()) return;

    const userMessage = { sender: "user", text: input };
    setMessages((prev) => [...prev, userMessage]);
    setInput("");

    const response = await fetch("https://city-strum-renovate.ngrok-free.dev/api/chat", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ sessionId, message: input }),
    });

    const data = await response.json();

    let botMessage;
    try {
      const cardJson = JSON.parse(data.reply);
      if (cardJson.type === "AdaptiveCard") {
        botMessage = { sender: "bot", adaptiveCard: cardJson };
      } else {
        botMessage = { sender: "bot", text: data.reply };
      }
    } catch {
      botMessage = { sender: "bot", text: data.reply };
    }

    setMessages((prev) => [...prev, botMessage]);
  }

  useEffect(() => {
    if (chatBoxRef.current) {
      chatBoxRef.current.scrollTop = chatBoxRef.current.scrollHeight;
    }
  }, [messages]);

  function renderMessage(message) {
    if (message.adaptiveCard) {
      return <AdaptiveCardComponent cardJson={message.adaptiveCard} />;
    } else {
      return message.text;
    }
  }

  return (
    <div style={styles.page}>
      <div style={styles.chatContainer}>
        <h2 style={styles.title}>Restaurant Chat Bot</h2>

        <div style={styles.chatBox} ref={chatBoxRef}>
          {messages.map((m, i) => (
            <div
              key={i}
              style={{
                ...styles.message,
                alignSelf: m.sender === "user" ? "flex-end" : "flex-start",
                backgroundColor: m.sender === "user" ? "#DCF8C6" : "#E9E9EB",
              }}
            >
              {renderMessage(m)}
            </div>
          ))}
        </div>

        <div style={styles.inputArea}>
          <input
            style={styles.input}
            value={input}
            onChange={(e) => setInput(e.target.value)}
            placeholder="Typ a message..."
            onKeyDown={(e) => e.key === "Enter" && sendMessage()}
          />
          <button style={styles.button} onClick={sendMessage}>
            Send
          </button>
        </div>
      </div>
    </div>
  );
}

const styles = {
  page: {
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    height: "100vh",
    width: "100vw",
    backgroundColor: "#f6f7fb",
    margin: 0,
  },
  chatContainer: {
    display: "flex",
    flexDirection: "column",
    width: "400px",
    height: "90vh",
    backgroundColor: "white",
    borderRadius: "12px",
    boxShadow: "0 4px 12px rgba(0,0,0,0.1)",
    overflow: "hidden",
  },
  title: {
    textAlign: "center",
    margin: "16px 0",
    fontSize: "18px",
    color: "#333",
  },
  chatBox: {
    flex: 1,
    display: "flex",
    flexDirection: "column",
    padding: "10px",
    overflowY: "auto",
    gap: "8px",
    whiteSpace: "pre-wrap",
  },
  message: {
    padding: "10px",
    borderRadius: "10px",
    maxWidth: "75%",
    wordWrap: "break-word",
  },
  inputArea: {
    display: "flex",
    padding: "10px",
    borderTop: "1px solid #ddd",
    backgroundColor: "#fafafa",
  },
  input: {
    flex: 1,
    padding: "10px",
    borderRadius: "5px",
    border: "1px solid #ccc",
    outline: "none",
  },
  button: {
    marginLeft: "10px",
    padding: "10px 15px",
    border: "none",
    borderRadius: "5px",
    backgroundColor: "#007BFF",
    color: "white",
    cursor: "pointer",
  },
};

export default App;
