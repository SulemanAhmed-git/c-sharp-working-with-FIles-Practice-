
using System;

namespace FileExercises
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.WriteLine("║       C# File Handling Exercise Program              ║");
                Console.WriteLine("╠══════════════════════════════════════════════════════╣");
                Console.WriteLine("║  1. Query File and Directory Information             ║");
                Console.WriteLine("║  2. Create Files and Directories                     ║");
                Console.WriteLine("║  3. BinaryWriter/BinaryReader Binary Data Read/Write ║");
                Console.WriteLine("║  4. StreamWriter/StreamReader Text File Read/Write   ║");
                Console.WriteLine("║  0. Exit                                             ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.Write("\nEnter the exercise number you want to run: ");

                string? choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Exercise1_FileDirectoryInfo.Run();
                        break;
                    case "2":
                        Exercise2_CreateFileDirectory.Run();
                        break;
                    case "3":
                        Exercise3_BinaryReadWrite.Run();
                        break;
                    case "4":
                        Exercise4_TextReadWrite.Run();
                        break;
                    case "0":
                        Console.WriteLine("Exiting the program.");
                        return;
                    default:
                        Console.WriteLine("Invalid input. Please select again.");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }
}
