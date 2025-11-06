using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ModernQuizApp
{
    public class MainForm : Form
    {
        private readonly IQuizService _quizService;
        private readonly IPlayerService _playerService;
        private readonly IStatisticsService _statisticsService;
        private int _currentSessionId;
        private int _currentPlayerId;
        private QuizQuestion _currentQuestion;
        private MenuStrip menuStrip;
        private TabControl mainTabControl;
        private TabPage welcomePage, quizPage, resultsPage, statisticsPage;
        private Label lblQuestionNumber, lblQuestion;
        private RadioButton rbA, rbB, rbC, rbD;
        private Button btnSubmit;
        private ProgressBar progressBar;
        private Label lblResultTitle, lblResultDetails, lblResultScore, lblResultAccuracy;
        private Button btnNewQuiz, btnViewStats;
        private TabControl statsTabControl;

        public MainForm(IQuizService quizService, IPlayerService playerService, IStatisticsService statisticsService)
        {
            _quizService = quizService;
            _playerService = playerService;
            _statisticsService = statisticsService;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Modern Quiz Application";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 600);
            CreateMenu();
            mainTabControl = new TabControl();
            mainTabControl.Dock = DockStyle.Fill;
            mainTabControl.Font = new Font("Segoe UI", 10F);
            CreateWelcomePage();
            CreateQuizPage();
            CreateResultsPage();
            CreateStatisticsPage();
            mainTabControl.TabPages.AddRange(new TabPage[] { welcomePage, quizPage, resultsPage, statisticsPage });
            mainTabControl.SelectedIndexChanged += MainTabControl_SelectedIndexChanged;
            this.Controls.Add(mainTabControl);
            this.Controls.Add(menuStrip);
        }

        private void MainTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (mainTabControl.SelectedTab == statisticsPage)
                RefreshStatistics();
        }

        private void CreateMenu()
        {
            menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("&File");
            fileMenu.DropDownItems.Add("&New Quiz", null, FileMenu_NewQuiz);
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("E&xit", null, FileMenu_Exit);
            var viewMenu = new ToolStripMenuItem("&View");
            viewMenu.DropDownItems.Add("&Statistics", null, ViewMenu_Statistics);
            viewMenu.DropDownItems.Add("&Leaderboard", null, ViewMenu_Leaderboard);
            var helpMenu = new ToolStripMenuItem("&Help");
            helpMenu.DropDownItems.Add("&About", null, HelpMenu_About);
            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, viewMenu, helpMenu });
        }

        private void FileMenu_NewQuiz(object sender, EventArgs e)
        {
            mainTabControl.SelectedTab = welcomePage;
        }

        private void FileMenu_Exit(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ViewMenu_Statistics(object sender, EventArgs e)
        {
            mainTabControl.SelectedTab = statisticsPage;
        }

        private void ViewMenu_Leaderboard(object sender, EventArgs e)
        {
            ShowLeaderboard();
        }

        private void HelpMenu_About(object sender, EventArgs e)
        {
            ShowAbout();
        }

        private void CreateWelcomePage()
        {
            welcomePage = new TabPage("Welcome");
            welcomePage.BackColor = Color.FromArgb(240, 248, 255);
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(50);
            var titleLabel = new Label();
            titleLabel.Text = "Welcome to Quiz App!";
            titleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(0, 102, 204);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(50, 50);
            var subtitleLabel = new Label();
            subtitleLabel.Text = "Test your knowledge across multiple categories";
            subtitleLabel.Font = new Font("Segoe UI", 12F);
            subtitleLabel.ForeColor = Color.Gray;
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(50, 100);
            var firstNameLabel = new Label();
            firstNameLabel.Text = "First Name:";
            firstNameLabel.Font = new Font("Segoe UI", 11F);
            firstNameLabel.Location = new Point(50, 170);
            firstNameLabel.Size = new Size(120, 25);
            var firstNameTextBox = new TextBox();
            firstNameTextBox.Font = new Font("Segoe UI", 11F);
            firstNameTextBox.Location = new Point(180, 170);
            firstNameTextBox.Size = new Size(250, 25);
            firstNameTextBox.Name = "txtFirstName";
            var lastNameLabel = new Label();
            lastNameLabel.Text = "Last Name:";
            lastNameLabel.Font = new Font("Segoe UI", 11F);
            lastNameLabel.Location = new Point(50, 210);
            lastNameLabel.Size = new Size(120, 25);
            var lastNameTextBox = new TextBox();
            lastNameTextBox.Font = new Font("Segoe UI", 11F);
            lastNameTextBox.Location = new Point(180, 210);
            lastNameTextBox.Size = new Size(250, 25);
            lastNameTextBox.Name = "txtLastName";
            var categoryLabel = new Label();
            categoryLabel.Text = "Select Category:";
            categoryLabel.Font = new Font("Segoe UI", 11F);
            categoryLabel.Location = new Point(50, 250);
            categoryLabel.Size = new Size(120, 25);
            var categoryComboBox = new ComboBox();
            categoryComboBox.Font = new Font("Segoe UI", 11F);
            categoryComboBox.Location = new Point(180, 250);
            categoryComboBox.Size = new Size(250, 25);
            categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryComboBox.Name = "cboCategory";
            var startButton = new Button();
            startButton.Text = "Start Quiz";
            startButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            startButton.Location = new Point(180, 310);
            startButton.Size = new Size(150, 45);
            startButton.BackColor = Color.FromArgb(0, 122, 204);
            startButton.ForeColor = Color.White;
            startButton.FlatStyle = FlatStyle.Flat;
            startButton.Cursor = Cursors.Hand;
            startButton.FlatAppearance.BorderSize = 0;
            startButton.Click += async (s, e) => await StartQuiz(firstNameTextBox.Text, lastNameTextBox.Text, categoryComboBox.SelectedItem);
            panel.Controls.Add(titleLabel);
            panel.Controls.Add(subtitleLabel);
            panel.Controls.Add(firstNameLabel);
            panel.Controls.Add(firstNameTextBox);
            panel.Controls.Add(lastNameLabel);
            panel.Controls.Add(lastNameTextBox);
            panel.Controls.Add(categoryLabel);
            panel.Controls.Add(categoryComboBox);
            panel.Controls.Add(startButton);
            welcomePage.Controls.Add(panel);
            LoadCategories(categoryComboBox);
        }

        private async void LoadCategories(ComboBox combo)
        {
            try
            {
                var categories = await _quizService.GetAllCategoriesAsync();
                combo.Items.Clear();
                foreach (var category in categories)
                {
                    combo.Items.Add(category.Name);
                }
                if (combo.Items.Count > 0)
                    combo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task StartQuiz(string firstName, string lastName, object selectedCategory)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Please enter your first and last name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (selectedCategory == null)
            {
                MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var player = await _playerService.CreatePlayerAsync(firstName, lastName);
                _currentPlayerId = player.Id;
                var categories = await _quizService.GetAllCategoriesAsync();
                var category = categories.First(c => c.Name == selectedCategory.ToString());
                _currentSessionId = await _quizService.StartQuizAsync(_currentPlayerId, category.Id);
                await LoadNextQuestion();
                mainTabControl.SelectedTab = quizPage;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting quiz: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateQuizPage()
        {
            quizPage = new TabPage("Quiz");
            quizPage.BackColor = Color.White;
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(30);
            progressBar = new ProgressBar();
            progressBar.Location = new Point(30, 20);
            progressBar.Size = new Size(900, 25);
            progressBar.Maximum = 10;
            progressBar.Value = 0;
            lblQuestionNumber = new Label();
            lblQuestionNumber.Text = "Question 1 of 10";
            lblQuestionNumber.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQuestionNumber.ForeColor = Color.FromArgb(0, 102, 204);
            lblQuestionNumber.Location = new Point(30, 60);
            lblQuestionNumber.AutoSize = true;
            lblQuestion = new Label();
            lblQuestion.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblQuestion.Location = new Point(30, 100);
            lblQuestion.Size = new Size(900, 80);
            lblQuestion.Text = "";
            rbA = CreateOptionRadioButton("A", 150);
            rbB = CreateOptionRadioButton("B", 210);
            rbC = CreateOptionRadioButton("C", 270);
            rbD = CreateOptionRadioButton("D", 330);
            btnSubmit = new Button();
            btnSubmit.Text = "Submit Answer";
            btnSubmit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSubmit.Location = new Point(350, 400);
            btnSubmit.Size = new Size(180, 50);
            btnSubmit.BackColor = Color.FromArgb(0, 122, 204);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Click += async (s, e) => await SubmitAnswer();
            panel.Controls.Add(progressBar);
            panel.Controls.Add(lblQuestionNumber);
            panel.Controls.Add(lblQuestion);
            panel.Controls.Add(rbA);
            panel.Controls.Add(rbB);
            panel.Controls.Add(rbC);
            panel.Controls.Add(rbD);
            panel.Controls.Add(btnSubmit);
            quizPage.Controls.Add(panel);
        }

        private RadioButton CreateOptionRadioButton(string prefix, int y)
        {
            var rb = new RadioButton();
            rb.Font = new Font("Segoe UI", 11F);
            rb.Location = new Point(50, y);
            rb.Size = new Size(850, 40);
            rb.Text = "";
            rb.Name = "rb" + prefix;
            return rb;
        }

        private async System.Threading.Tasks.Task LoadNextQuestion()
        {
            _currentQuestion = await _quizService.GetNextQuestionAsync(_currentSessionId);
            if (_currentQuestion == null)
            {
                await CompleteQuiz();
                return;
            }
            lblQuestionNumber.Text = "Question " + _currentQuestion.QuestionNumber + " of " + _currentQuestion.TotalQuestions;
            lblQuestion.Text = _currentQuestion.QuestionText;
            rbA.Text = "A. " + _currentQuestion.OptionA;
            rbB.Text = "B. " + _currentQuestion.OptionB;
            rbC.Text = "C. " + _currentQuestion.OptionC;
            rbD.Text = "D. " + _currentQuestion.OptionD;
            rbA.Checked = false;
            rbB.Checked = false;
            rbC.Checked = false;
            rbD.Checked = false;
            progressBar.Value = _currentQuestion.QuestionNumber - 1;
        }

        private async System.Threading.Tasks.Task SubmitAnswer()
        {
            string selectedAnswer = null;
            if (rbA.Checked) selectedAnswer = _currentQuestion.OptionA;
            else if (rbB.Checked) selectedAnswer = _currentQuestion.OptionB;
            else if (rbC.Checked) selectedAnswer = _currentQuestion.OptionC;
            else if (rbD.Checked) selectedAnswer = _currentQuestion.OptionD;
            if (selectedAnswer == null)
            {
                MessageBox.Show("Please select an answer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                bool isCorrect = await _quizService.SubmitAnswerAsync(_currentSessionId, _currentQuestion.QuestionId, selectedAnswer);
                if (isCorrect)
                {
                    MessageBox.Show("Correct!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Incorrect! The correct answer was: " + _currentQuestion.CorrectAnswer, "Result", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                await LoadNextQuestion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting answer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task CompleteQuiz()
        {
            try
            {
                var result = await _quizService.CompleteQuizAsync(_currentSessionId);
                ShowQuizResult(result);
                mainTabControl.SelectedTab = resultsPage;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error completing quiz: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateResultsPage()
        {
            resultsPage = new TabPage("Results");
            resultsPage.BackColor = Color.FromArgb(245, 255, 250);
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(50);
            lblResultTitle = new Label();
            lblResultTitle.Text = "Quiz Completed!";
            lblResultTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblResultTitle.ForeColor = Color.FromArgb(0, 153, 76);
            lblResultTitle.Location = new Point(50, 50);
            lblResultTitle.AutoSize = true;
            lblResultDetails = new Label();
            lblResultDetails.Text = "";
            lblResultDetails.Font = new Font("Segoe UI", 12F);
            lblResultDetails.Location = new Point(50, 120);
            lblResultDetails.Size = new Size(800, 30);
            lblResultDetails.AutoSize = true;
            lblResultScore = new Label();
            lblResultScore.Text = "";
            lblResultScore.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblResultScore.ForeColor = Color.FromArgb(0, 102, 204);
            lblResultScore.Location = new Point(50, 170);
            lblResultScore.AutoSize = true;
            lblResultAccuracy = new Label();
            lblResultAccuracy.Text = "";
            lblResultAccuracy.Font = new Font("Segoe UI", 16F);
            lblResultAccuracy.Location = new Point(50, 220);
            lblResultAccuracy.AutoSize = true;
            btnNewQuiz = new Button();
            btnNewQuiz.Text = "Start New Quiz";
            btnNewQuiz.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnNewQuiz.Location = new Point(50, 280);
            btnNewQuiz.Size = new Size(180, 50);
            btnNewQuiz.BackColor = Color.FromArgb(0, 122, 204);
            btnNewQuiz.ForeColor = Color.White;
            btnNewQuiz.FlatStyle = FlatStyle.Flat;
            btnNewQuiz.Cursor = Cursors.Hand;
            btnNewQuiz.FlatAppearance.BorderSize = 0;
            btnNewQuiz.Click += (s, e) => mainTabControl.SelectedTab = welcomePage;
            btnViewStats = new Button();
            btnViewStats.Text = "View Statistics";
            btnViewStats.Font = new Font("Segoe UI", 12F);
            btnViewStats.Location = new Point(250, 280);
            btnViewStats.Size = new Size(180, 50);
            btnViewStats.BackColor = Color.FromArgb(108, 117, 125);
            btnViewStats.ForeColor = Color.White;
            btnViewStats.FlatStyle = FlatStyle.Flat;
            btnViewStats.Cursor = Cursors.Hand;
            btnViewStats.FlatAppearance.BorderSize = 0;
            btnViewStats.Click += (s, e) => mainTabControl.SelectedTab = statisticsPage;
            panel.Controls.Add(lblResultTitle);
            panel.Controls.Add(lblResultDetails);
            panel.Controls.Add(lblResultScore);
            panel.Controls.Add(lblResultAccuracy);
            panel.Controls.Add(btnNewQuiz);
            panel.Controls.Add(btnViewStats);
            resultsPage.Controls.Add(panel);
        }

        private void ShowQuizResult(QuizResult result)
        {
            lblResultDetails.Text = result.PlayerName + " - " + result.CategoryName;
            lblResultScore.Text = "Score: " + result.Score + " / 50 points";
            lblResultAccuracy.Text = "Accuracy: " + result.AccuracyPercentage.ToString("F1") + "% (" + result.CorrectAnswers + "/" + result.TotalQuestions + " correct)";
        }

        // ═══════════════════════════════════════════════════════════════
        // ENHANCED STATISTICS PAGE - Replace CreateStatisticsPage() in MainForm.cs
        // This creates a statistics page similar to your Python version
        // ═══════════════════════════════════════════════════════════════

        private void CreateStatisticsPage()
        {
            statisticsPage = new TabPage("Statistics");
            statisticsPage.BackColor = Color.FromArgb(240, 248, 255);

            var panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(50);

            // Optional: Add background image
            // Uncomment these lines if you want a background image
            // try
            // {
            //     panel.BackgroundImage = Image.FromFile("Resources/background.jpg");
            //     panel.BackgroundImageLayout = ImageLayout.Stretch;
            // }
            // catch { }

            // Title
            var titleLabel = new Label();
            titleLabel.Text = "Quiz Statistics";
            titleLabel.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(0, 102, 204);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(280, 30);
            panel.Controls.Add(titleLabel);

            // Button style helper method
            Button CreateStatButton(string text, int yPosition, EventHandler clickHandler)
            {
                var button = new Button();
                button.Text = text;
                button.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                button.Size = new Size(300, 50);
                button.Location = new Point(250, yPosition);
                button.BackColor = Color.FromArgb(190, 102, 227); // Purple like your Python version
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.Cursor = Cursors.Hand;
                button.FlatAppearance.BorderSize = 0;
                button.Click += clickHandler;
                return button;
            }

            // Top Scorer(s) Button
            var topScorerButton = CreateStatButton("Top Scorer(s)", 120, (s, e) => ShowTopScorers());
            panel.Controls.Add(topScorerButton);

            // Players List Button
            var playersListButton = CreateStatButton("Players List", 190, (s, e) => ShowPlayersList());
            panel.Controls.Add(playersListButton);

            // Total Players Button
            var totalPlayersButton = CreateStatButton("Total Players", 260, (s, e) => ShowTotalPlayers());
            panel.Controls.Add(totalPlayersButton);

            // Geography Section Button
            var geographyButton = CreateStatButton("Geography Section", 330, (s, e) => ShowCategorySection("Geography"));
            panel.Controls.Add(geographyButton);

            // History Section Button
            var historyButton = CreateStatButton("History Section", 400, (s, e) => ShowCategorySection("History"));
            panel.Controls.Add(historyButton);

            // Mathematics Section Button
            var mathButton = CreateStatButton("Mathematics Section", 470, (s, e) => ShowCategorySection("Mathematics"));
            panel.Controls.Add(mathButton);

            // Science Section Button
            var scienceButton = CreateStatButton("Science Section", 540, (s, e) => ShowCategorySection("Science"));
            panel.Controls.Add(scienceButton);

            statisticsPage.Controls.Add(panel);
        }

        // ═══════════════════════════════════════════════════════════════
        // STATISTICS HELPER METHODS - Add these to your MainForm class
        // ═══════════════════════════════════════════════════════════════

        private async void ShowTopScorers()
        {
            var topScorersForm = new Form();
            topScorersForm.Text = "Top Scorer(s)";
            topScorersForm.Size = new Size(600, 500);
            topScorersForm.StartPosition = FormStartPosition.CenterParent;
            topScorersForm.BackColor = Color.White;

            var panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(20);
            panel.AutoScroll = true;

            try
            {
                var topScores = await _statisticsService.GetTopScoresAsync(10);

                var titleLabel = new Label();
                titleLabel.Text = "Top Scorer(s)";
                titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
                titleLabel.ForeColor = Color.FromArgb(0, 102, 204);
                titleLabel.Location = new Point(20, 20);
                titleLabel.AutoSize = true;
                panel.Controls.Add(titleLabel);

                int yPosition = 70;

                if (topScores.Any())
                {
                    foreach (var score in topScores)
                    {
                        var playerLabel = new Label();
                        playerLabel.Text = $"{score.PlayerName}\nScore: {score.Score}\nCategory: {score.CategoryName}\nAccuracy: {score.AccuracyPercentage:F1}%\nDate: {score.CompletedAt:yyyy-MM-dd}";
                        playerLabel.Font = new Font("Segoe UI", 11F);
                        playerLabel.Location = new Point(20, yPosition);
                        playerLabel.Size = new Size(520, 100);
                        playerLabel.BorderStyle = BorderStyle.FixedSingle;
                        playerLabel.Padding = new Padding(10);
                        panel.Controls.Add(playerLabel);
                        yPosition += 110;
                    }
                }
                else
                {
                    var noDataLabel = new Label();
                    noDataLabel.Text = "No top scorers found.";
                    noDataLabel.Font = new Font("Segoe UI", 12F);
                    noDataLabel.Location = new Point(20, 70);
                    noDataLabel.AutoSize = true;
                    panel.Controls.Add(noDataLabel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading top scorers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                topScorersForm.Close();
                return;
            }

            var closeButton = new Button();
            closeButton.Text = "Close";
            closeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            closeButton.Size = new Size(150, 45);
            closeButton.BackColor = Color.FromArgb(190, 102, 227);
            closeButton.ForeColor = Color.White;
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.Cursor = Cursors.Hand;
            closeButton.Click += (s, e) => topScorersForm.Close();
            closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            closeButton.Location = new Point(420, 400);

            topScorersForm.Controls.Add(panel);
            topScorersForm.Controls.Add(closeButton);
            topScorersForm.ShowDialog();
        }

        private async void ShowPlayersList()
        {
            var playersForm = new Form();
            playersForm.Text = "Players List";
            playersForm.Size = new Size(500, 600);
            playersForm.StartPosition = FormStartPosition.CenterParent;
            playersForm.BackColor = Color.White;

            // Optional: Add background image
            // Uncomment if you want background
            // try
            // {
            //     playersForm.BackgroundImage = Image.FromFile("Resources/background.jpg");
            //     playersForm.BackgroundImageLayout = ImageLayout.Stretch;
            // }
            // catch { }

            var panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(20);
            panel.AutoScroll = true;

            try
            {
                var players = await _playerService.GetAllPlayersAsync();

                var titleLabel = new Label();
                titleLabel.Text = "List of Players";
                titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
                titleLabel.ForeColor = Color.FromArgb(0, 102, 204);
                titleLabel.Location = new Point(20, 20);
                titleLabel.AutoSize = true;
                panel.Controls.Add(titleLabel);

                int yPosition = 70;

                if (players.Any())
                {
                    foreach (var player in players)
                    {
                        var playerLabel = new Label();
                        playerLabel.Text = $"• {player.FullName}";
                        playerLabel.Font = new Font("Segoe UI", 12F);
                        playerLabel.Location = new Point(20, yPosition);
                        playerLabel.AutoSize = true;
                        panel.Controls.Add(playerLabel);
                        yPosition += 30;
                    }
                }
                else
                {
                    var noDataLabel = new Label();
                    noDataLabel.Text = "No players found.";
                    noDataLabel.Font = new Font("Segoe UI", 12F);
                    noDataLabel.Location = new Point(20, 70);
                    noDataLabel.AutoSize = true;
                    panel.Controls.Add(noDataLabel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading players: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                playersForm.Close();
                return;
            }

            var closeButton = new Button();
            closeButton.Text = "Close";
            closeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            closeButton.Size = new Size(150, 45);
            closeButton.BackColor = Color.FromArgb(190, 102, 227);
            closeButton.ForeColor = Color.White;
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.Cursor = Cursors.Hand;
            closeButton.Click += (s, e) => playersForm.Close();
            closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            closeButton.Location = new Point(320, 500);

            playersForm.Controls.Add(panel);
            playersForm.Controls.Add(closeButton);
            playersForm.ShowDialog();
        }

        private async void ShowTotalPlayers()
        {
            try
            {
                var players = await _playerService.GetAllPlayersAsync();
                var totalPlayers = players.Count;

                var totalForm = new Form();
                totalForm.Text = "Total Players";
                totalForm.Size = new Size(400, 200);
                totalForm.StartPosition = FormStartPosition.CenterParent;
                totalForm.BackColor = Color.White;

                var totalLabel = new Label();
                totalLabel.Text = $"Total Number of Players: {totalPlayers}";
                totalLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                totalLabel.ForeColor = Color.FromArgb(0, 102, 204);
                totalLabel.AutoSize = true;
                totalLabel.Location = new Point(50, 50);
                totalForm.Controls.Add(totalLabel);

                var closeButton = new Button();
                closeButton.Text = "Close";
                closeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                closeButton.Size = new Size(150, 45);
                closeButton.BackColor = Color.FromArgb(190, 102, 227);
                closeButton.ForeColor = Color.White;
                closeButton.FlatStyle = FlatStyle.Flat;
                closeButton.Cursor = Cursors.Hand;
                closeButton.Location = new Point(125, 110);
                closeButton.Click += (s, e) => totalForm.Close();
                totalForm.Controls.Add(closeButton);

                totalForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading total players: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ShowCategorySection(string categoryName)
        {
            var categoryForm = new Form();
            categoryForm.Text = $"{categoryName} Section Players";
            categoryForm.Size = new Size(500, 600);
            categoryForm.StartPosition = FormStartPosition.CenterParent;
            categoryForm.BackColor = Color.White;

            // Optional: Add background image
            // Uncomment if you want background
            // try
            // {
            //     categoryForm.BackgroundImage = Image.FromFile("Resources/background.jpg");
            //     categoryForm.BackgroundImageLayout = ImageLayout.Stretch;
            // }
            // catch { }

            var panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(20);
            panel.AutoScroll = true;

            try
            {
                // Get all quiz sessions for this category
                var allSessions = await _statisticsService.GetRecentGamesAsync(1000); // Get all games
                var categorySessions = allSessions.Where(s => s.CategoryName == categoryName).ToList();

                // Get unique players who took this category
                var uniquePlayers = categorySessions
                    .Select(s => s.PlayerName)
                    .Distinct()
                    .OrderBy(name => name)
                    .ToList();

                var titleLabel = new Label();
                titleLabel.Text = $"Players who took the {categoryName} test";
                titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                titleLabel.ForeColor = Color.FromArgb(0, 102, 204);
                titleLabel.Location = new Point(20, 20);
                titleLabel.Size = new Size(450, 60);
                panel.Controls.Add(titleLabel);

                int yPosition = 90;

                if (uniquePlayers.Any())
                {
                    foreach (var playerName in uniquePlayers)
                    {
                        var playerLabel = new Label();
                        playerLabel.Text = $"• {playerName}";
                        playerLabel.Font = new Font("Segoe UI", 12F);
                        playerLabel.Location = new Point(20, yPosition);
                        playerLabel.AutoSize = true;
                        panel.Controls.Add(playerLabel);
                        yPosition += 30;
                    }

                    // Show total count
                    var countLabel = new Label();
                    countLabel.Text = $"\nTotal: {uniquePlayers.Count} player(s)";
                    countLabel.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
                    countLabel.ForeColor = Color.Gray;
                    countLabel.Location = new Point(20, yPosition + 10);
                    countLabel.AutoSize = true;
                    panel.Controls.Add(countLabel);
                }
                else
                {
                    var noDataLabel = new Label();
                    noDataLabel.Text = $"No players found in {categoryName} section.";
                    noDataLabel.Font = new Font("Segoe UI", 12F);
                    noDataLabel.Location = new Point(20, 90);
                    noDataLabel.AutoSize = true;
                    panel.Controls.Add(noDataLabel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading {categoryName} section: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                categoryForm.Close();
                return;
            }

            var closeButton = new Button();
            closeButton.Text = "Close";
            closeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            closeButton.Size = new Size(150, 45);
            closeButton.BackColor = Color.FromArgb(190, 102, 227);
            closeButton.ForeColor = Color.White;
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.Cursor = Cursors.Hand;
            closeButton.Click += (s, e) => categoryForm.Close();
            closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            closeButton.Location = new Point(320, 500);

            categoryForm.Controls.Add(panel);
            categoryForm.Controls.Add(closeButton);
            categoryForm.ShowDialog();
        }

        // ═══════════════════════════════════════════════════════════════
        // USAGE INSTRUCTIONS:
        // ═══════════════════════════════════════════════════════════════
        // 1. Replace your CreateStatisticsPage() method with the one above
        // 2. Add all the helper methods (ShowTopScorers, ShowPlayersList, etc.)
        // 3. Remove the old RefreshStatistics() method (or leave it empty)
        // 4. Optional: Add background images to Resources folder
        // 5. Build and run!
        // ═══════════════════════════════════════════════════════════════

        private async void RefreshStatistics()
        {
        }

        private async void ShowLeaderboard()
        {
            var leaderForm = new Form();
            leaderForm.Text = "Leaderboard";
            leaderForm.Size = new Size(700, 600);
            leaderForm.StartPosition = FormStartPosition.CenterParent;
            leaderForm.Font = new Font("Segoe UI", 10F);
            var listView = new ListView();
            listView.Dock = DockStyle.Fill;
            listView.View = View.Details;
            listView.FullRowSelect = true;
            listView.GridLines = true;
            listView.Font = new Font("Segoe UI", 9F);
            listView.Columns.Add("Rank", 60);
            listView.Columns.Add("Player", 180);
            listView.Columns.Add("Total Score", 100);
            listView.Columns.Add("Games", 80);
            listView.Columns.Add("Avg Score", 100);
            listView.Columns.Add("Avg Accuracy", 120);
            try
            {
                var leaders = await _statisticsService.GetLeaderboardAsync(20);
                int rank = 1;
                foreach (var leader in leaders)
                {
                    var item = new ListViewItem(rank.ToString());
                    item.SubItems.Add(leader.PlayerName);
                    item.SubItems.Add(leader.TotalScore.ToString());
                    item.SubItems.Add(leader.TotalGamesPlayed.ToString());
                    item.SubItems.Add(leader.AverageScore.ToString("F1"));
                    item.SubItems.Add(leader.AverageAccuracy.ToString("F1") + "%");
                    listView.Items.Add(item);
                    rank++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading leaderboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            leaderForm.Controls.Add(listView);
            leaderForm.ShowDialog();
        }

        private void ShowAbout()
        {
            MessageBox.Show("Modern Quiz Application\n\nA complete quiz system with multiple categories,\nplayer tracking, and comprehensive statistics.\n\nBuilt with .NET 8, Windows Forms, and Entity Framework Core\n\nVersion 1.0", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}