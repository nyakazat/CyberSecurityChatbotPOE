namespace CyberSecurityChatbot2.Services
{
    public class SentimentService
    {
        public string GetMood(string text)
        {
            text = text.ToLower();

            if (text.Contains("worried") ||
                text.Contains("scared") ||
                text.Contains("afraid") ||
                text.Contains("nervous"))
                return "anxious";

            if (text.Contains("angry") ||
                text.Contains("frustrated") ||
                text.Contains("annoyed"))
                return "frustrated";

            if (text.Contains("confused") ||
                text.Contains("help") ||
                text.Contains("don't understand"))
                return "confused";

            return "neutral";
        }
    }
}