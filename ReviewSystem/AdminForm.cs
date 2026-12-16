
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ReviewSystem
{
    public partial class AdminForm : Form
    {
        private List<Review> allReviews = new List<Review>();

        public AdminForm()
        {
            InitializeComponent();

            // Настройка таблиц
            ConfigureTables();

            // Заполнение фильтра категорий
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.Add("Все категории");
            cmbFilterCategory.Items.AddRange(ReviewService.Categories);
            cmbFilterCategory.SelectedIndex = 0;

            // Заполнение фильтра оценок
            cmbFilterRating.Items.Clear();
            cmbFilterRating.Items.Add("Все оценки");

            for (int i = 1; i <= 5; i++)
            {
                cmbFilterRating.Items.Add(i.ToString());
            }

            cmbFilterRating.SelectedIndex = 0;

            // Подключение событий
            btnRefresh.Click += btnRefresh_Click;
            btnBack.Click += btnBack_Click;
            btnResetFilters.Click += btnResetFilters_Click;

            cmbFilterCategory.SelectedIndexChanged +=
                cmbFilterCategory_SelectedIndexChanged;

            cmbFilterRating.SelectedIndexChanged +=
                cmbFilterRating_SelectedIndexChanged;

            // Загрузка отзывов
            LoadReviews();
        }

        private void ConfigureTables()
        {
            dgvReviews.ReadOnly = true;
            dgvReviews.AllowUserToAddRows = false;
            dgvReviews.AllowUserToDeleteRows = false;
            dgvReviews.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvReviews.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCategoryStats.ReadOnly = true;
            dgvCategoryStats.AllowUserToAddRows = false;
            dgvCategoryStats.AllowUserToDeleteRows = false;
            dgvCategoryStats.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCriticalReviews.ReadOnly = true;
            dgvCriticalReviews.AllowUserToAddRows = false;
            dgvCriticalReviews.AllowUserToDeleteRows = false;
            dgvCriticalReviews.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadReviews()
        {
            try
            {
                allReviews = ReviewStorage.Load();

                DisplayReviews(allReviews);
                DisplayStatistics();
                DisplayCriticalReviews();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки отзывов:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Отображение всех отзывов
        private void DisplayReviews(List<Review> reviews)
        {
            dgvReviews.DataSource = null;

            dgvReviews.DataSource = reviews.Select(r => new
            {
                Имя = r.GuestName,
                ДатаПосещения = r.VisitDate.ToShortDateString(),
                Категория = r.Category,
                Оценка = r.Rating,
                Отзыв = r.Comment,
                ДатаСоздания = r.CreatedAt.ToString("g")
            }).ToList();
        }

        // Общая и категорийная статистика
        private void DisplayStatistics()
        {
            lblTotalReviews.Text =
                "Всего отзывов: " + allReviews.Count;

            double? average =
                ReviewService.CalculateAverage(allReviews);

            lblAverageRating.Text = average.HasValue
                ? "Средняя оценка: " + average.Value.ToString("F2")
                : "Средняя оценка: нет данных";

            dgvCategoryStats.DataSource = null;

            var statistics = ReviewService.Categories.Select(category =>
            {
                var categoryReviews = allReviews
                    .Where(r => r.Category == category)
                    .ToList();

                double? categoryAverage =
                    ReviewService.CalculateAverage(categoryReviews);

                return new
                {
                    Категория = category,
                    Количество = categoryReviews.Count,
                    СредняяОценка = categoryAverage.HasValue
                        ? categoryAverage.Value.ToString("F2")
                        : "Нет данных"
                };
            }).ToList();

            dgvCategoryStats.DataSource = statistics;
        }

        // Отображение критических отзывов с оценками 1–2
        private void DisplayCriticalReviews()
        {
            var criticalReviews =
                ReviewService.GetCriticalReviews(allReviews);

            dgvCriticalReviews.DataSource = null;

            dgvCriticalReviews.DataSource = criticalReviews.Select(r => new
            {
                Имя = r.GuestName,
                Категория = r.Category,
                Оценка = r.Rating,
                Отзыв = r.Comment,
                ДатаПосещения = r.VisitDate.ToShortDateString()
            }).ToList();
        }

        // Фильтрация отзывов
        private void ApplyFilters()
        {
            string category =
                cmbFilterCategory.SelectedIndex <= 0
                ? ""
                : cmbFilterCategory.Text;

            int? rating = null;

            if (cmbFilterRating.SelectedIndex > 0 &&
                int.TryParse(cmbFilterRating.Text, out int selectedRating))
            {
                rating = selectedRating;
            }

            var filteredReviews = ReviewService.FilterReviews(
                allReviews,
                category,
                rating);

            DisplayReviews(filteredReviews);
        }

        // Обновление
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReviews();
            ApplyFilters();
        }

        // Сброс фильтров
        private void btnResetFilters_Click(object sender, EventArgs e)
        {
            cmbFilterCategory.SelectedIndex = 0;
            cmbFilterRating.SelectedIndex = 0;

            DisplayReviews(allReviews);
        }

        // Изменение категории
        private void cmbFilterCategory_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // Изменение оценки
        private void cmbFilterRating_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // Выход из панели администратора
        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void lblTotalReviews_Click(object sender, EventArgs e)
        {
            LoadReviews();
        }


        private void btnOpenJson_Click(object sender, EventArgs e)
        {
            try
            {
                string file = System.IO.Path.Combine(
                    AppContext.BaseDirectory,
                    "Data",
                    "reviews.json"
                );

                if (!System.IO.File.Exists(file))
                {
                    MessageBox.Show(
                        "Файл отзывов пока не создан. Сначала отправьте отзыв.",
                        "Информация"
                    );
                    return;
                }

                System.Diagnostics.Process.Start(
                    "notepad.exe",
                    "\"" + file + "\""
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось открыть JSON:\n" + ex.Message,
                    "Ошибка"
                );
            }
        }

    }
}

