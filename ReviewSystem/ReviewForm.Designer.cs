namespace ReviewSystem
{
    partial class ReviewForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnBack = new Button();
            btnSubmit = new Button();
            cmbCategory = new ComboBox();
            nudRating = new NumericUpDown();
            dtpVisitDate = new DateTimePicker();
            txtComment = new TextBox();
            txtGuestName = new TextBox();
            lblStatus = new Label();
            lblComment = new Label();
            lblRating = new Label();
            lblCategory = new Label();
            lblVisitDate = new Label();
            lblGuestName = new Label();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)nudRating).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Location = new Point(425, 304);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(342, 63);
            btnBack.TabIndex = 27;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(58, 304);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(342, 63);
            btnSubmit.TabIndex = 26;
            btnSubmit.Text = "Отправить отзыв";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(194, 149);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(121, 23);
            cmbCategory.TabIndex = 25;
            // 
            // nudRating
            // 
            nudRating.Location = new Point(185, 197);
            nudRating.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            nudRating.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRating.Name = "nudRating";
            nudRating.Size = new Size(120, 23);
            nudRating.TabIndex = 24;
            nudRating.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // dtpVisitDate
            // 
            dtpVisitDate.Location = new Point(185, 109);
            dtpVisitDate.Name = "dtpVisitDate";
            dtpVisitDate.Size = new Size(200, 23);
            dtpVisitDate.TabIndex = 23;
            // 
            // txtComment
            // 
            txtComment.Location = new Point(167, 243);
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(277, 23);
            txtComment.TabIndex = 22;
            // 
            // txtGuestName
            // 
            txtGuestName.Location = new Point(225, 65);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(100, 23);
            txtGuestName.TabIndex = 21;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(58, 393);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(40, 15);
            lblStatus.TabIndex = 20;
            lblStatus.Text = "label7";
            // 
            // lblComment
            // 
            lblComment.AutoSize = true;
            lblComment.Location = new Point(46, 246);
            lblComment.Name = "lblComment";
            lblComment.Size = new Size(82, 15);
            lblComment.TabIndex = 19;
            lblComment.Text = "Текст отзыва";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Location = new Point(46, 199);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(113, 15);
            lblRating.TabIndex = 18;
            lblRating.Text = "Ваша оценка (1–5)";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(58, 152);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(114, 15);
            lblCategory.TabIndex = 17;
            lblCategory.Text = "Категория оценки";
            // 
            // lblVisitDate
            // 
            lblVisitDate.AutoSize = true;
            lblVisitDate.Location = new Point(46, 109);
            lblVisitDate.Name = "lblVisitDate";
            lblVisitDate.Size = new Size(103, 15);
            lblVisitDate.TabIndex = 16;
            lblVisitDate.Text = "Дата посещения";
            // 
            // lblGuestName
            // 
            lblGuestName.AutoSize = true;
            lblGuestName.Location = new Point(46, 65);
            lblGuestName.Name = "lblGuestName";
            lblGuestName.Size = new Size(147, 15);
            lblGuestName.TabIndex = 15;
            lblGuestName.Text = "Ваше имя или никнейм";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(346, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(98, 15);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "Оставить отзыв";
            // 
            // ReviewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnSubmit);
            Controls.Add(cmbCategory);
            Controls.Add(nudRating);
            Controls.Add(dtpVisitDate);
            Controls.Add(txtComment);
            Controls.Add(txtGuestName);
            Controls.Add(lblStatus);
            Controls.Add(lblComment);
            Controls.Add(lblRating);
            Controls.Add(lblCategory);
            Controls.Add(lblVisitDate);
            Controls.Add(lblGuestName);
            Controls.Add(lblTitle);
            Name = "ReviewForm";
            Text = "ReviewForm";
            ((System.ComponentModel.ISupportInitialize)nudRating).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Button btnSubmit;
        private ComboBox cmbCategory;
        private NumericUpDown nudRating;
        private DateTimePicker dtpVisitDate;
        private TextBox txtComment;
        private TextBox txtGuestName;
        private Label lblStatus;
        private Label lblComment;
        private Label lblRating;
        private Label lblCategory;
        private Label lblVisitDate;
        private Label lblGuestName;
        private Label lblTitle;
    }
}