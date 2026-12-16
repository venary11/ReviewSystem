
using System;
using System.Collections.Generic;
using System.Linq;

namespace ReviewSystem
{
    public static class ReviewService
    {
        public static readonly string[] Categories =
        {
            "Обслуживание",
            "Качество номера",
            "Скорость обслуживания",
            "ИТ-поддержка"
        };

        public static string Validate(
            string name,
            DateTime date,
            string category,
            string comment,
            int rating)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Введите имя.";

            if (date == default || date.Date > DateTime.Today)
                return "Укажите правильную дату посещения.";

            if (!Categories.Contains(category))
                return "Выберите категорию.";

            if (string.IsNullOrWhiteSpace(comment))
                return "Введите отзыв.";

            if (rating < 1 || rating > 5)
                return "Оценка должна быть от 1 до 5.";

            return "";
        }

        public static double? CalculateAverage(
            IEnumerable<Review> reviews,
            string category = "")
        {
            var selected = string.IsNullOrWhiteSpace(category)
                ? reviews.ToList()
                : reviews.Where(r => r.Category == category).ToList();

            if (selected.Count == 0)
                return null;

            return selected.Average(r => r.Rating);
        }

        public static List<Review> FilterReviews(
            IEnumerable<Review> reviews,
            string category,
            int? rating)
        {
            return reviews.Where(r =>
                (string.IsNullOrWhiteSpace(category) ||
                 r.Category == category) &&
                (!rating.HasValue || r.Rating == rating.Value)
            ).ToList();
        }

        public static List<Review> GetCriticalReviews(
            IEnumerable<Review> reviews)
        {
            return reviews
                .Where(r => r.Rating <= 2)
                .ToList();
        }
    }
}
