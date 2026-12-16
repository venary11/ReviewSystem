namespace ReviewSystem
{
    partial class AdminForm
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
            lblTotalReviews = new Label();
            lblAverageRating = new Label();
            lblFilterCategory = new Label();
            lblFilterRating = new Label();
            btnRefresh = new Button();
            btnBack = new Button();
            btnResetFilters = new Button();
            cmbFilterCategory = new ComboBox();
            cmbFilterRating = new ComboBox();
            dgvReviews = new DataGridView();
            lblStatsHeader = new Label();
            dgvCategoryStats = new DataGridView();
            lblCriticalHeader = new Label();
            dgvCriticalReviews = new DataGridView();
            btnOpenJson = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReviews).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategoryStats).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCriticalReviews).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(692, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(147, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Панель администратора";
            // 
            // lblTotalReviews
            // 
            lblTotalReviews.AutoSize = true;
            lblTotalReviews.Location = new Point(701, 36);
            lblTotalReviews.Name = "lblTotalReviews";
            lblTotalReviews.Size = new Size(105, 15);
            lblTotalReviews.TabIndex = 1;
            lblTotalReviews.Text = "Всего отзывов: 0";
            lblTotalReviews.Click += lblTotalReviews_Click;
            // 
            // lblAverageRating
            // 
            lblAverageRating.AutoSize = true;
            lblAverageRating.Location = new Point(830, 36);
            lblAverageRating.Name = "lblAverageRating";
            lblAverageRating.Size = new Size(114, 15);
            lblAverageRating.TabIndex = 2;
            lblAverageRating.Text = "Средняя оценка: 0";
            // 
            // lblFilterCategory
            // 
            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Location = new Point(1206, 492);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new Size(67, 15);
            lblFilterCategory.TabIndex = 3;
            lblFilterCategory.Text = "Категория";
            // 
            // lblFilterRating
            // 
            lblFilterRating.AutoSize = true;
            lblFilterRating.Location = new Point(1206, 549);
            lblFilterRating.Name = "lblFilterRating";
            lblFilterRating.Size = new Size(51, 15);
            lblFilterRating.TabIndex = 4;
            lblFilterRating.Text = "Оценка";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(12, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(1367, 8);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 6;
            btnBack.Text = "Выйти";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // btnResetFilters
            // 
            btnResetFilters.Location = new Point(1286, 596);
            btnResetFilters.Name = "btnResetFilters";
            btnResetFilters.Size = new Size(147, 30);
            btnResetFilters.TabIndex = 7;
            btnResetFilters.Text = "Сбросить фильтры";
            btnResetFilters.UseVisualStyleBackColor = true;
            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.FormattingEnabled = true;
            cmbFilterCategory.Location = new Point(1333, 489);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.Size = new Size(121, 23);
            cmbFilterCategory.TabIndex = 8;
            // 
            // cmbFilterRating
            // 
            cmbFilterRating.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterRating.FormattingEnabled = true;
            cmbFilterRating.Location = new Point(1333, 549);
            cmbFilterRating.Name = "cmbFilterRating";
            cmbFilterRating.Size = new Size(121, 23);
            cmbFilterRating.TabIndex = 9;
            // 
            // dgvReviews
            // 
            dgvReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReviews.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReviews.Location = new Point(12, 54);
            dgvReviews.Name = "dgvReviews";
            dgvReviews.ReadOnly = true;
            dgvReviews.Size = new Size(992, 150);
            dgvReviews.TabIndex = 10;
            // 
            // lblStatsHeader
            // 
            lblStatsHeader.AutoSize = true;
            lblStatsHeader.Location = new Point(12, 238);
            lblStatsHeader.Name = "lblStatsHeader";
            lblStatsHeader.Size = new Size(158, 15);
            lblStatsHeader.TabIndex = 11;
            lblStatsHeader.Text = "Статистика по категориям";
            // 
            // dgvCategoryStats
            // 
            dgvCategoryStats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategoryStats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategoryStats.Location = new Point(12, 256);
            dgvCategoryStats.Name = "dgvCategoryStats";
            dgvCategoryStats.ReadOnly = true;
            dgvCategoryStats.Size = new Size(992, 150);
            dgvCategoryStats.TabIndex = 12;
            // 
            // lblCriticalHeader
            // 
            lblCriticalHeader.AutoSize = true;
            lblCriticalHeader.Location = new Point(21, 444);
            lblCriticalHeader.Name = "lblCriticalHeader";
            lblCriticalHeader.Size = new Size(214, 15);
            lblCriticalHeader.TabIndex = 13;
            lblCriticalHeader.Text = "Критические отзывы (оценки 1–2).";
            // 
            // dgvCriticalReviews
            // 
            dgvCriticalReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCriticalReviews.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCriticalReviews.Location = new Point(12, 467);
            dgvCriticalReviews.Name = "dgvCriticalReviews";
            dgvCriticalReviews.ReadOnly = true;
            dgvCriticalReviews.Size = new Size(992, 150);
            dgvCriticalReviews.TabIndex = 14;
            // 
            // btnOpenJson
            // 
            btnOpenJson.Location = new Point(114, 12);
            btnOpenJson.Name = "btnOpenJson";
            btnOpenJson.Size = new Size(121, 23);
            btnOpenJson.TabIndex = 15;
            btnOpenJson.Text = "Открыть JSON";
            btnOpenJson.UseVisualStyleBackColor = true;
            btnOpenJson.Click += btnOpenJson_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1466, 654);
            Controls.Add(btnOpenJson);
            Controls.Add(dgvCriticalReviews);
            Controls.Add(lblCriticalHeader);
            Controls.Add(dgvCategoryStats);
            Controls.Add(lblStatsHeader);
            Controls.Add(dgvReviews);
            Controls.Add(cmbFilterRating);
            Controls.Add(cmbFilterCategory);
            Controls.Add(btnResetFilters);
            Controls.Add(btnBack);
            Controls.Add(btnRefresh);
            Controls.Add(lblFilterRating);
            Controls.Add(lblFilterCategory);
            Controls.Add(lblAverageRating);
            Controls.Add(lblTotalReviews);
            Controls.Add(lblTitle);
            Name = "AdminForm";
            Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)dgvReviews).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategoryStats).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCriticalReviews).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblTotalReviews;
        private Label lblAverageRating;
        private Label lblFilterCategory;
        private Label lblFilterRating;
        private Button btnRefresh;
        private Button btnBack;
        private Button btnResetFilters;
        private ComboBox cmbFilterCategory;
        private ComboBox cmbFilterRating;
        private DataGridView dgvReviews;
        private Label lblStatsHeader;
        private DataGridView dgvCategoryStats;
        private Label lblCriticalHeader;
        private DataGridView dgvCriticalReviews;
        private Button btnOpenJson;
    }
}