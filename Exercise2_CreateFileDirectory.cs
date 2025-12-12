using System;
using System.IO;

namespace FileExercises
{
    public class Exercise2_CreateFileDirectory
    {
        public static void Run()
        {
            Console.WriteLine("===== Exercise 2: File and Directory Creation =====\n");

            string basePath = Path.Combine(Directory.GetCurrentDirectory(), "TestFolder");
            string subFolder1 = Path.Combine(basePath, "SubFolder1");
            string subFolder2 = Path.Combine(basePath, "SubFolder2");
            string testFile = Path.Combine(basePath, "test.txt");

            Console.WriteLine("[ Directory Creation ]");

            if (!Directory.Exists(basePath))
                Directory.CreateDirectory(basePath);

            Console.WriteLine($"TestFolder creation path: {basePath}");

            if (!Directory.Exists(subFolder1))
                Directory.CreateDirectory(subFolder1);

            if (!Directory.Exists(subFolder2))
                Directory.CreateDirectory(subFolder2);

            Console.WriteLine("SubFolder1, SubFolder2 creation complete");

            Console.WriteLine("\n[ File Creation ]");

            if (!File.Exists(testFile))
            {
                using (FileStream fs = File.Create(testFile)) { }
            }

            Console.WriteLine($"test.txt creation path: {testFile}");

            Console.WriteLine("\n[ Existence Verification ]");

            Console.WriteLine($"TestFolder Exists: {Directory.Exists(basePath)}");
            Console.WriteLine($"SubFolder1 Exists: {Directory.Exists(subFolder1)}");
            Console.WriteLine($"SubFolder2 Exists: {Directory.Exists(subFolder2)}");
            Console.WriteLine($"test.txt Exists  : {File.Exists(testFile)}");

            Console.WriteLine("\n[ Cleanup: Delete Created File and Directories ]");
            Console.Write("Do you want to delete the created file and directories? (y/n): ");
            string? input = Console.ReadLine();

            if (input?.ToLower() == "y")
            {
                if (File.Exists(testFile))
                    File.Delete(testFile);

                if (Directory.Exists(basePath))
                    Directory.Delete(basePath, true);

                Console.WriteLine("Deletion complete!");
            }
            else
            {
                Console.WriteLine("Deletion skipped.");
            }

            Console.WriteLine("\nExercise 2 Complete!");
        }
    }
}
