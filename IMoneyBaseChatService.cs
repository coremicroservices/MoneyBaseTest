using System.Collections.Concurrent;

namespace MoneyBaseTest
{
    public interface IMoneyBaseChatService
    {
        string TryEnqueueSession(out string sessionId);
        bool RecordPoll(string sessionId);
        string GetAssignment(string sessionId);
    }
    public class MoneyBaseChatService: IMoneyBaseChatService
    {
        // Thread-safe dictionary to track sessions and their last poll time
        private static readonly ConcurrentDictionary<string, ChatSession> _sessions = new();
        const int MaxCapacity = 5;
        public string TryEnqueueSession(out string sessionId)
        {
            sessionId = Guid.NewGuid().ToString();

            // Logic: Check capacity vs queue length (referencing logic from previous step)
            bool canQueue = CheckCurrentCapacity();

            if (!canQueue) return "NOK";

            var newSession = new ChatSession
            {
                SessionId = sessionId,
                LastPollTime = DateTime.UtcNow
            };

            _sessions.TryAdd(sessionId, newSession);
            return "OK";
        }

        public bool RecordPoll(string sessionId)
        {
            if (_sessions.TryGetValue(sessionId, out var session))
            {
                session.LastPollTime = DateTime.UtcNow;
                session.MissedPolls = 0; // Reset missed polls on successful hit
                return true;
            }
            return false;
        }

        public string GetAssignment(string sessionId)
        {
            _sessions.TryGetValue(sessionId, out var session);
            return session?.AssignedAgentId; // Returns null if not yet assigned
        }

        private bool CheckCurrentCapacity()
        {
            // Placeholder for the capacity math: (Total Seniority * 1.5)
            return _sessions.Count < MaxCapacity;
        }
    }
    public class ChatSession
    {
        public string SessionId { get; set; } = Guid.NewGuid().ToString();
        public DateTime LastPollTime { get; set; }
        public int MissedPolls { get; set; }
        public string AssignedAgentId { get; set; }
        public bool IsAssigned { get; internal set; }
    }
}
