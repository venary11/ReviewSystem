using System;

namespace ReviewSystem.Models
{
    public class Review
    {
        // Имя гостя или никнейм
        public string GuestName { get; set; } = "";

        // Дата посещения отеля
        public DateTime VisitDate { get; set; }

        // Категория оценки
        public string Category { get; set; } = "";

        // Оценка от 1 до 5
        public int Rating { get; set; }

        // Текст отзыва
        public string Comment { get; set; } = "";

        // Дата создания отзыва
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
