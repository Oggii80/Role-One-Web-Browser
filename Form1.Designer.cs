namespace WebBrowser
{
    partial class roleOneBrowser
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtBoxAddressBar = new TextBox();
            btnGo = new Button();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            toggleThemeToolStripMenuItem = new ToolStripMenuItem();
            btnBack = new Button();
            btnForward = new Button();
            btnRefresh = new Button();
            btnHome = new Button();
            panelBookmarks = new Panel();
            btnRemoveBookmark = new Button();
            lstBookmarks = new ListBox();
            btnAddBookmark = new Button();
            lblBookmarks = new Label();
            webView21MainView = new Microsoft.Web.WebView2.WinForms.WebView2();
            menuStrip1.SuspendLayout();
            panelBookmarks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView21MainView).BeginInit();
            SuspendLayout();
            // 
            // txtBoxAddressBar
            // 
            txtBoxAddressBar.Location = new Point(242, 33);
            txtBoxAddressBar.Name = "txtBoxAddressBar";
            txtBoxAddressBar.Size = new Size(703, 23);
            txtBoxAddressBar.TabIndex = 1;
            txtBoxAddressBar.KeyDown += txtBoxAddressBar_KeyDown;
            // 
            // btnGo
            // 
            btnGo.Location = new Point(169, 33);
            btnGo.Name = "btnGo";
            btnGo.Size = new Size(67, 23);
            btnGo.TabIndex = 2;
            btnGo.Text = "Go";
            btnGo.UseVisualStyleBackColor = true;
            btnGo.Click += btnGo_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, viewToolStripMenuItem });
            menuStrip1.Location = new Point(200, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1081, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.X;
            exitToolStripMenuItem.Size = new Size(133, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toggleThemeToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "View";
            // 
            // toggleThemeToolStripMenuItem
            // 
            toggleThemeToolStripMenuItem.Name = "toggleThemeToolStripMenuItem";
            toggleThemeToolStripMenuItem.Size = new Size(150, 22);
            toggleThemeToolStripMenuItem.Text = "Toggle Theme";
            toggleThemeToolStripMenuItem.Click += toggleThemeToolStripMenuItem_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(951, 33);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnForward
            // 
            btnForward.Location = new Point(1032, 33);
            btnForward.Name = "btnForward";
            btnForward.Size = new Size(75, 23);
            btnForward.TabIndex = 5;
            btnForward.Text = "Forward";
            btnForward.UseVisualStyleBackColor = true;
            btnForward.Click += btnForward_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(1113, 33);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnHome
            // 
            btnHome.Location = new Point(1194, 33);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(75, 23);
            btnHome.TabIndex = 7;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // panelBookmarks
            // 
            panelBookmarks.Controls.Add(btnRemoveBookmark);
            panelBookmarks.Controls.Add(lstBookmarks);
            panelBookmarks.Controls.Add(btnAddBookmark);
            panelBookmarks.Controls.Add(lblBookmarks);
            panelBookmarks.Dock = DockStyle.Left;
            panelBookmarks.Location = new Point(0, 0);
            panelBookmarks.Name = "panelBookmarks";
            panelBookmarks.Size = new Size(200, 767);
            panelBookmarks.TabIndex = 12;
            // 
            // btnRemoveBookmark
            // 
            btnRemoveBookmark.Location = new Point(87, 567);
            btnRemoveBookmark.Name = "btnRemoveBookmark";
            btnRemoveBookmark.Size = new Size(81, 23);
            btnRemoveBookmark.TabIndex = 11;
            btnRemoveBookmark.Text = "Remove";
            btnRemoveBookmark.UseVisualStyleBackColor = true;
            btnRemoveBookmark.Click += btnRemoveBookmark_Click;
            // 
            // lstBookmarks
            // 
            lstBookmarks.FormattingEnabled = true;
            lstBookmarks.Location = new Point(12, 62);
            lstBookmarks.Name = "lstBookmarks";
            lstBookmarks.Size = new Size(151, 499);
            lstBookmarks.TabIndex = 9;
            lstBookmarks.SelectedIndexChanged += lstBookmarks_SelectedIndexChanged;
            lstBookmarks.MouseDoubleClick += lstBookmarks_MouseDoubleClick;
            // 
            // btnAddBookmark
            // 
            btnAddBookmark.Location = new Point(12, 567);
            btnAddBookmark.Name = "btnAddBookmark";
            btnAddBookmark.Size = new Size(69, 23);
            btnAddBookmark.TabIndex = 10;
            btnAddBookmark.Text = "Add";
            btnAddBookmark.UseVisualStyleBackColor = true;
            btnAddBookmark.Click += btnAddBookmark_Click;
            // 
            // lblBookmarks
            // 
            lblBookmarks.Anchor = AnchorStyles.None;
            lblBookmarks.AutoSize = true;
            lblBookmarks.Location = new Point(12, 36);
            lblBookmarks.Name = "lblBookmarks";
            lblBookmarks.Size = new Size(78, 15);
            lblBookmarks.TabIndex = 8;
            lblBookmarks.Text = "BOOKMARKS";
            lblBookmarks.TextAlign = ContentAlignment.TopCenter;
            // 
            // webView21MainView
            // 
            webView21MainView.AllowExternalDrop = true;
            webView21MainView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            webView21MainView.CreationProperties = null;
            webView21MainView.DefaultBackgroundColor = Color.White;
            webView21MainView.Location = new Point(169, 62);
            webView21MainView.Name = "webView21MainView";
            webView21MainView.Size = new Size(1100, 714);
            webView21MainView.Source = new Uri("https://www.google.com", UriKind.Absolute);
            webView21MainView.TabIndex = 0;
            webView21MainView.ZoomFactor = 1D;
            // 
            // roleOneBrowser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1281, 767);
            Controls.Add(btnHome);
            Controls.Add(btnRefresh);
            Controls.Add(btnForward);
            Controls.Add(btnBack);
            Controls.Add(btnGo);
            Controls.Add(txtBoxAddressBar);
            Controls.Add(webView21MainView);
            Controls.Add(menuStrip1);
            Controls.Add(panelBookmarks);
            MainMenuStrip = menuStrip1;
            Name = "roleOneBrowser";
            Text = "Role One Web Browser";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelBookmarks.ResumeLayout(false);
            panelBookmarks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)webView21MainView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtBoxAddressBar;
        private Button btnGo;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private Button btnBack;
        private Button btnForward;
        private Button btnRefresh;
        private Button btnHome;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem toggleThemeToolStripMenuItem;
        private Panel panelBookmarks;
        private Button btnRemoveBookmark;
        private ListBox lstBookmarks;
        private Button btnAddBookmark;
        private Label lblBookmarks;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21MainView;
    }
}
