using CyberSecurityChatbot2.Models;

namespace CyberSecurityChatbot2.Services
{
    public class ActivityLogService
    {
        private readonly List<ActivityLogEntry> logs = new();

        public void Add(string action)
        {
            logs.Insert(0, new ActivityLogEntry
            {
                Timestamp = DateTime.Now,
                Action = action
            });
        }

        public List<ActivityLogEntry> GetLatest(int amount = 10)
        {
            return logs.Take(amount).ToList();
        }

        public List<ActivityLogEntry> GetAll()
        {
            return logs;
        }
    }
}