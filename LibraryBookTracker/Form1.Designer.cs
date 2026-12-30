namespace LibraryBookTracker
{
    partial class FormDashboard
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
            panelHeader = new Panel();
            btnLogout = new Button();
            lblUser = new Label();
            lblDashboard = new Label();
            lblTitle = new Label();
            panelFooter = new Panel();
            lblFooterVersion = new Label();
            lblFooterStatus = new Label();
            lblFooterApp = new Label();
            panelMain = new Panel();
            btnNotifications = new Button();
            btnReports = new Button();
            btnTrackOverdue = new Button();
            btnReturnBook = new Button();
            btnBorrowBook = new Button();
            btnManageBooks = new Button();
            lblModules = new Label();
            panelStatOverdue = new Panel();
            lblOverdueNote = new Label();
            lblOverdueValue = new Label();
            lblOverdueCaption = new Label();
            panelStatBorrowed = new Panel();
            lblBorrowedNote = new Label();
            lblBorrowedValue = new Label();
            lblBorrowedCaption = new Label();
            panelStatAvailable = new Panel();
            lblAvailableNote = new Label();
            lblAAvailableValue = new Label();
            lblAvailableCaption = new Label();
            panelStatTotal = new Panel();
            lblTotalNote = new Label();
            lblTotalValue = new Label();
            lblTotalCaption = new Label();
            lblWelcomeSub = new Label();
            lblWelcome = new Label();
            panelHeader.SuspendLayout();
            panelFooter.SuspendLayout();
            panelMain.SuspendLayout();
            panelStatOverdue.SuspendLayout();
            panelStatBorrowed.SuspendLayout();
            panelStatAvailable.SuspendLayout();
            panelStatTotal.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(30, 58, 138);
            panelHeader.Controls.Add(btnLogout);
            panelHeader.Controls.Add(lblUser);
            panelHeader.Controls.Add(lblDashboard);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1182, 70);
            panelHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.White;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.FromArgb(30, 58, 138);
            btnLogout.Location = new Point(1055, 18);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(114, 34);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblUser
            // 
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.AutoSize = true;
            lblUser.BackColor = Color.Transparent;
            lblUser.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUser.ForeColor = Color.White;
            lblUser.Location = new Point(855, 28);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(175, 23);
            lblUser.TabIndex = 2;
            lblUser.Text = "signed in as: Librarian";
            // 
            // lblDashboard
            // 
            lblDashboard.AutoSize = true;
            lblDashboard.BackColor = Color.Transparent;
            lblDashboard.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDashboard.ForeColor = Color.FromArgb(191, 219, 254);
            lblDashboard.Location = new Point(325, 30);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(93, 23);
            lblDashboard.TabIndex = 1;
            lblDashboard.Text = "Dashboard";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(288, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Library Book Tracker";
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(226, 232, 240);
            panelFooter.Controls.Add(lblFooterVersion);
            panelFooter.Controls.Add(lblFooterStatus);
            panelFooter.Controls.Add(lblFooterApp);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 667);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1182, 36);
            panelFooter.TabIndex = 1;
            // 
            // lblFooterVersion
            // 
            lblFooterVersion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFooterVersion.AutoSize = true;
            lblFooterVersion.BackColor = Color.Transparent;
            lblFooterVersion.ForeColor = Color.FromArgb(71, 85, 105);
            lblFooterVersion.Location = new Point(1090, 10);
            lblFooterVersion.Name = "lblFooterVersion";
            lblFooterVersion.Size = new Size(80, 20);
            lblFooterVersion.TabIndex = 2;
            lblFooterVersion.Text = "Version 1.0";
            // 
            // lblFooterStatus
            // 
            lblFooterStatus.AutoSize = true;
            lblFooterStatus.BackColor = Color.Transparent;
            lblFooterStatus.ForeColor = Color.FromArgb(4, 120, 87);
            lblFooterStatus.Location = new Point(430, 10);
            lblFooterStatus.Name = "lblFooterStatus";
            lblFooterStatus.Size = new Size(157, 20);
            lblFooterStatus.TabIndex = 1;
            lblFooterStatus.Text = "● Connected to library";
            // 
            // lblFooterApp
            // 
            lblFooterApp.AutoSize = true;
            lblFooterApp.BackColor = Color.Transparent;
            lblFooterApp.ForeColor = Color.FromArgb(71, 85, 105);
            lblFooterApp.Location = new Point(20, 10);
            lblFooterApp.Name = "lblFooterApp";
            lblFooterApp.Size = new Size(150, 20);
            lblFooterApp.TabIndex = 0;
            lblFooterApp.Text = "Library Book Tracker. ";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(241, 245, 249);
            panelMain.Controls.Add(btnNotifications);
            panelMain.Controls.Add(btnReports);
            panelMain.Controls.Add(btnTrackOverdue);
            panelMain.Controls.Add(btnReturnBook);
            panelMain.Controls.Add(btnBorrowBook);
            panelMain.Controls.Add(btnManageBooks);
            panelMain.Controls.Add(lblModules);
            panelMain.Controls.Add(panelStatOverdue);
            panelMain.Controls.Add(panelStatBorrowed);
            panelMain.Controls.Add(panelStatAvailable);
            panelMain.Controls.Add(panelStatTotal);
            panelMain.Controls.Add(lblWelcomeSub);
            panelMain.Controls.Add(lblWelcome);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 70);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1182, 597);
            panelMain.TabIndex = 2;
            // 
            // btnNotifications
            // 
            btnNotifications.BackColor = Color.White;
            btnNotifications.Cursor = Cursors.Hand;
            btnNotifications.FlatAppearance.BorderColor = Color.FromArgb(109, 40, 217);
            btnNotifications.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 243, 255);
            btnNotifications.FlatStyle = FlatStyle.Flat;
            btnNotifications.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNotifications.ForeColor = Color.FromArgb(109, 40, 217);
            btnNotifications.Location = new Point(792, 384);
            btnNotifications.Name = "btnNotifications";
            btnNotifications.Size = new Size(368, 96);
            btnNotifications.TabIndex = 12;
            btnNotifications.Text = "Notifications";
            btnNotifications.UseVisualStyleBackColor = false;
            btnNotifications.Click += btnNotifications_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.White;
            btnReports.Cursor = Cursors.Hand;
            btnReports.FlatAppearance.BorderColor = Color.FromArgb(180, 83, 9);
            btnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 251, 235);
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReports.ForeColor = Color.FromArgb(180, 83, 9);
            btnReports.Location = new Point(408, 384);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(368, 96);
            btnReports.TabIndex = 11;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnTrackOverdue
            // 
            btnTrackOverdue.BackColor = Color.White;
            btnTrackOverdue.Cursor = Cursors.Hand;
            btnTrackOverdue.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
            btnTrackOverdue.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            btnTrackOverdue.FlatStyle = FlatStyle.Flat;
            btnTrackOverdue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTrackOverdue.ForeColor = Color.FromArgb(185, 28, 28);
            btnTrackOverdue.Location = new Point(24, 384);
            btnTrackOverdue.Name = "btnTrackOverdue";
            btnTrackOverdue.Size = new Size(368, 96);
            btnTrackOverdue.TabIndex = 10;
            btnTrackOverdue.Text = "Track Overdue";
            btnTrackOverdue.UseVisualStyleBackColor = false;
            btnTrackOverdue.Click += btnTrackOverdue_Click;
            // 
            // btnReturnBook
            // 
            btnReturnBook.BackColor = Color.White;
            btnReturnBook.Cursor = Cursors.Hand;
            btnReturnBook.FlatAppearance.BorderColor = Color.FromArgb(13, 148, 136);
            btnReturnBook.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 253, 250);
            btnReturnBook.FlatStyle = FlatStyle.Flat;
            btnReturnBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturnBook.ForeColor = Color.FromArgb(13, 148, 136);
            btnReturnBook.Location = new Point(792, 272);
            btnReturnBook.Name = "btnReturnBook";
            btnReturnBook.Size = new Size(368, 96);
            btnReturnBook.TabIndex = 9;
            btnReturnBook.Text = "Return Book";
            btnReturnBook.UseVisualStyleBackColor = false;
            btnReturnBook.Click += btnReturnBook_Click;
            // 
            // btnBorrowBook
            // 
            btnBorrowBook.BackColor = Color.White;
            btnBorrowBook.Cursor = Cursors.Hand;
            btnBorrowBook.FlatAppearance.BorderColor = Color.FromArgb(4, 120, 87);
            btnBorrowBook.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 253, 245);
            btnBorrowBook.FlatStyle = FlatStyle.Flat;
            btnBorrowBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBorrowBook.ForeColor = Color.FromArgb(4, 120, 87);
            btnBorrowBook.Location = new Point(408, 272);
            btnBorrowBook.Name = "btnBorrowBook";
            btnBorrowBook.Size = new Size(368, 96);
            btnBorrowBook.TabIndex = 8;
            btnBorrowBook.Text = "Borrow Book";
            btnBorrowBook.UseVisualStyleBackColor = false;
            btnBorrowBook.Click += btnBorrowBook_Click;
            // 
            // btnManageBooks
            // 
            btnManageBooks.BackColor = Color.White;
            btnManageBooks.Cursor = Cursors.Hand;
            btnManageBooks.FlatAppearance.BorderColor = Color.FromArgb(30, 58, 138);
            btnManageBooks.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            btnManageBooks.FlatStyle = FlatStyle.Flat;
            btnManageBooks.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnManageBooks.ForeColor = Color.FromArgb(30, 58, 138);
            btnManageBooks.Location = new Point(24, 272);
            btnManageBooks.Name = "btnManageBooks";
            btnManageBooks.Size = new Size(368, 96);
            btnManageBooks.TabIndex = 7;
            btnManageBooks.Text = "Manage Books";
            btnManageBooks.UseVisualStyleBackColor = false;
            btnManageBooks.Click += btnManageBooks_Click;
            // 
            // lblModules
            // 
            lblModules.AutoSize = true;
            lblModules.BackColor = Color.Transparent;
            lblModules.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblModules.ForeColor = Color.FromArgb(15, 23, 42);
            lblModules.Location = new Point(24, 236);
            lblModules.Name = "lblModules";
            lblModules.Size = new Size(166, 28);
            lblModules.TabIndex = 6;
            lblModules.Text = "Library Modules";
            // 
            // panelStatOverdue
            // 
            panelStatOverdue.BackColor = Color.FromArgb(254, 242, 242);
            panelStatOverdue.Controls.Add(lblOverdueNote);
            panelStatOverdue.Controls.Add(lblOverdueValue);
            panelStatOverdue.Controls.Add(lblOverdueCaption);
            panelStatOverdue.Location = new Point(888, 104);
            panelStatOverdue.Name = "panelStatOverdue";
            panelStatOverdue.Size = new Size(272, 110);
            panelStatOverdue.TabIndex = 5;
            // 
            // lblOverdueNote
            // 
            lblOverdueNote.AutoSize = true;
            lblOverdueNote.BackColor = Color.Transparent;
            lblOverdueNote.Font = new Font("Segoe UI", 8.25F);
            lblOverdueNote.ForeColor = Color.FromArgb(100, 116, 139);
            lblOverdueNote.Location = new Point(18, 84);
            lblOverdueNote.Name = "lblOverdueNote";
            lblOverdueNote.Size = new Size(93, 19);
            lblOverdueNote.TabIndex = 2;
            lblOverdueNote.Text = "past due date";
            // 
            // lblOverdueValue
            // 
            lblOverdueValue.AutoSize = true;
            lblOverdueValue.BackColor = Color.Transparent;
            lblOverdueValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverdueValue.ForeColor = Color.FromArgb(185, 28, 28);
            lblOverdueValue.Location = new Point(14, 34);
            lblOverdueValue.Name = "lblOverdueValue";
            lblOverdueValue.Size = new Size(69, 54);
            lblOverdueValue.TabIndex = 1;
            lblOverdueValue.Text = "27";
            // 
            // lblOverdueCaption
            // 
            lblOverdueCaption.AutoSize = true;
            lblOverdueCaption.BackColor = Color.Transparent;
            lblOverdueCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverdueCaption.ForeColor = Color.FromArgb(71, 85, 105);
            lblOverdueCaption.Location = new Point(18, 14);
            lblOverdueCaption.Name = "lblOverdueCaption";
            lblOverdueCaption.Size = new Size(78, 20);
            lblOverdueCaption.TabIndex = 0;
            lblOverdueCaption.Text = "OVERDUE";
            // 
            // panelStatBorrowed
            // 
            panelStatBorrowed.BackColor = Color.FromArgb(255, 251, 235);
            panelStatBorrowed.Controls.Add(lblBorrowedNote);
            panelStatBorrowed.Controls.Add(lblBorrowedValue);
            panelStatBorrowed.Controls.Add(lblBorrowedCaption);
            panelStatBorrowed.Location = new Point(600, 104);
            panelStatBorrowed.Name = "panelStatBorrowed";
            panelStatBorrowed.Size = new Size(272, 110);
            panelStatBorrowed.TabIndex = 4;
            // 
            // lblBorrowedNote
            // 
            lblBorrowedNote.AutoSize = true;
            lblBorrowedNote.BackColor = Color.Transparent;
            lblBorrowedNote.Font = new Font("Segoe UI", 8.25F);
            lblBorrowedNote.ForeColor = Color.FromArgb(100, 116, 139);
            lblBorrowedNote.Location = new Point(18, 84);
            lblBorrowedNote.Name = "lblBorrowedNote";
            lblBorrowedNote.Size = new Size(80, 19);
            lblBorrowedNote.TabIndex = 2;
            lblBorrowedNote.Text = "out on loan";
            // 
            // lblBorrowedValue
            // 
            lblBorrowedValue.AutoSize = true;
            lblBorrowedValue.BackColor = Color.Transparent;
            lblBorrowedValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBorrowedValue.ForeColor = Color.FromArgb(180, 83, 9);
            lblBorrowedValue.Location = new Point(14, 34);
            lblBorrowedValue.Name = "lblBorrowedValue";
            lblBorrowedValue.Size = new Size(92, 54);
            lblBorrowedValue.TabIndex = 1;
            lblBorrowedValue.Text = "314";
            // 
            // lblBorrowedCaption
            // 
            lblBorrowedCaption.AutoSize = true;
            lblBorrowedCaption.BackColor = Color.Transparent;
            lblBorrowedCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBorrowedCaption.ForeColor = Color.FromArgb(71, 85, 105);
            lblBorrowedCaption.Location = new Point(18, 14);
            lblBorrowedCaption.Name = "lblBorrowedCaption";
            lblBorrowedCaption.Size = new Size(95, 20);
            lblBorrowedCaption.TabIndex = 0;
            lblBorrowedCaption.Text = "BORROWED";
            // 
            // panelStatAvailable
            // 
            panelStatAvailable.BackColor = Color.FromArgb(236, 253, 245);
            panelStatAvailable.Controls.Add(lblAvailableNote);
            panelStatAvailable.Controls.Add(lblAAvailableValue);
            panelStatAvailable.Controls.Add(lblAvailableCaption);
            panelStatAvailable.Location = new Point(312, 104);
            panelStatAvailable.Name = "panelStatAvailable";
            panelStatAvailable.Size = new Size(272, 110);
            panelStatAvailable.TabIndex = 3;
            // 
            // lblAvailableNote
            // 
            lblAvailableNote.AutoSize = true;
            lblAvailableNote.BackColor = Color.Transparent;
            lblAvailableNote.Font = new Font("Segoe UI", 8.25F);
            lblAvailableNote.ForeColor = Color.FromArgb(100, 116, 139);
            lblAvailableNote.Location = new Point(18, 84);
            lblAvailableNote.Name = "lblAvailableNote";
            lblAvailableNote.Size = new Size(115, 19);
            lblAvailableNote.TabIndex = 2;
            lblAvailableNote.Text = "on the shelf now ";
            // 
            // lblAAvailableValue
            // 
            lblAAvailableValue.AutoSize = true;
            lblAAvailableValue.BackColor = Color.Transparent;
            lblAAvailableValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAAvailableValue.ForeColor = Color.FromArgb(4, 120, 87);
            lblAAvailableValue.Location = new Point(14, 34);
            lblAAvailableValue.Name = "lblAAvailableValue";
            lblAAvailableValue.Size = new Size(92, 54);
            lblAAvailableValue.TabIndex = 1;
            lblAAvailableValue.Text = "934";
            // 
            // lblAvailableCaption
            // 
            lblAvailableCaption.AutoSize = true;
            lblAvailableCaption.BackColor = Color.Transparent;
            lblAvailableCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailableCaption.ForeColor = Color.FromArgb(71, 85, 105);
            lblAvailableCaption.Location = new Point(18, 14);
            lblAvailableCaption.Name = "lblAvailableCaption";
            lblAvailableCaption.Size = new Size(89, 20);
            lblAvailableCaption.TabIndex = 0;
            lblAvailableCaption.Text = "AVAILABLE";
            // 
            // panelStatTotal
            // 
            panelStatTotal.BackColor = Color.FromArgb(239, 246, 255);
            panelStatTotal.Controls.Add(lblTotalNote);
            panelStatTotal.Controls.Add(lblTotalValue);
            panelStatTotal.Controls.Add(lblTotalCaption);
            panelStatTotal.Location = new Point(24, 104);
            panelStatTotal.Name = "panelStatTotal";
            panelStatTotal.Size = new Size(272, 110);
            panelStatTotal.TabIndex = 2;
            // 
            // lblTotalNote
            // 
            lblTotalNote.AutoSize = true;
            lblTotalNote.BackColor = Color.Transparent;
            lblTotalNote.Font = new Font("Segoe UI", 8.25F);
            lblTotalNote.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalNote.Location = new Point(18, 84);
            lblTotalNote.Name = "lblTotalNote";
            lblTotalNote.Size = new Size(101, 19);
            lblTotalNote.TabIndex = 2;
            lblTotalNote.Text = "titles in catalog";
            // 
            // lblTotalValue
            // 
            lblTotalValue.AutoSize = true;
            lblTotalValue.BackColor = Color.Transparent;
            lblTotalValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalValue.ForeColor = Color.FromArgb(30, 58, 138);
            lblTotalValue.Location = new Point(14, 34);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(126, 54);
            lblTotalValue.TabIndex = 1;
            lblTotalValue.Text = "1,248";
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.BackColor = Color.Transparent;
            lblTotalCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCaption.ForeColor = Color.FromArgb(71, 85, 105);
            lblTotalCaption.Location = new Point(18, 14);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(108, 20);
            lblTotalCaption.TabIndex = 0;
            lblTotalCaption.Text = "TOTAL BOOKS";
            // 
            // lblWelcomeSub
            // 
            lblWelcomeSub.AutoSize = true;
            lblWelcomeSub.BackColor = Color.Transparent;
            lblWelcomeSub.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcomeSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblWelcomeSub.Location = new Point(26, 64);
            lblWelcomeSub.Name = "lblWelcomeSub";
            lblWelcomeSub.Size = new Size(652, 23);
            lblWelcomeSub.TabIndex = 1;
            lblWelcomeSub.Text = "Replace the paper register: Books, loans, returns and overdue follow-up in one place";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(15, 23, 42);
            lblWelcome.Location = new Point(24, 24);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(454, 41);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to Library Dashboard";
            // 
            // FormDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(panelMain);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            Name = "FormDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Book Tracker";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelStatOverdue.ResumeLayout(false);
            panelStatOverdue.PerformLayout();
            panelStatBorrowed.ResumeLayout(false);
            panelStatBorrowed.PerformLayout();
            panelStatAvailable.ResumeLayout(false);
            panelStatAvailable.PerformLayout();
            panelStatTotal.ResumeLayout(false);
            panelStatTotal.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblUser;
        private Label lblDashboard;
        private Button btnLogout;
        private Label lblTitle;
        private Panel panelFooter;
        private Label lblFooterApp;
        private Label lblFooterVersion;
        private Label lblFooterStatus;
        private Panel panelMain;
        private Label lblWelcome;
        private Panel panelStatTotal;
        private Label lblWelcomeSub;
        private Label lblTotalValue;
        private Label lblTotalCaption;
        private Label lblTotalNote;
        private Panel panelStatAvailable;
        private Label lblAAvailableValue;
        private Label lblAvailableCaption;
        private Label lblAvailableNote;
        private Panel panelStatBorrowed;
        private Label lblBorrowedNote;
        private Label lblBorrowedValue;
        private Label lblBorrowedCaption;
        private Panel panelStatOverdue;
        private Label lblOverdueNote;
        private Label lblOverdueValue;
        private Label lblOverdueCaption;
        private Label lblModules;
        private Button btnManageBooks;
        private Button btnBorrowBook;
        private Button btnReturnBook;
        private Button btnTrackOverdue;
        private Button btnReports;
        private Button btnNotifications;
        private Label label1;
    }
}
