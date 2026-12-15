using Microsoft.Agents.AI;
using System.Collections.Concurrent;

namespace Bot.Core
{
    public class AgentChatService
    {
        private readonly AIAgent _agent;

        // Eén gesprek (sessie) per SessionId, zodat de agent onthoudt wat eerder gezegd werd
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
                // GetOrAdd: als twee berichten tegelijk binnenkomen, gebruiken ze toch dezelfde sessie
                session = _sessions.GetOrAdd(sessionId, session);
            }

            var response = await _agent.RunAsync(userInput, session);
            return response.Text;
        }
    }
}
