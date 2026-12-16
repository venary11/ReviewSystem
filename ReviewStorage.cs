
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ReviewSystem.Models;

namespace ReviewSystem.Services
{
    public static class ReviewStorage
    {
        private static readonly string FolderPath =
            Path.Combine(AppContext.BaseDirectory, "Data");

        public static string FilePath =>
            Path.Combine(FolderPath, "reviews.json");

        private static readonly JsonSerializerOptions Options =
            new JsonSerializerOptions
            {
                WriteIndented = true
            };

        public static List<Review> Load()
        {
            if (!File.Exists(FilePath))
                return new List<Review>();

            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Review>();

            try
            {
                return JsonSerializer.Deserialize<List<Review>>(
                    json, Options
                ) ?? new List<Review>();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(
                    "Файл отзывов повреждён.", ex);
            }
        }

        public static void Save(List<Review> reviews)
        {
            Directory.CreateDirectory(FolderPath);

            string json =
                JsonSerializer.Serialize(reviews, Options);

            string tempPath = FilePath + ".tmp";

            File.WriteAllText(tempPath, json);

            File.Move(tempPath, FilePath, true);
        }
    }
}
