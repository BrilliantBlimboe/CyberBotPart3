using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberBotPart3
{
    public partial class Form1 : Form
    {
        // ── Engine instances ──────────────────────────────────────
        private readonly MemoryManager   _memory   = new MemoryManager();
        private readonly ActivityLogger  _logger   = new ActivityLogger();
        private readonly QuizEngine      _quiz     = new QuizEngine();

        // ── Colours ───────────────────────────────────────────────
        private static readonly Color ColBg      = Color.FromArgb(13, 13, 26);
        private static readonly Color ColSurface = Color.FromArgb(18, 18, 42);
        private static readonly Color ColCyan    = Color.FromArgb(0, 210, 210);
        private static readonly Color ColGreen   = Color.FromArgb(100, 220, 100);
        private static readonly Color ColAmber   = Color.FromArgb(255, 200, 80);
        private static readonly Color ColPurple  = Color.FromArgb(180, 120, 255);
        private static readonly Color ColRed     = Color.FromArgb(255, 85, 85);
        private static readonly Color ColBlue    = Color.FromArgb(68, 136, 255);
        private static readonly Color ColDim     = Color.FromArgb(136, 136, 170);

        // ── Constructor ───────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();
        }

        // ═════════════════════════════════════════════════════════
        //  FORM LOAD
        // ═════════════════════════════════════════════════════════
        private void Form1_Load(object sender, EventArgs e)
        {
            PromptForName();
        }

        private void PromptForName()
        {
            using (var dlg = new Form())
            {
                dlg.Text            = "CyberBot v3.0 — Welcome";
                dlg.Size            = new Size(380, 220);
                dlg.StartPosition   = FormStartPosition.CenterParent;
                dlg.BackColor       = ColSurface;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox     = false;
                dlg.MinimizeBox     = false;

                var lbl = new Label {
                    Text      = "Welcome to CyberBot v3.0!\nPlease enter your name to begin:",
                    Font      = new Font("Consolas", 10F),
                    ForeColor = ColCyan,
                    Location  = new Point(20, 20),
                    Size      = new Size(320, 50),
                    AutoSize  = false
                };
                var txt = new TextBox {
                    Font      = new Font("Consolas", 11F),
                    BackColor = ColBg,
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location  = new Point(20, 78),
                    Size      = new Size(320, 28)
                };
                var btn = new Button {
                    Text      = "Start →",
                    Font      = new Font("Consolas", 10F, FontStyle.Bold),
                    BackColor = ColCyan,
                    ForeColor = Color.Black,
                    FlatStyle = FlatStyle.Flat,
                    Location  = new Point(20, 120),
                    Size      = new Size(320, 36)
                };
                btn.FlatAppearance.BorderSize = 0;

                btn.Click += (s, ev) => {
                    if (txt.Text.Trim().Length >= 2) dlg.DialogResult = DialogResult.OK;
                    else { txt.Focus(); txt.BackColor = Color.FromArgb(60, 20, 20); }
                };
                txt.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) btn.PerformClick(); };

                dlg.Controls.AddRange(new Control[] { lbl, txt, btn });
                dlg.AcceptButton = btn;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    string raw = txt.Text.Trim();
                    _memory.UserName = char.ToUpper(raw[0]) + raw.Substring(1).ToLower();
                    _logger.Log($"Session started for: {_memory.UserName}");
                }
                else
                {
                    _memory.UserName = "User";
                }
            }

            PrintWelcome();
        }

        private void PrintWelcome()
        {
            AppendChat("CyberBot", $"Hello {_memory.UserName}! 👋 Welcome to CyberBot v3.0 — the Part 3 POE build.", ColCyan);
            AppendChat("CyberBot", "I'm your cybersecurity awareness guide, here to help South Africans stay safe online.", ColCyan);
            AppendChat("CyberBot",
                "What's available in Part 3:\n" +
                "  • 💬 Chat — ask me anything about cybersecurity\n" +
                "  • ✅ Tasks — add, complete, and delete cybersecurity tasks\n" +
                "  • 🎯 Quiz — 12 questions with scoring and explanations\n" +
                "  • 📋 Activity Log — every action recorded with timestamps\n" +
                "  • 🧠 NLP — understands natural phrasing like 'remind me to enable 2FA'\n" +
                "  • 💡 Sentiment detection — I respond to how you feel\n" +
                "  • 🔁 Memory — I remember your favourite topics",
                ColCyan);
            AppendChat("CyberBot",
                "Try: 'tell me about phishing', 'start quiz', 'add task Enable 2FA on Gmail',\n" +
                "'view tasks', 'show log', or just say 'help' for everything I can do!",
                ColCyan);
        }

        // ═════════════════════════════════════════════════════════
        //  CHAT
        // ═════════════════════════════════════════════════════════
        private void btnSend_Click(object sender, EventArgs e) => ProcessInput();
        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { ProcessInput(); e.SuppressKeyPress = true; }
        }

        private void ProcessInput()
        {
            string input = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;
            txtInput.Clear();

            // User bubble
            AppendChat(_memory.UserName, input, ColGreen);

            // Sentiment
            string sentiment = SentimentDetector.Detect(input);
            if (sentiment != null)
            {
                string empathy = SentimentDetector.GetEmpathyMessage(sentiment);
                if (empathy != null)
                {
                    AppendChat("CyberBot", empathy, ColAmber);
                    _logger.Log($"Sentiment detected: {sentiment}");
                }
            }

            // Intent
            Intent intent = NLPEngine.DetectIntent(input);

            switch (intent)
            {
                case Intent.AddTask:
                    HandleAddTaskFromChat(input);
                    break;

                case Intent.ViewTasks:
                    tabControl.SelectedTab = tabTasks;
                    RefreshTaskList();
                    _logger.Log("User viewed tasks via chat");
                    AppendChat("CyberBot",
                        $"You have {DatabaseHelper.TotalCount()} task(s), {DatabaseHelper.PendingCount()} still pending.\n" +
                        "I've switched you to the Tasks tab!",
                        ColCyan);
                    break;

                case Intent.StartQuiz:
                    tabControl.SelectedTab = tabQuiz;
                    _quiz.Start();
                    ShowQuizQuestion();
                    _logger.Log("Quiz started via chat");
                    AppendChat("CyberBot", $"Starting the quiz now! Good luck, {_memory.UserName}! 🎯\nI've switched you to the Quiz tab.", ColBlue);
                    break;

                case Intent.ShowLog:
                    tabControl.SelectedTab = tabLog;
                    RefreshLog();
                    _logger.Log("User viewed activity log via chat");
                    AppendChat("CyberBot", $"I've opened your Activity Log. You have {_logger.Count} recorded action(s) so far.", ColCyan);
                    break;

                case Intent.MemoryRecall:
                    _logger.Log("User requested memory recall");
                    AppendChat("CyberBot", _memory.GetMemorySummary(), ColPurple);
                    break;

                case Intent.TellMore:
                    if (_memory.HasLastTopic())
                    {
                        string more = ResponseEngine.GetResponse(_memory.LastTopic, _memory);
                        if (more != null) { AppendChat("CyberBot", more, ColCyan); _logger.Log($"Follow-up on: {_memory.LastTopic}"); }
                    }
                    else
                        AppendChat("CyberBot", $"Sure, {_memory.UserName}! What topic would you like more on? Try: passwords, phishing, malware, 2FA, VPN, privacy, or scams!", ColCyan);
                    break;

                case Intent.Greeting:
                    AppendChat("CyberBot", $"Hey {_memory.UserName}! Great to see you. What cybersecurity topic can I help you with today?", ColCyan);
                    break;

                case Intent.Help:
                    AppendChat("CyberBot",
                        $"Here's everything I can do, {_memory.UserName}:\n\n" +
                        "💬 Topics: passwords, phishing, malware, ransomware, 2FA, VPN,\n" +
                        "   firewall, safe browsing, privacy, scams, identity theft,\n" +
                        "   social engineering, encryption, backup, antivirus, public wifi\n\n" +
                        "⚙️ Commands:\n" +
                        "  • 'add task [title]' → create a cybersecurity to-do\n" +
                        "  • 'view tasks' → see your task list\n" +
                        "  • 'start quiz' → launch the 12-question quiz\n" +
                        "  • 'show log' → view activity log\n" +
                        "  • 'tell me more' → another tip on the last topic\n" +
                        "  • 'what do you remember' → memory recall",
                        ColCyan);
                    break;

                case Intent.WhoAmI:
                    AppendChat("CyberBot", $"I'm CyberBot v3.0 — your personal cybersecurity awareness guide! Built to help South Africans like you, {_memory.UserName}, stay safe online.", ColCyan);
                    break;

                case Intent.Thanks:
                    AppendChat("CyberBot", $"You're welcome, {_memory.UserName}! Staying informed is the best defence against cyber threats. Feel free to ask anything else!", ColCyan);
                    break;

                case Intent.Goodbye:
                    AppendChat("CyberBot", $"Stay safe online, {_memory.UserName}! Remember: strong passwords, 2FA, and always think before you click. Goodbye! 🛡️", ColCyan);
                    _logger.Log("Session ended by user");
                    break;

                default:
                    string response = ResponseEngine.GetResponse(input, _memory);
                    if (response != null)
                    {
                        AppendChat("CyberBot", response, ColCyan);
                        _logger.Log($"Topic discussed: {_memory.LastTopic}");
                    }
                    else
                        AppendChat("CyberBot", $"I'm not quite sure I understand that, {_memory.UserName}. Could you rephrase?\n\nTry asking about: passwords, phishing, malware, 2FA, VPN, privacy, or scams. Or type 'help' for all commands!", ColCyan);
                    break;
            }
        }

        private void HandleAddTaskFromChat(string input)
        {
            string title = NLPEngine.ExtractTaskTitle(input);
            string reminder = NLPEngine.ExtractReminder(input);

            if (!string.IsNullOrWhiteSpace(title) && title.Length > 1)
            {
                DatabaseHelper.AddTask(title, "", reminder);
                RefreshTaskList();
                tabControl.SelectedTab = tabTasks;
                _logger.Log($"Task added via chat: \"{title}\"");
                AppendChat("CyberBot",
                    $"✅ Task added: \"{title}\"" +
                    (!string.IsNullOrEmpty(reminder) ? $"\n⏰ Reminder: {reminder}" : "") +
                    "\n\nI've switched you to the Tasks tab!",
                    ColGreen);
            }
            else
            {
                AppendChat("CyberBot", "What task would you like to add? Try: \"add task Enable 2FA on Gmail\" or \"remind me to update my passwords\"", ColAmber);
            }
        }

        private void AppendChat(string sender, string message, Color colour)
        {
            if (rtbChat.InvokeRequired)
            {
                rtbChat.Invoke(new Action(() => AppendChat(sender, message, colour)));
                return;
            }

            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;

            // Sender label
            rtbChat.SelectionColor = colour;
            rtbChat.SelectionFont  = new Font("Consolas", 8.5F, FontStyle.Bold);
            rtbChat.AppendText(sender + "\n");

            // Message
            rtbChat.SelectionColor = sender == _memory.UserName ? ColGreen : Color.FromArgb(210, 210, 230);
            rtbChat.SelectionFont  = new Font("Consolas", 9.5F);
            rtbChat.AppendText(message + "\n\n");

            rtbChat.ScrollToCaret();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            rtbChat.Clear();
            _logger.Log("Chat cleared");
            AppendChat("CyberBot", $"Chat cleared! How can I help you, {_memory.UserName}?", ColCyan);
        }

        private void btnMemory_Click(object sender, EventArgs e)
        {
            AppendChat(_memory.UserName, "What do you remember about me?", ColGreen);
            AppendChat("CyberBot", _memory.GetMemorySummary(), ColPurple);
            _logger.Log("Memory recall triggered");
        }

        private void QuickSend(string text)
        {
            txtInput.Text = text;
            ProcessInput();
        }

        // ═════════════════════════════════════════════════════════
        //  TASKS
        // ═════════════════════════════════════════════════════════
        private void btnAddTask_Click(object sender, EventArgs e)
        {
            string title    = txtTaskTitle.Text.Trim();
            string notes    = txtTaskDesc.Text.Trim();
            string reminder = txtTaskReminder.Text.Trim();

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Please enter a task title.", "CyberBot", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTaskTitle.Focus();
                return;
            }

            DatabaseHelper.AddTask(title, notes, reminder);
            _logger.Log($"Task added: \"{title}\"");
            txtTaskTitle.Clear();
            txtTaskDesc.Clear();
            txtTaskReminder.Clear();
            RefreshTaskList();
            MessageBox.Show($"Task added successfully!\n\n\"{title}\"", "CyberBot — Task Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMarkDone_Click(object sender, EventArgs e)
        {
            if (lvTasks.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a task to mark as complete.", "CyberBot", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = int.Parse(lvTasks.SelectedItems[0].Text);
            DatabaseHelper.CompleteTask(id);
            _logger.Log($"Task #{id} marked complete");
            RefreshTaskList();
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (lvTasks.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a task to delete.", "CyberBot", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = int.Parse(lvTasks.SelectedItems[0].Text);
            string title = lvTasks.SelectedItems[0].SubItems[1].Text;
            var result = MessageBox.Show($"Delete task?\n\n\"{title}\"", "CyberBot — Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                DatabaseHelper.DeleteTask(id);
                _logger.Log($"Task deleted: \"{title}\"");
                RefreshTaskList();
            }
        }

        private void btnRefreshTasks_Click(object sender, EventArgs e) => RefreshTaskList();

        private void RefreshTaskList()
        {
            lvTasks.Items.Clear();
            foreach (var t in DatabaseHelper.GetAllTasks())
            {
                var item = new ListViewItem(t.Id.ToString());
                item.SubItems.Add(t.Title);
                item.SubItems.Add(t.Notes);
                item.SubItems.Add(t.Reminder);
                item.SubItems.Add(t.IsDone ? "✅ Done" : "⏳ Pending");
                item.SubItems.Add(t.Created);
                item.ForeColor = t.IsDone ? Color.FromArgb(80, 80, 100) : Color.FromArgb(210, 210, 230);
                if (t.IsDone) item.Font = new Font("Consolas", 8.5F);
                lvTasks.Items.Add(item);
            }
        }

        // ═════════════════════════════════════════════════════════
        //  QUIZ
        // ═════════════════════════════════════════════════════════
        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            _quiz.Start();
            _logger.Log("Quiz started");
            btnStartQuiz.Visible = false;
            ShowQuizQuestion();
        }

        private void ShowQuizQuestion()
        {
            var q = _quiz.CurrentQuestion;
            if (q == null) { ShowQuizResult(); return; }

            lblQuizScore.Text    = $"Question {_quiz.Index + 1} of {_quiz.Total}  ·  Score: {_quiz.Score}";
            lblQuizScore.Visible = true;

            progressBarQuiz.Maximum = _quiz.Total;
            progressBarQuiz.Value   = _quiz.Index;
            progressBarQuiz.Visible = true;

            lblQuestion.Text = q.Text;
            lblFeedback.Visible     = false;
            btnNextQuestion.Visible = false;

            if (q.IsTrueFalse)
            {
                btnOptA.Visible = btnOptB.Visible = btnOptC.Visible = btnOptD.Visible = false;
                btnTrue.Visible  = true;
                btnFalse.Visible = true;
                ResetTFButtons();
            }
            else
            {
                btnTrue.Visible  = false;
                btnFalse.Visible = false;
                var opts = new[] { btnOptA, btnOptB, btnOptC, btnOptD };
                for (int i = 0; i < 4; i++)
                {
                    if (i < q.Options.Length)
                    {
                        opts[i].Text    = q.Options[i];
                        opts[i].Visible = true;
                        opts[i].Enabled = true;
                        opts[i].BackColor = Color.FromArgb(22, 22, 48);
                        opts[i].ForeColor = Color.FromArgb(220, 220, 232);
                    }
                    else opts[i].Visible = false;
                }
            }
        }

        private void CheckAnswer(string answer)
        {
            bool correct;
            if (!_quiz.CheckAnswer(answer, out correct)) return;

            var q = _quiz.CurrentQuestion;

            if (q.IsTrueFalse)
            {
                btnTrue.BackColor  = q.CorrectAnswer == "True"  ? Color.FromArgb(20, 70, 30) : Color.FromArgb(60, 20, 20);
                btnFalse.BackColor = q.CorrectAnswer == "False" ? Color.FromArgb(20, 70, 30) : Color.FromArgb(60, 20, 20);
                btnTrue.ForeColor  = q.CorrectAnswer == "True"  ? ColGreen : ColRed;
                btnFalse.ForeColor = q.CorrectAnswer == "False" ? ColGreen : ColRed;
                btnTrue.Enabled = btnFalse.Enabled = false;
            }
            else
            {
                var opts = new[] { btnOptA, btnOptB, btnOptC, btnOptD };
                string[] keys = { "A", "B", "C", "D" };
                for (int i = 0; i < opts.Length; i++)
                {
                    if (!opts[i].Visible) continue;
                    opts[i].Enabled = false;
                    if (keys[i] == q.CorrectAnswer)
                    {
                        opts[i].BackColor = Color.FromArgb(20, 70, 30);
                        opts[i].ForeColor = ColGreen;
                    }
                    else if (keys[i] == answer && !correct)
                    {
                        opts[i].BackColor = Color.FromArgb(70, 20, 20);
                        opts[i].ForeColor = ColRed;
                    }
                }
            }

            lblFeedback.ForeColor = correct ? ColGreen : ColRed;
            lblFeedback.BackColor = correct ? Color.FromArgb(15, 50, 20) : Color.FromArgb(50, 15, 15);
            lblFeedback.Text      = (correct ? "✓  CORRECT!  " : "✗  WRONG!  ") + q.Explanation;
            lblFeedback.Visible   = true;

            lblQuizScore.Text = $"Question {_quiz.Index + 1} of {_quiz.Total}  ·  Score: {_quiz.Score}";
            _logger.Log($"Quiz Q{_quiz.Index + 1}: {(correct ? "Correct" : "Wrong")} (answer: {answer})");

            bool hasMore = _quiz.MoveNext();
            btnNextQuestion.Text    = hasMore ? "Next ▶" : "See Results";
            btnNextQuestion.Visible = true;
        }

        private void btnNextQuestion_Click(object sender, EventArgs e)
        {
            if (_quiz.CurrentQuestion != null)
                ShowQuizQuestion();
            else
                ShowQuizResult();
        }

        private void ShowQuizResult()
        {
            int pct = _quiz.Total > 0 ? (int)Math.Round((double)_quiz.Score / _quiz.Total * 100) : 0;
            Color col = pct >= 80 ? ColGreen : pct >= 60 ? ColAmber : ColRed;

            btnOptA.Visible = btnOptB.Visible = btnOptC.Visible = btnOptD.Visible = false;
            btnTrue.Visible = btnFalse.Visible = btnNextQuestion.Visible = false;
            progressBarQuiz.Value = _quiz.Total;

            lblQuestion.ForeColor = col;
            lblQuestion.Text = $"Quiz Complete!\n\nScore: {_quiz.Score} / {_quiz.Total}  ({pct}%)\n\n" +
                               (pct >= 80 ? "🏆 Excellent! You're a cybersecurity pro!"
                              : pct >= 60 ? "👍 Good effort! Keep learning to stay safe!"
                                           : "📚 Keep learning! Knowledge is your best defence online.");

            lblFeedback.Visible   = false;
            btnStartQuiz.Text     = "▶  Play Again";
            btnStartQuiz.Visible  = true;
            lblQuizScore.Text     = $"Final Score: {_quiz.Score} / {_quiz.Total}  ({pct}%)";
            _logger.Log($"Quiz completed: {_quiz.Score}/{_quiz.Total} ({pct}%)");
        }

        private void ResetTFButtons()
        {
            btnTrue.BackColor  = Color.FromArgb(20, 60, 30);
            btnTrue.ForeColor  = ColGreen;
            btnFalse.BackColor = Color.FromArgb(60, 20, 20);
            btnFalse.ForeColor = ColRed;
            btnTrue.Enabled  = true;
            btnFalse.Enabled = true;
        }

        // ═════════════════════════════════════════════════════════
        //  ACTIVITY LOG
        // ═════════════════════════════════════════════════════════
        private void btnRefreshLog_Click(object sender, EventArgs e) => RefreshLog();
        private void btnClearLog_Click(object sender, EventArgs e)
        {
            _logger.Clear();
            RefreshLog();
        }

        private void RefreshLog()
        {
            lstLog.Items.Clear();
            var entries = _logger.GetLog();
            if (entries.Count == 0)
            {
                lstLog.Items.Add("No activity recorded yet. Start chatting to populate the log!");
                return;
            }
            foreach (string e in entries)
                lstLog.Items.Add(e);
        }

        // ═════════════════════════════════════════════════════════
        //  TAB DRAW (custom dark tab strip)
        // ═════════════════════════════════════════════════════════
        private void tabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            bool selected = (e.Index == tabControl.SelectedIndex);
            var  rect     = tabControl.GetTabRect(e.Index);

            using (var bg = new SolidBrush(selected ? Color.FromArgb(13, 13, 26) : Color.FromArgb(18, 18, 42)))
                e.Graphics.FillRectangle(bg, rect);

            if (selected)
                using (var pen = new Pen(ColCyan, 2))
                    e.Graphics.DrawLine(pen, rect.Left, rect.Bottom - 1, rect.Right, rect.Bottom - 1);

            using (var brush = new SolidBrush(selected ? ColCyan : ColDim))
            using (var sf    = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                e.Graphics.DrawString(tabControl.TabPages[e.Index].Text, new Font("Consolas", 9F, FontStyle.Bold), brush, rect, sf);
        }
    }
}
