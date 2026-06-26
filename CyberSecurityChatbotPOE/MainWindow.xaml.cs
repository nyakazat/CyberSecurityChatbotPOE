using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using CyberSecurityChatbot2.Services;

namespace CyberSecurityChatbot2
{
    public partial class MainWindow : Window
    {
        // =========================
        // SERVICES
        // =========================
        MemoryService memory = new MemoryService();
        SentimentService sentiment = new SentimentService();
        ChatService chat = new ChatService();

        dynamic speaker;

        string userName = "";

        // =========================
        // QUIZ SYSTEM
        // =========================
        int quizIndex = 0;
        int quizScore = 0;
        bool quizActive = false;

        string[] quizQuestions =
        {
            "What does VPN stand for?",
            "What is phishing?",
            "Is password123 strong? (yes/no)",
            "What should you do if malware appears?"
        };

        string[] quizAnswers =
        {
            "virtual private network",
            "phishing",
            "no",
            "run antivirus"
        };

        // =========================
        // GAME SYSTEM
        // =========================
        int gameStep = 0;
        bool gameActive = false;

        string[] gameQuestions =
        {
            "You receive a suspicious email. Click link? (yes/no)",
            "Someone asks for your password. Give it? (yes/no)",
            "Login alert from unknown country. Ignore? (yes/no)"
        };

        string[] gameAnswers =
        {
            "no",
            "no",
            "no"
        };

        // =========================
        // INIT
        // =========================
        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += Window_Loaded;

            speaker = Activator.CreateInstance(
                Type.GetTypeFromProgID("SAPI.SpVoice"));
        }

        // =========================
        // LOADING SCREEN
        // =========================
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadingText.Text = "Booting system...";
            await Task.Delay(800);

            LoadingText.Text = "Loading security modules...";
            await Task.Delay(800);

            LoadingText.Text = "Starting AI engine...";
            await Task.Delay(800);

            LoadingText.Text = "Ready.";
            await Task.Delay(500);

            LoadingScreen.Visibility = Visibility.Collapsed;
            LoginScreen.Visibility = Visibility.Visible;
        }

        // =========================
        // LOGIN → OPTIONS PAGE
        // =========================
        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            userName = NameInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(userName))
                return;

            LoginScreen.Visibility = Visibility.Collapsed;
            OptionsScreen.Visibility = Visibility.Visible;

            AddMessage($"Bot: Welcome {userName}! Choose an option below.", false);
        }

        // =========================
        // BACK TO CHAT
        // =========================
        private void BackToChat_Click(object sender, RoutedEventArgs e)
        {
            OptionsScreen.Visibility = Visibility.Collapsed;
        }

        // =========================
        // OPTIONS BUTTONS
        // =========================

        private void StartQuiz_Click(object sender, RoutedEventArgs e)
        {
            OptionsScreen.Visibility = Visibility.Collapsed;

            quizActive = true;
            quizIndex = 0;
            quizScore = 0;

            AddMessage("Bot: Quiz started!", false);
            AskQuiz();
        }

        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            OptionsScreen.Visibility = Visibility.Collapsed;

            gameActive = true;
            gameStep = 0;

            AddMessage("Bot: Game started!", false);
            AskGame();
        }

        private void VpnInfo_Click(object sender, RoutedEventArgs e)
        {
            AddMessage("VPN encrypts your internet connection and hides your IP address.", false);
        }

        private void PhishingInfo_Click(object sender, RoutedEventArgs e)
        {
            AddMessage("Phishing is when attackers trick you into giving personal info like passwords.", false);
        }

        private void MalwareInfo_Click(object sender, RoutedEventArgs e)
        {
            AddMessage("Malware is harmful software that can steal or damage your data.", false);
        }

        private void PasswordInfo_Click(object sender, RoutedEventArgs e)
        {
            AddMessage("Strong passwords use letters, numbers, symbols and should not be reused.", false);
        }

        // =========================
        // CHAT INPUT
        // =========================
        private void Send_Click(object sender, RoutedEventArgs e)
        {
            string input = UserInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;

            AddMessage(input, true);
            UserInput.Clear();

            string lower = input.ToLower();

            // QUIZ ACTIVE
            if (quizActive)
            {
                HandleQuiz(input);
                return;
            }

            // GAME ACTIVE
            if (gameActive)
            {
                HandleGame(input);
                return;
            }

            // NORMAL CHAT
            string mood = sentiment.GetMood(input);
            string response = chat.GetResponse(lower, mood, memory);

            AddMessage($"{userName}, {response}", false);
        }

        // =========================
        // QUIZ SYSTEM
        // =========================
        private void AskQuiz()
        {
            if (quizIndex < quizQuestions.Length)
            {
                AddMessage("Quiz: " + quizQuestions[quizIndex], false);
            }
            else
            {
                quizActive = false;
                AddMessage($"Quiz finished! Score: {quizScore}/{quizQuestions.Length}", false);
                OptionsScreen.Visibility = Visibility.Visible;
            }
        }

        private void HandleQuiz(string input)
        {
            string answer = input.ToLower().Trim();
            string correct = quizAnswers[quizIndex];

            if (answer.Contains(correct))
            {
                quizScore++;
                AddMessage("Correct ✔", false);
            }
            else
            {
                AddMessage($"Wrong ❌ Correct answer: {correct}", false);
            }

            quizIndex++;
            AskQuiz();
        }

        // =========================
        // GAME SYSTEM
        // =========================
        private void AskGame()
        {
            if (gameStep < gameQuestions.Length)
            {
                AddMessage("Game: " + gameQuestions[gameStep], false);
            }
            else
            {
                gameActive = false;
                AddMessage("Game finished! 🎮", false);
                OptionsScreen.Visibility = Visibility.Visible;
            }
        }

        private void HandleGame(string input)
        {
            if (input.ToLower().Trim() == gameAnswers[gameStep])
                AddMessage("Safe ✔", false);
            else
                AddMessage("Unsafe ❌", false);

            gameStep++;
            AskGame();
        }

        // =========================
        // UI
        // =========================
        private void AddMessage(string text, bool isUser)
        {
            Border bubble = new Border
            {
                Background = isUser ? Brushes.DodgerBlue : Brushes.DimGray,
                CornerRadius = new CornerRadius(15),
                Padding = new Thickness(10),
                Margin = new Thickness(5),
                HorizontalAlignment = isUser ? HorizontalAlignment.Right : HorizontalAlignment.Left,
                MaxWidth = 600
            };

            bubble.Child = new TextBlock
            {
                Text = text,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap
            };

            ChatPanel.Children.Add(bubble);
            ChatScroll.ScrollToEnd();
        }
    }
}