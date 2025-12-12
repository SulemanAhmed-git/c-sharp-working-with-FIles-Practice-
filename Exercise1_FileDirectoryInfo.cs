using Microsoft.VisualBasic;
using System;
using System.IO;

namespace FileExercises
{
    public class Exercise1_FileDirectoryInfo
    {
        public static void Run()
        {
            Console.WriteLine("===== Exercise 1: File and Directory Information Query =====\n");

            // Get current executable file path
            string currentExePath = System.Reflection.Assembly.GetExecutingAssembly().Location;

            // Get current directory path
            string currentDirectory = Directory.GetCurrentDirectory();

            Console.WriteLine("[ File Information Query ]");
            Console.WriteLine($"File to query: {currentExePath}\n");

         
            FileInfo fileInfo = new FileInfo(currentExePath);

            Console.WriteLine($"File Name       : {fileInfo.Name}");
            Console.WriteLine($"Full Path       : {fileInfo.FullName}");
            Console.WriteLine($"File Size       : {fileInfo.Length} bytes");
            Console.WriteLine($"Created On      : {fileInfo.CreationTime}");
            Console.WriteLine($"Last Modified   : {fileInfo.LastWriteTime}");

            Console.WriteLine("\n[ Directory Information Query ]");
            Console.WriteLine($"Directory to query: {currentDirectory}\n");

            
            DirectoryInfo dirInfo = new DirectoryInfo(currentDirectory);

            Console.WriteLine($"Directory Name  : {dirInfo.Name}");
            Console.WriteLine($"Full Path       : {dirInfo.FullName}");
            Console.WriteLine($"Created On      : {dirInfo.CreationTime}");

            Console.WriteLine("\n[ File List in Directory ]");

            
            FileInfo[] allFiles = dirInfo.GetFiles();

            foreach (var f in allFiles)
            {
                Console.WriteLine($"- {f.Name} ({f.Length} bytes)");
            }

            Console.WriteLine("\n[ Subdirectory List ]");

            
            DirectoryInfo[] subDirs = dirInfo.GetDirectories();

            foreach (var d in subDirs)
            {
                Console.WriteLine($"- {d.Name}");
            }

            Console.WriteLine("\nExercise 1 Complete!");
        }
    }
}
