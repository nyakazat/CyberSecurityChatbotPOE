using CyberSecurityChatbotPOE;

namespace CyberSecurityChatbot2.Services
{
    public class ChatService
    {
        public string GetResponse(string input, string mood, MemoryService memory)
        {
            input = input.ToLower();

            string response;

            if (input.Contains("password"))
            {
                memory.LastTopic = "Passwords";
                response = "Use strong passwords with uppercase letters, lowercase letters, numbers and symbols.";
            }
            else if (input.Contains("phishing"))
            {
                memory.LastTopic = "Phishing";
                response = "Phishing tricks people into revealing passwords or personal information through fake emails and websites.";
            }
            else if (input.Contains("malware"))
            {
                memory.LastTopic = "Malware";
                response = "Malware is malicious software that can damage your computer or steal your information.";
            }
            else if (input.Contains("virus"))
            {
                memory.LastTopic = "Virus";
                response = "Computer viruses spread between files and devices. Always keep antivirus software updated.";
            }
            else if (input.Contains("vpn"))
            {
                memory.LastTopic = "VPN";
                response = "A VPN encrypts your internet traffic and helps protect your online privacy.";
            }
            else if (input.Contains("2fa") || input.Contains("two factor"))
            {
                memory.LastTopic = "2FA";
                response = "Two-Factor Authentication provides an extra layer of protection for your accounts.";
            }
            else if (input.Contains("ransomware"))
            {
                memory.LastTopic = "Ransomware";
                response = "Ransomware encrypts your files and demands money before restoring access.";
            }
            else if (input.Contains("social engineering"))
            {
                memory.LastTopic = "Social Engineering";
                response = "Social engineering manipulates people into revealing confidential information.";
            }
            else if (input.Contains("hello") || input.Contains("hi"))
            {
                response = $"Hello {memory.UserName}! How can I help you today?";
            }
            else
            {
                response = "I can help with passwords, phishing, malware, ransomware, VPNs, scams, social engineering and online safety.";
            }

            switch (mood)
            {
                case "anxious":
                    response = "Don't worry. " + response;
                    break;

                case "frustrated":
                    response = "I understand. " + response;
                    break;

                case "confused":
                    response = "Let me explain. " + response;
                    break;
            }

            return response;
        }
    }
}