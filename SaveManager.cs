using System;
using System.IO;
using System.Text.Json;

namespace FlappyBird
{
    // Saves and loads the best score with a JSON file
    public class SaveManager
    {
        private string filePath = Path.Combine(AppContext.BaseDirectory, "save.json");

        public void Save(int bestScore)
        {
            SaveData data = new SaveData();
            data.BestScore = bestScore;

            // Turn the object into JSON text and write it to the file
            string json = JsonSerializer.Serialize(data);
            File.WriteAllText(filePath, json);
        }

        public int Load()
        {
            if (!File.Exists(filePath))
            {
                // No save file yet
                return 0;
            }

            try
            {
                // Read the JSON text and turn it back into an object
                string json = File.ReadAllText(filePath);
                SaveData data = JsonSerializer.Deserialize<SaveData>(json);
                return data.BestScore;
            }
            // If the file is damaged, start from 0
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
