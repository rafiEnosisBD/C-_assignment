using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StudentGradeSystem
{
    // Student class to hold student information
    public class Student
    {
        public string Name { get; set; }
        public int Roll { get; set; }

        public Student(string name, int roll)
        {
            Name = name;
            Roll = roll;
        }
    }

    // StudentResult class to hold result information
    public class StudentResult
    {
        public int Roll { get; set; }
        public string Subject { get; set; }
        public double GP { get; set; }

        public StudentResult(int roll, string subject, double gp)
        {
            Roll = roll;
            Subject = subject;
            GP = gp;
        }
    }

    // Class to hold final output data
    public class StudentCG
    {
        public string Name { get; set; }
        public int Roll { get; set; }
        public double CG { get; set; }

        public StudentCG(string name, int roll, double cg)
        {
            Name = name;
            Roll = roll;
            CG = cg;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // File paths : Insert the proper file path before running the program
                string studentFile = "C:\\Users\\syed.hasan\\Desktop\\C#_assignment\\C#_assignment\\assignment\\data\\students.txt";
                string resultsFile = "C:\\Users\\syed.hasan\\Desktop\\C#_assignment\\C#_assignment\\assignment\\data\\results.txt";
                string outputFile = "C:\\Users\\syed.hasan\\Desktop\\C#_assignment\\C#_assignment\\assignment\\data\\output.txt";

                // Read and populate Student list
                List<Student> students = ReadStudents(studentFile);
                Console.WriteLine($"Loaded {students.Count} students");

                // Read and populate StudentResult list
                List<StudentResult> results = ReadResults(resultsFile);
                Console.WriteLine($"Loaded {results.Count} results");

                // Calculate CG for each student
                List<StudentCG> studentCGs = CalculateCGs(students, results);

                // Sort by CG (descending), then Roll (ascending), then Name (ascending)
                var sortedList = studentCGs
                    .OrderByDescending(s => s.CG)
                    .ThenBy(s => s.Roll)
                    .ThenBy(s => s.Name)
                    .ToList();

                // Write output to file
                WriteOutput(outputFile, sortedList);

                Console.WriteLine($"\nOutput written to {outputFile}");
                Console.WriteLine("\nSorted Student List:");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine($"{"Name",-20} {"Roll",-10} {"CG",-10}");
                Console.WriteLine("----------------------------------------");
                foreach (var student in sortedList)
                {
                    Console.WriteLine($"{student.Name,-20} {student.Roll,-10} {student.CG,-10:F2}");
                }
                Console.WriteLine("----------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Read students from file
        static List<Student> ReadStudents(string filePath)
        {
            List<Student> students = new List<Student>();

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Student file not found: {filePath}");
            }

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(',');
                if (parts.Length >= 2)
                {
                    string name = parts[0].Trim();
                    int roll = int.Parse(parts[1].Trim());
                    students.Add(new Student(name, roll));
                }
            }

            return students;
        }

        // Read results from file
        static List<StudentResult> ReadResults(string filePath)
        {
            List<StudentResult> results = new List<StudentResult>();

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Results file not found: {filePath}");
            }

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(',');
                if (parts.Length >= 3)
                {
                    int roll = int.Parse(parts[0].Trim());
                    string subject = parts[1].Trim();
                    double gp = double.Parse(parts[2].Trim());
                    results.Add(new StudentResult(roll, subject, gp));
                }
            }

            return results;
        }

        // Calculate CG (average GP) for each student
        static List<StudentCG> CalculateCGs(List<Student> students, List<StudentResult> results)
        {
            List<StudentCG> studentCGs = new List<StudentCG>();

            foreach (var student in students)
            {
                var studentResults = results.Where(r => r.Roll == student.Roll).ToList();

                if (studentResults.Count > 0)
                {
                    double cg = studentResults.Average(r => r.GP);
                    studentCGs.Add(new StudentCG(student.Name, student.Roll, cg));
                }
                else
                {
                    // If no results found, CG is 0
                    studentCGs.Add(new StudentCG(student.Name, student.Roll, 0.0));
                }
            }

            return studentCGs;
        }

        // Write output to file
        static void WriteOutput(string filePath, List<StudentCG> students)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("Student Grade Report");
                writer.WriteLine("========================================");
                writer.WriteLine($"{"Name",-20} {"Roll",-10} {"CG",-10}");
                writer.WriteLine("========================================");

                foreach (var student in students)
                {
                    writer.WriteLine($"{student.Name,-20} {student.Roll,-10} {student.CG,-10:F2}");
                }

                writer.WriteLine("========================================");
            }
        }
    }
}
