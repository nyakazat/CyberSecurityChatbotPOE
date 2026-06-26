using System;

namespace CyberSecurityChatbot2.Models
{
    public class ActivityLogEntry
    {
        public DateTime Timestamp { get; set; }

        public string Action { get; set; } = "";

        public override string ToString()
        {
            return $"{Timestamp:G} - {Action}";
        }
    }
}