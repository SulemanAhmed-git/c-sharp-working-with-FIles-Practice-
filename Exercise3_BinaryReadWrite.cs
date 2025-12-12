using System;
using System.IO;

namespace FileExercises
{
    public class Exercise3_BinaryReadWrite
    {
        public static void Run()
        {
            Console.WriteLine("===== Exercise 3: Binary File Write/Read =====\n");

            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "student.dat");

            string studentName = "John Doe";
            int studentAge = 20;
            double averageScore = 85.5;
            bool isPassed = true;

            Console.WriteLine("[ Student Information to Save ]");
            Console.WriteLine($"Name: {studentName}");
            Console.WriteLine($"Age: {studentAge}");
            Console.WriteLine($"Average Score: {averageScore}");
            Console.WriteLine($"Pass Status: {isPassed}");

            Console.WriteLine("\n[ Writing Data to Binary File ]");

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Write(studentName);
                writer.Write(studentAge);
                writer.Write(averageScore);
                writer.Write(isPassed);
            }

            Console.WriteLine($"File save complete: {filePath}");

            FileInfo fileInfo = new FileInfo(filePath);
            Console.WriteLine($"File size: {fileInfo.Length} bytes");

            Console.WriteLine("\n[ Reading Data from Binary File ]");

            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(fs))
            {
                string name = reader.ReadString();
                int age = reader.ReadInt32();
                double score = reader.ReadDouble();
                bool passed = reader.ReadBoolean();

                Console.WriteLine($"Name: {name}");
                Console.WriteLine($"Age: {age}");
                Console.WriteLine($"Average Score: {score}");
                Console.WriteLine($"Pass Status: {passed}");
            }

            Console.WriteLine("\n[ Additional Practice: Saving Multiple Student Information ]");

            string multiFilePath = Path.Combine(Directory.GetCurrentDirectory(), "students.dat");

            var students = new[]
            {
                (Name: "Alice Kim", Age: 21, Score: 92.3, Passed: true),
                (Name: "Bob Lee", Age: 22, Score: 88.7, Passed: true),
                (Name: "Charlie Park", Age: 20, Score: 45.2, Passed: false)
            };

            using (FileStream fs = new FileStream(multiFilePath, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Write(students.Length);
                foreach (var s in students)
                {
                    writer.Write(s.Name);
                    writer.Write(s.Age);
                    writer.Write(s.Score);
                    writer.Write(s.Passed);
                }
            }

            using (FileStream fs = new FileStream(multiFilePath, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(fs))
            {
                int count = reader.ReadInt32();
                Console.WriteLine($"\nTotal Students: {count}\n");

                for (int i = 0; i < count; i++)
                {
                    string name = reader.ReadString();
                    int age = reader.ReadInt32();
                    double score = reader.ReadDouble();
                    bool passed = reader.ReadBoolean();

                    Console.WriteLine($"{i + 1}. {name} | Age: {age} | Score: {score} | Passed: {passed}");
                }
            }

            Console.WriteLine("\n[ Cleanup: Delete Created Files ]");
            if (File.Exists(filePath)) File.Delete(filePath);
            if (File.Exists(multiFilePath)) File.Delete(multiFilePath);
            Console.WriteLine("Temporary files deleted");

            Console.WriteLine("\nExercise 3 Complete!");
        }
    }
}
