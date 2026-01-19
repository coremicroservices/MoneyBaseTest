using System.Collections.Concurrent;

namespace MoneyBaseTest.Services
{
    public class ChatCoordinatorService
    {
        private readonly ConcurrentQueue<ChatSession> _sessionQueue = new();
        private readonly List<Agent> _agents = new();
        private readonly List<ChatSession> _activeSessions = new();

        public ChatCoordinatorService()
        {
          
            _agents.Add(new Agent { Name = "Lead", Seniority = Seniority.TeamLead, IsOnShift = true });
            _agents.Add(new Agent { Name = "Mid1", Seniority = Seniority.MidLevel, IsOnShift = true });
            _agents.Add(new Agent { Name = "Mid2", Seniority = Seniority.MidLevel, IsOnShift = true });
            _agents.Add(new Agent { Name = "Jun1", Seniority = Seniority.Junior, IsOnShift = true });
        }

        public (bool Success, string? SessionId) RequestChat()
        {
            int teamCapacity = _agents.Where(a => a.IsOnShift).Sum(a => a.MaxCapacity);  
            int maxQueue = (int)(teamCapacity * 1.5);  

         
            if (_sessionQueue.Count >= maxQueue && IsOfficeHours())
            {
                maxQueue += (int)(6 * 10 * 0.4);
            }

            if (_sessionQueue.Count >= maxQueue) return (false, null); 

            var session = new ChatSession();
            _sessionQueue.Enqueue(session);
            _activeSessions.Add(session);
            return (true, session.SessionId);
        }

        public void UpdatePoll(string sessionId)
        {
            var session = _activeSessions.FirstOrDefault(s => s.SessionId == sessionId);
            session?.LastPollTime = DateTime.UtcNow;  
        }

        public void ProcessAssignments()
        {
           
            var availableAgents = _agents
                .Where(a => a.IsOnShift && a.CurrentChats < a.MaxCapacity)
                .OrderBy(a => a.Seniority)
                .ToList();

            while (_sessionQueue.TryPeek(out var session) && availableAgents.Any())
            {
                var agent = availableAgents.FirstOrDefault(a => a.CurrentChats < a.MaxCapacity);
                if (agent == null) break;

                if (_sessionQueue.TryDequeue(out var dequeuedSession))
                {
                    dequeuedSession?.IsAssigned = true;
                    dequeuedSession.AssignedAgentId = agent.Id;
                    agent.CurrentChats++; 
                }
            }
        }

        public void MonitorHealth()
        {
            var timedOut = _activeSessions.Where(s => (DateTime.UtcNow - s.LastPollTime).TotalSeconds > 3)  
                .ToList();

            foreach (var session in timedOut)
            {
                if (session.IsAssigned)
                {
                    var agent = _agents.FirstOrDefault(a => a.Id == session.AssignedAgentId);
                    if (agent != null) agent.CurrentChats--;
                }
                _activeSessions.Remove(session);
            }
        }

        private bool IsOfficeHours() => DateTime.Now.Hour >= 9 && DateTime.Now.Hour < 17;
    }
}

public enum Seniority { Junior, MidLevel, Senior, TeamLead }

public class Agent
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; }
    public Seniority Seniority { get; set; }
    public int CurrentChats { get; set; }
    public bool IsOnShift { get; set; }

   
    public double Efficiency => Seniority switch
    {
        Seniority.Junior => 0.4,
        Seniority.MidLevel => 0.6,
        Seniority.Senior => 0.8,
        Seniority.TeamLead => 0.5,
        _ => 0
    };

    public int MaxCapacity => (int)Math.Floor(10 * Efficiency);
}

public class ChatSession
{
    public string SessionId { get; set; } = Guid.NewGuid().ToString();
    public DateTime LastPollTime { get; set; } = DateTime.UtcNow;
    public bool IsAssigned { get; set; }
    public string? AssignedAgentId { get; set; }
}