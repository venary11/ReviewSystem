
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ReviewSystem
{
    public static class ReviewStorage
    {
        private static readonly string FolderPath =
            Path.Combine(AppContext.BaseDirectory, "Data");

        private static readonly string FilePath =
            Path.Combine(FolderPath, "reviews.json");

        public static List<Review> Load()
        {
            if (!File.Exists(FilePath))
                return new List<Review>();

            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Review>();

            return JsonSerializer.Deserialize<List<Review>>(json)
                   ?? new List<Review>();
        }

        public static void Save(List<Review> reviews)
        {
            Directory.CreateDirectory(FolderPath);

            string json = JsonSerializer.Serialize(
                reviews,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(FilePath, json);
        }
    }
}
