using System.Collections.Generic;
using CyberSecurityChatbot2.Models;

namespace CyberSecurityChatbot2.Services
{
    public class QuizService
    {
        public List<QuizQuestion> Questions { get; } = new()
        {
            new QuizQuestion
            {
                Question = "What does VPN stand for?",
                OptionA = "Virtual Private Network",
                OptionB = "Verified Public Network",
                OptionC = "Virtual Personal Network",
                OptionD = "Very Protected Network",
                CorrectAnswer = "A"
            },

            new QuizQuestion
            {
                Question = "Which password is the strongest?",
                OptionA = "123456",
                OptionB = "Password",
                OptionC = "P@ssw0rd123!",
                OptionD = "abcdef",
                CorrectAnswer = "C"
            },

            new QuizQuestion
            {
                Question = "What is phishing?",
                OptionA = "A type of fishing",
                OptionB = "A cyber attack that tricks people into revealing information",
                OptionC = "An antivirus",
                OptionD = "A firewall",
                CorrectAnswer = "B"
            },

            new QuizQuestion
            {
                Question = "Which one is malware?",
                OptionA = "Virus",
                OptionB = "Microsoft Word",
                OptionC = "Chrome",
                OptionD = "Windows Update",
                CorrectAnswer = "A"
            },

            new QuizQuestion
            {
                Question = "What does 2FA stand for?",
                OptionA = "Two File Access",
                OptionB = "Two Factor Authentication",
                OptionC = "Two Folder Access",
                OptionD = "Second Firewall Access",
                CorrectAnswer = "B"
            },

            new QuizQuestion
            {
                Question = "Ransomware usually...",
                OptionA = "Encrypts your files for money",
                OptionB = "Makes your PC faster",
                OptionC = "Deletes Windows",
                OptionD = "Creates backups",
                CorrectAnswer = "A"
            },

            new QuizQuestion
            {
                Question = "What should you do before clicking a suspicious email link?",
                OptionA = "Click immediately",
                OptionB = "Verify the sender",
                OptionC = "Forward it to everyone",
                OptionD = "Ignore antivirus warnings",
                CorrectAnswer = "B"
            },

            new QuizQuestion
            {
                Question = "Which is safest on public Wi-Fi?",
                OptionA = "Using a VPN",
                OptionB = "Sharing passwords",
                OptionC = "Disabling antivirus",
                OptionD = "Downloading unknown files",
                CorrectAnswer = "A"
            },

            new QuizQuestion
            {
                Question = "Social engineering attacks target...",
                OptionA = "Computer hardware",
                OptionB = "People",
                OptionC = "Printers",
                OptionD = "Servers only",
                CorrectAnswer = "B"
            },

            new QuizQuestion
            {
                Question = "What is identity theft?",
                OptionA = "Stealing someone's personal information",
                OptionB = "Repairing computers",
                OptionC = "Changing passwords",
                OptionD = "Creating software",
                CorrectAnswer = "A"
            }
        };

        public int CurrentQuestionIndex { get; private set; }

        public int Score { get; private set; }

        public QuizQuestion GetCurrentQuestion()
        {
            return Questions[CurrentQuestionIndex];
        }

        public bool CheckAnswer(string answer)
        {
            bool correct = Questions[CurrentQuestionIndex]
                .CorrectAnswer.Equals(answer,
                System.StringComparison.OrdinalIgnoreCase);

            if (correct)
                Score++;

            CurrentQuestionIndex++;

            return correct;
        }

        public bool HasMoreQuestions()
        {
            return CurrentQuestionIndex < Questions.Count;
        }

        public void ResetQuiz()
        {
            CurrentQuestionIndex = 0;
            Score = 0;
        }
    }
}