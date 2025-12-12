using System;
using System.IO;

namespace FileExercises
{
    public class Exercise4_TextReadWrite
    {
        public static void Run()
        {
            Console.WriteLine("===== Exercise 4: Text File Write/Read =====\n");

            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "diary.txt");

            Console.WriteLine("[ Write a Diary Entry ]");
            Console.WriteLine("Please write today's diary entry (Press Enter on an empty line when done):");

            string diaryContent = "";
            string? line;
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                diaryContent += line + "\n";
            }

            if (string.IsNullOrWhiteSpace(diaryContent))
            {
                diaryContent = "Today I learned C# file I/O. Using StreamWriter and StreamReader was interesting!";
                Console.WriteLine($"(Replaced with default content: {diaryContent})");
            }

            Console.WriteLine("\n[ Saving Diary to Text File ]");

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("=== My Diary ===");
                writer.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                writer.WriteLine("---");
                writer.WriteLine(diaryContent);
            }

            Console.WriteLine($"Diary saved: {filePath}");

            Console.WriteLine("\n[ Reading Saved Diary ]");

            using (StreamReader reader = new StreamReader(filePath))
            {
                string content = reader.ReadToEnd();
                Console.WriteLine(content);
            }

            Console.WriteLine("\n[ Appending Content to Diary (Append Mode) ]");

            string additionalContent = "\n\nP.S.: I should study harder tomorrow!";
            Console.WriteLine($"Content to append: {additionalContent}");

            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine(additionalContent);
            }

            Console.WriteLine("\n[ Verify Appended Content ]");

            using (StreamReader reader = new StreamReader(filePath))
            {
                string content = reader.ReadToEnd();
                Console.WriteLine(content);
            }

            Console.WriteLine("\n[ Additional Practice: Display Each Line with Line Numbers ]");

            using (StreamReader reader = new StreamReader(filePath))
            {
                int lineNumber = 1;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine($"{lineNumber}: {line}");
                    lineNumber++;
                }
            }

            Console.WriteLine("\n[ Cleanup ]");
            Console.Write("Do you want to delete the created diary file? (y/n): ");
            string? deleteInput = Console.ReadLine();

            if (deleteInput?.ToLower() == "y")
            {
                if (File.Exists(filePath)) File.Delete(filePath);
                Console.WriteLine("File deleted.");
            }
            else
            {
                Console.WriteLine($"File preserved: {filePath}");
            }

            Console.WriteLine("\nExercise 4 Complete!");
        }
    }
}
