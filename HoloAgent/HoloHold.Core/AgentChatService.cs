using Microsoft.Agents.AI;
using System.Collections.Concurrent;

namespace HoloHold.Core
{
    public class AgentChatService
    {
        private readonly AIAgent _agent;

        // One conversation (session) per SessionId, so the agent remembers what was said before
        private readonly ConcurrentDictionary<string, AgentSession> _sessions = new();

        public AgentChatService(AIAgent agent)
        {
            _agent = agent;
        }

        public async Task<string> GetChatResponseAsync(string sessionId, string userInput)
        {
            if (!_sessions.TryGetValue(sessionId, out var session))
            {
                session = await _agent.CreateSessionAsync();
                // GetOrAdd: two messages at the same time still share one session
                session = _sessions.GetOrAdd(sessionId, session);
            }

            var response = await _agent.RunAsync(userInput, session);
            return response.Text;
        }
    }
}
