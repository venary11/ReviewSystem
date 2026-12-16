
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ReviewSystem
{
    public partial class ReviewForm : Form
    {
        public ReviewForm()
        {
            InitializeComponent();

            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(ReviewService.Categories);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            nudRating.Minimum = 1;
            nudRating.Maximum = 5;
            nudRating.Value = 5;

            dtpVisitDate.MaxDate = DateTime.Today;
            dtpVisitDate.Value = DateTime.Today;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string name = txtGuestName.Text.Trim();
            string category = cmbCategory.Text;
            string comment = txtComment.Text.Trim();
            DateTime visitDate = dtpVisitDate.Value.Date;
            int rating = (int)nudRating.Value;

            string error = ReviewService.Validate(
                name,
                visitDate,
                category,
                comment,
                rating);

            if (!string.IsNullOrEmpty(error))
            {
                MessageBox.Show(
                    error,
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                List<Review> reviews = ReviewStorage.Load();

                Review review = new Review
                {
                    GuestName = name,
                    VisitDate = visitDate,
                    Category = category,
                    Rating = rating,
                    Comment = comment,
                    CreatedAt = DateTime.Now
                };

                reviews.Add(review);
                ReviewStorage.Save(reviews);

                MessageBox.Show(
                    "Ваш отзыв успешно сохранён!",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtGuestName.Clear();
                txtComment.Clear();
                cmbCategory.SelectedIndex = -1;
                nudRating.Value = 5;
                dtpVisitDate.Value = DateTime.Today;

                lblStatus.Text = "Отзыв отправлен.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить отзыв.\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}
