using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ReviewSystem.Models;

namespace ReviewSystem.Services
{
    public static class ReviewStorage
    {
        // Путь к папке с отзывами
        private static readonly string FolderPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        // Путь к файлу
        public static string FilePath =>
            Path.Combine(FolderPath, "reviews.json");

        // Настройки сохранения JSON
        private static readonly JsonSerializerOptions Options =
            new JsonSerializerOptions
            {
                WriteIndented = true
            };

        // Загрузка отзывов
        public static List<Review> Load()
        {
            if (!File.Exists(FilePath))
                return new List<Review>();

            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Review>();

            List<Review> reviews =
                JsonSerializer.Deserialize<List<Review>>(json, Options);

            return reviews ?? new List<Review>();
        }

        // Сохранение отзывов
        public static void Save(List<Review> reviews)
        {
            Directory.CreateDirectory(FolderPath);

            string json =
                JsonSerializer.Serialize(reviews, Options);

            File.WriteAllText(FilePath, json);
        }
    }
}
