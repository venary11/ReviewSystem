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
            lblTitle = new Label();
            txtGuestName = new TextBox();
            dtpVisitDate = new DateTimePicker();
            cmbCategory = new ComboBox();
            nudRating = new NumericUpDown();
            btnSubmit = new Button();
            lblGuestName = new Label();
            lblVisitDate = new Label();
            lblCategory = new Label();
            lblRating = new Label();
            lblComment = new Label();
            lblStatus = new Label();
            txtComment = new TextBox();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)nudRating).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(333, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(98, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Оставить отзыв";
            // 
            // txtGuestName
            // 
            txtGuestName.Location = new Point(243, 50);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(100, 23);
            txtGuestName.TabIndex = 1;
            // 
            // dtpVisitDate
            // 
            dtpVisitDate.Location = new Point(243, 103);
            dtpVisitDate.Name = "dtpVisitDate";
            dtpVisitDate.Size = new Size(200, 23);
            dtpVisitDate.TabIndex = 2;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(591, 42);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(121, 23);
            cmbCategory.TabIndex = 3;
            // 
            // nudRating
            // 
            nudRating.Location = new Point(243, 161);
            nudRating.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            nudRating.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRating.Name = "nudRating";
            nudRating.Size = new Size(120, 23);
            nudRating.TabIndex = 4;
            nudRating.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(144, 297);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(199, 45);
            btnSubmit.TabIndex = 5;
            btnSubmit.Text = "Отправить отзыв";
            btnSubmit.UseVisualStyleBackColor = true;
            // 
            // lblGuestName
            // 
            lblGuestName.AutoSize = true;
            lblGuestName.Location = new Point(55, 50);
            lblGuestName.Name = "lblGuestName";
            lblGuestName.Size = new Size(147, 15);
            lblGuestName.TabIndex = 6;
            lblGuestName.Text = "Ваше имя или никнейм";
            // 
            // lblVisitDate
            // 
            lblVisitDate.AutoSize = true;
            lblVisitDate.Location = new Point(55, 103);
            lblVisitDate.Name = "lblVisitDate";
            lblVisitDate.Size = new Size(103, 15);
            lblVisitDate.TabIndex = 7;
            lblVisitDate.Text = "Дата посещения";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(55, 163);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(114, 15);
            lblCategory.TabIndex = 8;
            lblCategory.Text = "Категория оценки";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Location = new Point(243, 143);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(113, 15);
            lblRating.TabIndex = 9;
            lblRating.Text = "Ваша оценка (1–5)";
            // 
            // lblComment
            // 
            lblComment.AutoSize = true;
            lblComment.Location = new Point(55, 217);
            lblComment.Name = "lblComment";
            lblComment.Size = new Size(82, 15);
            lblComment.TabIndex = 10;
            lblComment.Text = "Текст отзыва";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(55, 379);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(14, 15);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "1";
            // 
            // txtComment
            // 
            txtComment.Location = new Point(243, 209);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.ScrollBars = ScrollBars.Vertical;
            txtComment.Size = new Size(488, 49);
            txtComment.TabIndex = 12;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(464, 297);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(199, 45);
            btnBack.TabIndex = 13;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // ReviewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(txtComment);
            Controls.Add(lblStatus);
            Controls.Add(lblComment);
            Controls.Add(lblRating);
            Controls.Add(lblCategory);
            Controls.Add(lblVisitDate);
            Controls.Add(lblGuestName);
            Controls.Add(btnSubmit);
            Controls.Add(nudRating);
            Controls.Add(cmbCategory);
            Controls.Add(dtpVisitDate);
            Controls.Add(txtGuestName);
            Controls.Add(lblTitle);
            Name = "ReviewForm";
            Text = "ReviewForm";
            ((System.ComponentModel.ISupportInitialize)nudRating).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtGuestName;
        private DateTimePicker dtpVisitDate;
        private ComboBox cmbCategory;
        private NumericUpDown nudRating;
        private Button btnSubmit;
        private Label lblGuestName;
        private Label lblVisitDate;
        private Label lblCategory;
        private Label lblRating;
        private Label lblComment;
        private Label lblStatus;
        private TextBox txtComment;
        private Button btnBack;
    }
}