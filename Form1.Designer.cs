namespace CyberBotPart3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader         = new System.Windows.Forms.Panel();
            this.lblAscii          = new System.Windows.Forms.Label();
            this.tabControl        = new System.Windows.Forms.TabControl();

            // ── Chat Tab ──
            this.tabChat           = new System.Windows.Forms.TabPage();
            this.pnlChatBottom     = new System.Windows.Forms.Panel();
            this.txtInput          = new System.Windows.Forms.TextBox();
            this.btnSend           = new System.Windows.Forms.Button();
            this.btnClear          = new System.Windows.Forms.Button();
            this.btnMemory         = new System.Windows.Forms.Button();
            this.pnlChatSplit      = new System.Windows.Forms.SplitContainer();
            this.pnlSidebar        = new System.Windows.Forms.Panel();
            this.lblSideTopics     = new System.Windows.Forms.Label();
            this.btnQPhishing      = new System.Windows.Forms.Button();
            this.btnQPassword      = new System.Windows.Forms.Button();
            this.btnQMalware       = new System.Windows.Forms.Button();
            this.btnQRansomware    = new System.Windows.Forms.Button();
            this.btnQ2FA           = new System.Windows.Forms.Button();
            this.btnQBrowsing      = new System.Windows.Forms.Button();
            this.btnQVPN           = new System.Windows.Forms.Button();
            this.btnQSocEng        = new System.Windows.Forms.Button();
            this.btnQIdTheft       = new System.Windows.Forms.Button();
            this.btnQScam          = new System.Windows.Forms.Button();
            this.lblSideActions    = new System.Windows.Forms.Label();
            this.btnQQuiz          = new System.Windows.Forms.Button();
            this.btnQAddTask       = new System.Windows.Forms.Button();
            this.btnQViewTasks     = new System.Windows.Forms.Button();
            this.btnQShowLog       = new System.Windows.Forms.Button();
            this.btnQTellMore      = new System.Windows.Forms.Button();
            this.rtbChat           = new System.Windows.Forms.RichTextBox();

            // ── Tasks Tab ──
            this.tabTasks          = new System.Windows.Forms.TabPage();
            this.pnlTaskForm       = new System.Windows.Forms.Panel();
            this.lblTaskHeader     = new System.Windows.Forms.Label();
            this.lblTaskTitle      = new System.Windows.Forms.Label();
            this.txtTaskTitle      = new System.Windows.Forms.TextBox();
            this.lblTaskDesc       = new System.Windows.Forms.Label();
            this.txtTaskDesc       = new System.Windows.Forms.TextBox();
            this.lblTaskReminder   = new System.Windows.Forms.Label();
            this.txtTaskReminder   = new System.Windows.Forms.TextBox();
            this.btnAddTask        = new System.Windows.Forms.Button();
            this.lblTaskListHeader = new System.Windows.Forms.Label();
            this.lvTasks           = new System.Windows.Forms.ListView();
            this.colId             = new System.Windows.Forms.ColumnHeader();
            this.colTitle          = new System.Windows.Forms.ColumnHeader();
            this.colDesc           = new System.Windows.Forms.ColumnHeader();
            this.colReminder       = new System.Windows.Forms.ColumnHeader();
            this.colStatus         = new System.Windows.Forms.ColumnHeader();
            this.colDate           = new System.Windows.Forms.ColumnHeader();
            this.pnlTaskBtns       = new System.Windows.Forms.Panel();
            this.btnMarkDone       = new System.Windows.Forms.Button();
            this.btnDeleteTask     = new System.Windows.Forms.Button();
            this.btnRefreshTasks   = new System.Windows.Forms.Button();

            // ── Quiz Tab ──
            this.tabQuiz           = new System.Windows.Forms.TabPage();
            this.pnlQuiz           = new System.Windows.Forms.Panel();
            this.lblQuizHeader     = new System.Windows.Forms.Label();
            this.lblQuizScore      = new System.Windows.Forms.Label();
            this.progressBarQuiz   = new System.Windows.Forms.ProgressBar();
            this.lblQuestion       = new System.Windows.Forms.Label();
            this.btnOptA           = new System.Windows.Forms.Button();
            this.btnOptB           = new System.Windows.Forms.Button();
            this.btnOptC           = new System.Windows.Forms.Button();
            this.btnOptD           = new System.Windows.Forms.Button();
            this.btnTrue           = new System.Windows.Forms.Button();
            this.btnFalse          = new System.Windows.Forms.Button();
            this.lblFeedback       = new System.Windows.Forms.Label();
            this.btnStartQuiz      = new System.Windows.Forms.Button();
            this.btnNextQuestion   = new System.Windows.Forms.Button();

            // ── Log Tab ──
            this.tabLog            = new System.Windows.Forms.TabPage();
            this.lblLogHeader      = new System.Windows.Forms.Label();
            this.lstLog            = new System.Windows.Forms.ListBox();
            this.btnRefreshLog     = new System.Windows.Forms.Button();
            this.btnClearLog       = new System.Windows.Forms.Button();

            // ── Suspend ──
            ((System.ComponentModel.ISupportInitialize)(this.pnlChatSplit)).BeginInit();
            this.pnlChatSplit.Panel1.SuspendLayout();
            this.pnlChatSplit.Panel2.SuspendLayout();
            this.pnlChatSplit.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabChat.SuspendLayout();
            this.pnlChatBottom.SuspendLayout();
            this.tabTasks.SuspendLayout();
            this.pnlTaskForm.SuspendLayout();
            this.pnlTaskBtns.SuspendLayout();
            this.tabQuiz.SuspendLayout();
            this.pnlQuiz.SuspendLayout();
            this.tabLog.SuspendLayout();
            this.SuspendLayout();

            // ══════════════════════════════════════════
            //  HEADER PANEL
            // ══════════════════════════════════════════
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(12, 12, 28);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 90;
            this.pnlHeader.Controls.Add(this.lblAscii);

            this.lblAscii.AutoSize = false;
            this.lblAscii.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAscii.Font = new System.Drawing.Font("Consolas", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAscii.ForeColor = System.Drawing.Color.FromArgb(0, 210, 210);
            this.lblAscii.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAscii.Text =
                "  /\\_/\\    ╔═══════════════════════════════════════════════════════════╗\r\n" +
                " ( o.o )   ║   CYBERBOT v3.0  —  Cybersecurity Awareness Bot (POE)   ║\r\n" +
                "  > ^ <    ║   Chat · Tasks · Quiz · Activity Log · NLP · Sentiment  ║\r\n" +
                " /|   |\\   ╚═══════════════════════════════════════════════════════════╝";

            // ══════════════════════════════════════════
            //  TAB CONTROL
            // ══════════════════════════════════════════
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.tabControl.Controls.Add(this.tabChat);
            this.tabControl.Controls.Add(this.tabTasks);
            this.tabControl.Controls.Add(this.tabQuiz);
            this.tabControl.Controls.Add(this.tabLog);
            this.tabControl.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControl.ItemSize = new System.Drawing.Size(160, 32);
            this.tabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tabControl_DrawItem);

            // ══════════════════════════════════════════
            //  CHAT TAB
            // ══════════════════════════════════════════
            this.tabChat.Text = "💬  Chat";
            this.tabChat.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.tabChat.Controls.Add(this.pnlChatSplit);
            this.tabChat.Controls.Add(this.pnlChatBottom);

            // Sidebar
            this.pnlChatSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChatSplit.SplitterDistance = 195;
            this.pnlChatSplit.SplitterWidth = 1;
            this.pnlChatSplit.BackColor = System.Drawing.Color.FromArgb(37, 37, 72);

            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(18, 18, 42);
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(6, 8, 6, 6);
            this.pnlSidebar.AutoScroll = true;

            // Sidebar topic label
            this.lblSideTopics.Text = "── QUICK TOPICS ──";
            this.lblSideTopics.Font = new System.Drawing.Font("Consolas", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSideTopics.ForeColor = System.Drawing.Color.FromArgb(58, 58, 90);
            this.lblSideTopics.AutoSize = false;
            this.lblSideTopics.Width = 183;
            this.lblSideTopics.Height = 18;
            this.lblSideTopics.Location = new System.Drawing.Point(6, 8);
            this.lblSideTopics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.SetupSideBtn(this.btnQPhishing,   "🎣 Phishing",          26);
            this.SetupSideBtn(this.btnQPassword,   "🔐 Passwords",         52);
            this.SetupSideBtn(this.btnQMalware,    "🦠 Malware",           78);
            this.SetupSideBtn(this.btnQRansomware, "💀 Ransomware",       104);
            this.SetupSideBtn(this.btnQ2FA,        "🛡 Two-Factor Auth",   130);
            this.SetupSideBtn(this.btnQBrowsing,   "🌐 Safe Browsing",    156);
            this.SetupSideBtn(this.btnQVPN,        "🔒 VPN",              182);
            this.SetupSideBtn(this.btnQSocEng,     "🎭 Social Engineering",208);
            this.SetupSideBtn(this.btnQIdTheft,    "🪪 Identity Theft",   234);
            this.SetupSideBtn(this.btnQScam,       "⚠ SA Scams",          260);

            this.lblSideActions.Text = "── ACTIONS ──";
            this.lblSideActions.Font = new System.Drawing.Font("Consolas", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblSideActions.ForeColor = System.Drawing.Color.FromArgb(58, 58, 90);
            this.lblSideActions.AutoSize = false;
            this.lblSideActions.Width = 183;
            this.lblSideActions.Height = 18;
            this.lblSideActions.Location = new System.Drawing.Point(6, 292);
            this.lblSideActions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.SetupSideBtn(this.btnQQuiz,      "🎯 Start Quiz",        310);
            this.SetupSideBtn(this.btnQAddTask,   "➕ Add Task",          336);
            this.SetupSideBtn(this.btnQViewTasks, "📋 View Tasks",        362);
            this.SetupSideBtn(this.btnQShowLog,   "🕐 Activity Log",      388);
            this.SetupSideBtn(this.btnQTellMore,  "➡ Tell Me More",       414);

            this.pnlSidebar.Controls.Add(this.lblSideTopics);
            this.pnlSidebar.Controls.Add(this.btnQPhishing);
            this.pnlSidebar.Controls.Add(this.btnQPassword);
            this.pnlSidebar.Controls.Add(this.btnQMalware);
            this.pnlSidebar.Controls.Add(this.btnQRansomware);
            this.pnlSidebar.Controls.Add(this.btnQ2FA);
            this.pnlSidebar.Controls.Add(this.btnQBrowsing);
            this.pnlSidebar.Controls.Add(this.btnQVPN);
            this.pnlSidebar.Controls.Add(this.btnQSocEng);
            this.pnlSidebar.Controls.Add(this.btnQIdTheft);
            this.pnlSidebar.Controls.Add(this.btnQScam);
            this.pnlSidebar.Controls.Add(this.lblSideActions);
            this.pnlSidebar.Controls.Add(this.btnQQuiz);
            this.pnlSidebar.Controls.Add(this.btnQAddTask);
            this.pnlSidebar.Controls.Add(this.btnQViewTasks);
            this.pnlSidebar.Controls.Add(this.btnQShowLog);
            this.pnlSidebar.Controls.Add(this.btnQTellMore);

            this.pnlChatSplit.Panel1.Controls.Add(this.pnlSidebar);

            // Chat RichTextBox
            this.rtbChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbChat.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.rtbChat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbChat.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.rtbChat.ForeColor = System.Drawing.Color.FromArgb(220, 220, 232);
            this.rtbChat.ReadOnly = true;
            this.rtbChat.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbChat.Padding = new System.Windows.Forms.Padding(6);

            this.pnlChatSplit.Panel2.Controls.Add(this.rtbChat);

            // Input bar
            this.pnlChatBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChatBottom.Height = 52;
            this.pnlChatBottom.BackColor = System.Drawing.Color.FromArgb(18, 18, 42);
            this.pnlChatBottom.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.pnlChatBottom.Controls.Add(this.txtInput);
            this.pnlChatBottom.Controls.Add(this.btnSend);
            this.pnlChatBottom.Controls.Add(this.btnClear);
            this.pnlChatBottom.Controls.Add(this.btnMemory);

            this.txtInput.BackColor = System.Drawing.Color.FromArgb(26, 26, 53);
            this.txtInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInput.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtInput.ForeColor = System.Drawing.Color.FromArgb(220, 220, 232);
            this.txtInput.Location = new System.Drawing.Point(8, 12);
            this.txtInput.Size = new System.Drawing.Size(420, 28);

            this.btnSend.BackColor = System.Drawing.Color.FromArgb(0, 150, 180);
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(436, 10);
            this.btnSend.Size = new System.Drawing.Size(80, 32);
            this.btnSend.Text = "Send ▶";

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(50, 30, 70);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(180, 120, 255);
            this.btnClear.Location = new System.Drawing.Point(524, 10);
            this.btnClear.Size = new System.Drawing.Size(75, 32);
            this.btnClear.Text = "Clear";

            this.btnMemory.BackColor = System.Drawing.Color.FromArgb(20, 40, 60);
            this.btnMemory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMemory.FlatAppearance.BorderSize = 0;
            this.btnMemory.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnMemory.ForeColor = System.Drawing.Color.FromArgb(100, 180, 255);
            this.btnMemory.Location = new System.Drawing.Point(607, 10);
            this.btnMemory.Size = new System.Drawing.Size(105, 32);
            this.btnMemory.Text = "🧠 Memory";

            // ══════════════════════════════════════════
            //  TASKS TAB
            // ══════════════════════════════════════════
            this.tabTasks.Text = "✅  Tasks";
            this.tabTasks.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.tabTasks.Controls.Add(this.lvTasks);
            this.tabTasks.Controls.Add(this.pnlTaskBtns);
            this.tabTasks.Controls.Add(this.lblTaskListHeader);
            this.tabTasks.Controls.Add(this.pnlTaskForm);

            // Task form panel
            this.pnlTaskForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTaskForm.Height = 120;
            this.pnlTaskForm.BackColor = System.Drawing.Color.FromArgb(18, 18, 42);
            this.pnlTaskForm.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlTaskForm.Controls.Add(this.lblTaskHeader);
            this.pnlTaskForm.Controls.Add(this.lblTaskTitle);
            this.pnlTaskForm.Controls.Add(this.txtTaskTitle);
            this.pnlTaskForm.Controls.Add(this.lblTaskDesc);
            this.pnlTaskForm.Controls.Add(this.txtTaskDesc);
            this.pnlTaskForm.Controls.Add(this.lblTaskReminder);
            this.pnlTaskForm.Controls.Add(this.txtTaskReminder);
            this.pnlTaskForm.Controls.Add(this.btnAddTask);

            this.lblTaskHeader.Text = "➕  Add New Cybersecurity Task";
            this.lblTaskHeader.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.lblTaskHeader.ForeColor = System.Drawing.Color.FromArgb(0, 210, 210);
            this.lblTaskHeader.Location = new System.Drawing.Point(12, 10);
            this.lblTaskHeader.AutoSize = true;

            this.lblTaskTitle.Text = "Title:";
            this.lblTaskTitle.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblTaskTitle.ForeColor = System.Drawing.Color.FromArgb(180, 180, 210);
            this.lblTaskTitle.Location = new System.Drawing.Point(12, 40);
            this.lblTaskTitle.AutoSize = true;

            this.txtTaskTitle.Location = new System.Drawing.Point(70, 37);
            this.txtTaskTitle.Size = new System.Drawing.Size(340, 22);
            this.txtTaskTitle.BackColor = System.Drawing.Color.FromArgb(26, 26, 53);
            this.txtTaskTitle.ForeColor = System.Drawing.Color.FromArgb(220, 220, 232);
            this.txtTaskTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTaskTitle.Font = new System.Drawing.Font("Consolas", 9F);
        

            this.lblTaskDesc.Text = "Notes:";
            this.lblTaskDesc.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblTaskDesc.ForeColor = System.Drawing.Color.FromArgb(180, 180, 210);
            this.lblTaskDesc.Location = new System.Drawing.Point(12, 70);
            this.lblTaskDesc.AutoSize = true;

            this.txtTaskDesc.Location = new System.Drawing.Point(70, 67);
            this.txtTaskDesc.Size = new System.Drawing.Size(240, 22);
            this.txtTaskDesc.BackColor = System.Drawing.Color.FromArgb(26, 26, 53);
            this.txtTaskDesc.ForeColor = System.Drawing.Color.FromArgb(220, 220, 232);
            this.txtTaskDesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTaskDesc.Font = new System.Drawing.Font("Consolas", 9F);

            this.lblTaskReminder.Text = "Reminder:";
            this.lblTaskReminder.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblTaskReminder.ForeColor = System.Drawing.Color.FromArgb(180, 180, 210);
            this.lblTaskReminder.Location = new System.Drawing.Point(322, 70);
            this.lblTaskReminder.AutoSize = true;

            this.txtTaskReminder.Location = new System.Drawing.Point(412, 67);
            this.txtTaskReminder.Size = new System.Drawing.Size(130, 22);
            this.txtTaskReminder.BackColor = System.Drawing.Color.FromArgb(26, 26, 53);
            this.txtTaskReminder.ForeColor = System.Drawing.Color.FromArgb(220, 220, 232);
            this.txtTaskReminder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTaskReminder.Font = new System.Drawing.Font("Consolas", 9F);
      

            this.btnAddTask.Location = new System.Drawing.Point(560, 52);
            this.btnAddTask.Size = new System.Drawing.Size(110, 36);
            this.btnAddTask.Text = "Add Task";
            this.btnAddTask.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddTask.BackColor = System.Drawing.Color.FromArgb(0, 150, 180);
            this.btnAddTask.ForeColor = System.Drawing.Color.White;
            this.btnAddTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTask.FlatAppearance.BorderSize = 0;

            this.lblTaskListHeader.Text = "  📋  My Cybersecurity Tasks";
            this.lblTaskListHeader.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblTaskListHeader.ForeColor = System.Drawing.Color.FromArgb(0, 210, 210);
            this.lblTaskListHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTaskListHeader.Height = 30;
            this.lblTaskListHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTaskListHeader.BackColor = System.Drawing.Color.FromArgb(16, 16, 36);

            // ListView for tasks
            this.lvTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvTasks.BackColor = System.Drawing.Color.FromArgb(16, 16, 36);
            this.lvTasks.ForeColor = System.Drawing.Color.FromArgb(220, 220, 232);
            this.lvTasks.Font = new System.Drawing.Font("Consolas", 9F);
            this.lvTasks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvTasks.FullRowSelect = true;
            this.lvTasks.GridLines = true;
            this.lvTasks.View = System.Windows.Forms.View.Details;
            this.lvTasks.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.colId.Text = "ID"; this.colId.Width = 40;
            this.colTitle.Text = "Task Title"; this.colTitle.Width = 280;
            this.colDesc.Text = "Notes"; this.colDesc.Width = 200;
            this.colReminder.Text = "Reminder"; this.colReminder.Width = 110;
            this.colStatus.Text = "Status"; this.colStatus.Width = 90;
            this.colDate.Text = "Added"; this.colDate.Width = 130;
            this.lvTasks.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colId, this.colTitle, this.colDesc, this.colReminder, this.colStatus, this.colDate });

            // Task buttons panel
            this.pnlTaskBtns.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTaskBtns.Height = 48;
            this.pnlTaskBtns.BackColor = System.Drawing.Color.FromArgb(18, 18, 42);
            this.pnlTaskBtns.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlTaskBtns.Controls.Add(this.btnMarkDone);
            this.pnlTaskBtns.Controls.Add(this.btnDeleteTask);
            this.pnlTaskBtns.Controls.Add(this.btnRefreshTasks);

            this.btnMarkDone.Location = new System.Drawing.Point(10, 8);
            this.btnMarkDone.Size = new System.Drawing.Size(140, 32);
            this.btnMarkDone.Text = "✓  Mark Complete";
            this.btnMarkDone.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnMarkDone.BackColor = System.Drawing.Color.FromArgb(20, 80, 40);
            this.btnMarkDone.ForeColor = System.Drawing.Color.FromArgb(100, 220, 100);
            this.btnMarkDone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkDone.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40, 120, 60);

            this.btnDeleteTask.Location = new System.Drawing.Point(160, 8);
            this.btnDeleteTask.Size = new System.Drawing.Size(120, 32);
            this.btnDeleteTask.Text = "✕  Delete Task";
            this.btnDeleteTask.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteTask.BackColor = System.Drawing.Color.FromArgb(70, 20, 20);
            this.btnDeleteTask.ForeColor = System.Drawing.Color.FromArgb(255, 85, 85);
            this.btnDeleteTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteTask.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 40, 40);

            this.btnRefreshTasks.Location = new System.Drawing.Point(290, 8);
            this.btnRefreshTasks.Size = new System.Drawing.Size(100, 32);
            this.btnRefreshTasks.Text = "↻ Refresh";
            this.btnRefreshTasks.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefreshTasks.BackColor = System.Drawing.Color.FromArgb(26, 26, 53);
            this.btnRefreshTasks.ForeColor = System.Drawing.Color.FromArgb(140, 140, 200);
            this.btnRefreshTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshTasks.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(50, 50, 90);

            // ══════════════════════════════════════════
            //  QUIZ TAB
            // ══════════════════════════════════════════
            this.tabQuiz.Text = "🎯  Quiz";
            this.tabQuiz.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.tabQuiz.Controls.Add(this.pnlQuiz);

            this.pnlQuiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuiz.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.pnlQuiz.AutoScroll = true;
            this.pnlQuiz.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.pnlQuiz.Controls.Add(this.lblQuizHeader);
            this.pnlQuiz.Controls.Add(this.lblQuizScore);
            this.pnlQuiz.Controls.Add(this.progressBarQuiz);
            this.pnlQuiz.Controls.Add(this.lblQuestion);
            this.pnlQuiz.Controls.Add(this.btnOptA);
            this.pnlQuiz.Controls.Add(this.btnOptB);
            this.pnlQuiz.Controls.Add(this.btnOptC);
            this.pnlQuiz.Controls.Add(this.btnOptD);
            this.pnlQuiz.Controls.Add(this.btnTrue);
            this.pnlQuiz.Controls.Add(this.btnFalse);
            this.pnlQuiz.Controls.Add(this.lblFeedback);
            this.pnlQuiz.Controls.Add(this.btnStartQuiz);
            this.pnlQuiz.Controls.Add(this.btnNextQuestion);

            this.lblQuizHeader.Text = "🎯  Cybersecurity Quiz";
            this.lblQuizHeader.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblQuizHeader.ForeColor = System.Drawing.Color.FromArgb(68, 136, 255);
            this.lblQuizHeader.Location = new System.Drawing.Point(30, 20);
            this.lblQuizHeader.AutoSize = true;

            this.lblQuizScore.Text = "Question 0 of 12  ·  Score: 0";
            this.lblQuizScore.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblQuizScore.ForeColor = System.Drawing.Color.FromArgb(120, 120, 180);
            this.lblQuizScore.Location = new System.Drawing.Point(30, 58);
            this.lblQuizScore.AutoSize = true;
            this.lblQuizScore.Visible = false;

            this.progressBarQuiz.Location = new System.Drawing.Point(30, 78);
            this.progressBarQuiz.Size = new System.Drawing.Size(680, 8);
            this.progressBarQuiz.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBarQuiz.BackColor = System.Drawing.Color.FromArgb(26, 26, 53);
            this.progressBarQuiz.ForeColor = System.Drawing.Color.FromArgb(68, 136, 255);
            this.progressBarQuiz.Visible = false;

            this.lblQuestion.Text = "Click 'Start Quiz' to begin!\n\n12 questions covering:\n• Phishing & Scams\n• Passwords & 2FA\n• Malware & Ransomware\n• Safe Browsing & Privacy\n• Social Engineering";
            this.lblQuestion.Font = new System.Drawing.Font("Consolas", 11F);
            this.lblQuestion.ForeColor = System.Drawing.Color.FromArgb(220, 220, 232);
            this.lblQuestion.Location = new System.Drawing.Point(30, 100);
            this.lblQuestion.Size = new System.Drawing.Size(680, 140);

            foreach (var b in new[] { this.btnOptA, this.btnOptB, this.btnOptC, this.btnOptD })
            {
                b.Size = new System.Drawing.Size(680, 38);
                b.Font = new System.Drawing.Font("Consolas", 9.5F);
                b.BackColor = System.Drawing.Color.FromArgb(22, 22, 48);
                b.ForeColor = System.Drawing.Color.FromArgb(220, 220, 232);
                b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                b.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(50, 50, 90);
                b.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                b.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
                b.Visible = false;
            }
            this.btnOptA.Location = new System.Drawing.Point(30, 252);
            this.btnOptB.Location = new System.Drawing.Point(30, 298);
            this.btnOptC.Location = new System.Drawing.Point(30, 344);
            this.btnOptD.Location = new System.Drawing.Point(30, 390);

            this.btnTrue.Size = new System.Drawing.Size(330, 42);
            this.btnTrue.Location = new System.Drawing.Point(30, 252);
            this.btnTrue.Text = "TRUE";
            this.btnTrue.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.btnTrue.BackColor = System.Drawing.Color.FromArgb(20, 60, 30);
            this.btnTrue.ForeColor = System.Drawing.Color.FromArgb(100, 220, 100);
            this.btnTrue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrue.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40, 100, 50);
            this.btnTrue.Visible = false;

            this.btnFalse.Size = new System.Drawing.Size(330, 42);
            this.btnFalse.Location = new System.Drawing.Point(380, 252);
            this.btnFalse.Text = "FALSE";
            this.btnFalse.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.btnFalse.BackColor = System.Drawing.Color.FromArgb(60, 20, 20);
            this.btnFalse.ForeColor = System.Drawing.Color.FromArgb(255, 85, 85);
            this.btnFalse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFalse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(100, 40, 40);
            this.btnFalse.Visible = false;

            this.lblFeedback.Location = new System.Drawing.Point(30, 450);
            this.lblFeedback.Size = new System.Drawing.Size(680, 80);
            this.lblFeedback.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lblFeedback.ForeColor = System.Drawing.Color.FromArgb(220, 220, 232);
            this.lblFeedback.Visible = false;

            this.btnStartQuiz.Location = new System.Drawing.Point(30, 260);
            this.btnStartQuiz.Size = new System.Drawing.Size(160, 42);
            this.btnStartQuiz.Text = "▶  Start Quiz";
            this.btnStartQuiz.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.btnStartQuiz.BackColor = System.Drawing.Color.FromArgb(30, 80, 200);
            this.btnStartQuiz.ForeColor = System.Drawing.Color.White;
            this.btnStartQuiz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartQuiz.FlatAppearance.BorderSize = 0;

            this.btnNextQuestion.Location = new System.Drawing.Point(30, 540);
            this.btnNextQuestion.Size = new System.Drawing.Size(160, 36);
            this.btnNextQuestion.Text = "Next ▶";
            this.btnNextQuestion.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnNextQuestion.BackColor = System.Drawing.Color.FromArgb(30, 80, 200);
            this.btnNextQuestion.ForeColor = System.Drawing.Color.White;
            this.btnNextQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextQuestion.FlatAppearance.BorderSize = 0;
            this.btnNextQuestion.Visible = false;

            // ══════════════════════════════════════════
            //  ACTIVITY LOG TAB
            // ══════════════════════════════════════════
            this.tabLog.Text = "📋  Activity Log";
            this.tabLog.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.tabLog.Controls.Add(this.lstLog);
            this.tabLog.Controls.Add(this.lblLogHeader);
            this.tabLog.Controls.Add(this.btnRefreshLog);
            this.tabLog.Controls.Add(this.btnClearLog);

            this.lblLogHeader.Text = "  📋  Activity Log — last 10 actions with timestamps";
            this.lblLogHeader.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblLogHeader.ForeColor = System.Drawing.Color.FromArgb(100, 220, 100);
            this.lblLogHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogHeader.Height = 36;
            this.lblLogHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLogHeader.BackColor = System.Drawing.Color.FromArgb(16, 16, 36);

            this.lstLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstLog.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.lstLog.ForeColor = System.Drawing.Color.FromArgb(200, 220, 200);
            this.lstLog.Font = new System.Drawing.Font("Consolas", 10F);
            this.lstLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstLog.ItemHeight = 22;

            this.btnRefreshLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnRefreshLog.Height = 36;
            this.btnRefreshLog.Text = "↻  Refresh Log";
            this.btnRefreshLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefreshLog.BackColor = System.Drawing.Color.FromArgb(26, 26, 53);
            this.btnRefreshLog.ForeColor = System.Drawing.Color.FromArgb(100, 220, 100);
            this.btnRefreshLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshLog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40, 80, 40);

            this.btnClearLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnClearLog.Height = 36;
            this.btnClearLog.Text = "🗑  Clear Log";
            this.btnClearLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearLog.BackColor = System.Drawing.Color.FromArgb(40, 20, 20);
            this.btnClearLog.ForeColor = System.Drawing.Color.FromArgb(200, 80, 80);
            this.btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 40, 40);

            // ══════════════════════════════════════════
            //  MAIN FORM
            // ══════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.MinimumSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Consolas", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(220, 220, 232);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CyberBot v3.0 — Cybersecurity Awareness Bot (POE)";

            // ── Wire events ──
            this.btnSend.Click    += new System.EventHandler(this.btnSend_Click);
            this.txtInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInput_KeyDown);
            this.btnClear.Click   += new System.EventHandler(this.btnClear_Click);
            this.btnMemory.Click  += new System.EventHandler(this.btnMemory_Click);

            this.btnQPhishing.Click   += (s, e) => QuickSend("Tell me about phishing");
            this.btnQPassword.Click   += (s, e) => QuickSend("How do I create a strong password?");
            this.btnQMalware.Click    += (s, e) => QuickSend("What is malware?");
            this.btnQRansomware.Click += (s, e) => QuickSend("Tell me about ransomware");
            this.btnQ2FA.Click        += (s, e) => QuickSend("What is two-factor authentication?");
            this.btnQBrowsing.Click   += (s, e) => QuickSend("How do I browse safely online?");
            this.btnQVPN.Click        += (s, e) => QuickSend("What is a VPN?");
            this.btnQSocEng.Click     += (s, e) => QuickSend("Tell me about social engineering");
            this.btnQIdTheft.Click    += (s, e) => QuickSend("How do I protect against identity theft?");
            this.btnQScam.Click       += (s, e) => QuickSend("Tell me about scams in South Africa");
            this.btnQQuiz.Click       += (s, e) => QuickSend("start quiz");
            this.btnQAddTask.Click    += (s, e) => QuickSend("add task Enable 2FA on all accounts");
            this.btnQViewTasks.Click  += (s, e) => QuickSend("view tasks");
            this.btnQShowLog.Click    += (s, e) => QuickSend("show log");
            this.btnQTellMore.Click   += (s, e) => QuickSend("tell me more");

            this.btnAddTask.Click      += new System.EventHandler(this.btnAddTask_Click);
            this.btnMarkDone.Click     += new System.EventHandler(this.btnMarkDone_Click);
            this.btnDeleteTask.Click   += new System.EventHandler(this.btnDeleteTask_Click);
            this.btnRefreshTasks.Click += new System.EventHandler(this.btnRefreshTasks_Click);

            this.btnStartQuiz.Click    += new System.EventHandler(this.btnStartQuiz_Click);
            this.btnNextQuestion.Click += new System.EventHandler(this.btnNextQuestion_Click);
            this.btnOptA.Click  += (s, e) => CheckAnswer("A");
            this.btnOptB.Click  += (s, e) => CheckAnswer("B");
            this.btnOptC.Click  += (s, e) => CheckAnswer("C");
            this.btnOptD.Click  += (s, e) => CheckAnswer("D");
            this.btnTrue.Click  += (s, e) => CheckAnswer("True");
            this.btnFalse.Click += (s, e) => CheckAnswer("False");

            this.btnRefreshLog.Click += new System.EventHandler(this.btnRefreshLog_Click);
            this.btnClearLog.Click   += new System.EventHandler(this.btnClearLog_Click);

            this.Load += new System.EventHandler(this.Form1_Load);

            // ── Resume ──
            this.pnlChatSplit.Panel1.ResumeLayout(false);
            this.pnlChatSplit.Panel2.ResumeLayout(false);
            this.pnlChatSplit.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabChat.ResumeLayout(false);
            this.pnlChatBottom.ResumeLayout(false);
            this.pnlChatBottom.PerformLayout();
            this.tabTasks.ResumeLayout(false);
            this.pnlTaskForm.ResumeLayout(false);
            this.pnlTaskForm.PerformLayout();
            this.pnlTaskBtns.ResumeLayout(false);
            this.tabQuiz.ResumeLayout(false);
            this.pnlQuiz.ResumeLayout(false);
            this.pnlQuiz.PerformLayout();
            this.tabLog.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // Helper to set up sidebar buttons uniformly
        private void SetupSideBtn(System.Windows.Forms.Button btn, string text, int y)
        {
            btn.Text = text;
            btn.Location = new System.Drawing.Point(6, y);
            btn.Size = new System.Drawing.Size(183, 22);
            btn.Font = new System.Drawing.Font("Consolas", 8.5F);
            btn.BackColor = System.Drawing.Color.Transparent;
            btn.ForeColor = System.Drawing.Color.FromArgb(136, 136, 170);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 37, 72);
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
        }

        // Control declarations
        private System.Windows.Forms.Panel           pnlHeader;
        private System.Windows.Forms.Label           lblAscii;
        private System.Windows.Forms.TabControl      tabControl;
        private System.Windows.Forms.TabPage         tabChat, tabTasks, tabQuiz, tabLog;
        private System.Windows.Forms.SplitContainer  pnlChatSplit;
        private System.Windows.Forms.Panel           pnlSidebar, pnlChatBottom, pnlTaskForm, pnlTaskBtns, pnlQuiz;
        private System.Windows.Forms.Label           lblSideTopics, lblSideActions;
        private System.Windows.Forms.Button          btnQPhishing, btnQPassword, btnQMalware, btnQRansomware;
        private System.Windows.Forms.Button          btnQ2FA, btnQBrowsing, btnQVPN, btnQSocEng, btnQIdTheft, btnQScam;
        private System.Windows.Forms.Button          btnQQuiz, btnQAddTask, btnQViewTasks, btnQShowLog, btnQTellMore;
        private System.Windows.Forms.RichTextBox     rtbChat;
        private System.Windows.Forms.TextBox         txtInput;
        private System.Windows.Forms.Button          btnSend, btnClear, btnMemory;
        private System.Windows.Forms.Label           lblTaskHeader, lblTaskTitle, lblTaskDesc, lblTaskReminder, lblTaskListHeader;
        private System.Windows.Forms.TextBox         txtTaskTitle, txtTaskDesc, txtTaskReminder;
        private System.Windows.Forms.Button          btnAddTask, btnMarkDone, btnDeleteTask, btnRefreshTasks;
        private System.Windows.Forms.ListView        lvTasks;
        private System.Windows.Forms.ColumnHeader    colId, colTitle, colDesc, colReminder, colStatus, colDate;
        private System.Windows.Forms.Label           lblQuizHeader, lblQuizScore, lblQuestion, lblFeedback;
        private System.Windows.Forms.ProgressBar     progressBarQuiz;
        private System.Windows.Forms.Button          btnOptA, btnOptB, btnOptC, btnOptD;
        private System.Windows.Forms.Button          btnTrue, btnFalse, btnStartQuiz, btnNextQuestion;
        private System.Windows.Forms.Label           lblLogHeader;
        private System.Windows.Forms.ListBox         lstLog;
        private System.Windows.Forms.Button          btnRefreshLog, btnClearLog;
    }
}
