
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using CampusGrade.Models;

namespace CampusGrade.Services
{
    public class StorageService
    {
        private readonly string folderPath;
        private readonly string filePath;

        public StorageService()
        {
            folderPath = Path.Combine(
                System.Environment.GetFolderPath(
                    System.Environment.SpecialFolder.LocalApplicationData),
                "CampusGrade");

            filePath = Path.Combine(folderPath, "subjects.json");
        }

        public void SaveSubjects(List<Subject> subjects)
        {
            Directory.CreateDirectory(folderPath);

            string json = JsonSerializer.Serialize(
                subjects,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(filePath, json);
        }

        public List<Subject> LoadSubjects()
        {
            if (!File.Exists(filePath))
                return new List<Subject>();

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<Subject>>(json)
                   ?? new List<Subject>();
        }
    }
}
