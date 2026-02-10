using System;
using System.Collections.Generic;
using System.Linq;

namespace University_Course_Registration_System
{
     // =========================
    // Program (Menu-Driven)
    // =========================
    class Program
    {
        static void Main()
        {
            UniversitySystem system = new UniversitySystem();
            bool exit = false;

            Console.WriteLine("Welcome to University Course Registration System");

            while (!exit)
            {
                Console.WriteLine("\n1. Add Course");
                Console.WriteLine("2. Add Student");
                Console.WriteLine("3. Register Student for Course");
                Console.WriteLine("4. Drop Student from Course");
                Console.WriteLine("5. Display All Courses");
                Console.WriteLine("6. Display Student Schedule");
                Console.WriteLine("7. Display System Summary");
                Console.WriteLine("8. Exit");

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                try
                {
                    switch(choice){
                        case "1": // Add Course
                            Console.WriteLine("Enter course code:(eg. CS101)");
                            string CourseCode = Console.ReadLine();
                            Console.WriteLine("Enter course name:");
                            string CourseName = Console.ReadLine();
                            Console.WriteLine("Enter course credits:(1 - 4)");
                            int CourseCredits = int.Parse(Console.ReadLine());
                            Console.WriteLine("Enter Max Capacity (default 50):");
                            string capInput = Console.ReadLine();
                            int MaxCapacity = string.IsNullOrWhiteSpace(capInput) ? 50 : int.Parse(capInput);
                            Console.WriteLine("Enter Prerequisites (comma-separated, or Enter for none):");
                            string prereqInput = Console.ReadLine();
                            List<string> Prerequisites = new List<string>();
                            if (!string.IsNullOrWhiteSpace(prereqInput))
                            {
                                foreach (string p in prereqInput.Split(','))
                                {
                                    string t = p.Trim();
                                    if (!string.IsNullOrEmpty(t)){
                                        Prerequisites.Add(t);
                                    }
                                }
                            }
                            system.AddCourse(CourseCode, CourseName, CourseCredits, MaxCapacity, Prerequisites);
                            break;
                        case "2":   // Add Student
                            Console.WriteLine("Enter student ID:(eg: S001)");
                            string StudentID = Console.ReadLine();
                            Console.WriteLine("Enter student name:");
                            string StudentName = Console.ReadLine();
                            Console.WriteLine("Enter student major:");
                            string Major = Console.ReadLine();
                            Console.WriteLine("Enter Max Credits (default 18):");
                            string maxCredInput = Console.ReadLine();
                            int MaxCredits = string.IsNullOrWhiteSpace(maxCredInput) ? 18 : int.Parse(maxCredInput);
                            Console.WriteLine("Enter Completed Courses (comma-separated, or Enter for none):");
                            string completedInput = Console.ReadLine();
                            List<string> CompletedCourses = new List<string>();
                            if (!string.IsNullOrWhiteSpace(completedInput))
                            {
                                foreach (string c in completedInput.Split(','))
                                {
                                    string t = c.Trim();
                                    if (!string.IsNullOrEmpty(t))
                                        CompletedCourses.Add(t);
                                }
                            }
                            system.AddStudent(StudentID, StudentName, Major, MaxCredits, CompletedCourses);
                            break;
                        case "3":
                            // Register Student for Course
                            Console.WriteLine("Enter student Id:");
                            StudentID = Console.ReadLine();
                            Console.WriteLine("Enter course code: ");
                            CourseCode = Console.ReadLine();
                            system.RegisterStudentForCourse(StudentID, CourseCode);
                            break;
                        case "4":
                            Console.WriteLine("Enter student Id:");
                            StudentID = Console.ReadLine();
                            Console.WriteLine("Enter course code: ");
                            CourseCode = Console.ReadLine();
                            system.DropStudentFromCourse(StudentID, CourseCode);
                            break;
                        case "5":
                            system.DisplayAllCourses();
                            break;
                        case "6":
                            Console.WriteLine("Enter student Id:");
                            StudentID = Console.ReadLine();
                            system.DisplayStudentSchedule(StudentID);
                            break;
                        case "7":
                            system.DisplaySystemSummary();
                            break;
                        case "8":
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Enter 1-8.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}