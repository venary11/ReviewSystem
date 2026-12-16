
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ReviewSystem.Models;

namespace ReviewSystem.Services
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
            string guestName,
            DateTime visitDate,
            string category,
            string comment,
            int rating)
        {
            if (string.IsNullOrWhiteSpace(guestName))
                return "Введите имя или никнейм.";

            if (visitDate == default)
                return "Укажите дату посещения.";

            if (visitDate.Date > DateTime.Today)
                return "Дата посещения не может быть в будущем.";

            if (!Categories.Contains(category))
                return "Выберите категорию.";

            if (string.IsNullOrWhiteSpace(comment))
                return "Напишите текст отзыва.";

            if (rating < 1 || rating > 5)
                return "Оценка должна быть от 1 до 5.";

            return "";
        }

        public static bool TryParseVisitDate(
            string value,
            out DateTime date)
        {
            return DateTime.TryParseExact(
                value,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date);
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
                .Where(r => r.Rating == 1 || r.Rating == 2)
                .ToList();
        }
    }
}
