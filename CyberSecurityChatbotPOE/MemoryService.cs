namespace CyberSecurityChatbot2.Services
{
    public class MemoryService
    {
        public string UserName { get; private set; } = "";

        public bool HasName => !string.IsNullOrWhiteSpace(UserName);

        public string LastTopic { get; set; } = "";

        public void SetName(string name)
        {
            UserName = name;
        }
    }
}