using Microsoft.Agents.AI;
using System.Collections.Concurrent;

namespace HoloHold.Core
{
    public class AgentChatService
    {
        private readonly AIAgent _agent;

        private ConcurrentDictionary<string, AgentSession> _session = new();

        public AgentChatService(AIAgent agent)
        {
            _agent = agent;
        }

        public async Task<string> GetChatResponseAsync(
            string sessionId,
            string userInput)
        {
            AgentSession session;
            if (_session.ContainsKey(sessionId))
            {
                session = _session[sessionId];
            }
            else
            {
                session = await _agent.CreateSessionAsync();
                _session[sessionId] = session;
            }

            var response = await _agent.RunAsync(
                userInput, session);

            return response.Text;
        }
    }
}
