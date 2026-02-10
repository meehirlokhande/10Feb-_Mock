using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Course_Registration_System
{
    // =========================
    // Student Class
    // =========================
    public class Student
    {
        public string StudentId { get; private set; }
        public string Name { get; private set; }
        public string Major { get; private set; }
        public int MaxCredits { get; private set; }

        public List<string> CompletedCourses { get; private set; }
        public List<Course> RegisteredCourses { get; private set; }

        public Student(string id, string name, string major, int maxCredits = 18, List<string> completedCourses = null)
        {
            StudentId = id;
            Name = name;
            Major = major;
            MaxCredits = maxCredits;
            CompletedCourses = completedCourses ?? new List<string>();
            RegisteredCourses = new List<Course>();
        }

        public int GetTotalCredits()
        {
            // TODO: Return sum of credits of all RegisteredCourses
            int total = 0;
            foreach (var c in RegisteredCourses)
                total += c.Credits;
            return total;
        }

        public bool CanAddCourse(Course course)
        {
            // TODO:
            // 1. Course should not already be registered
            // 2. Total credits + course credits <= MaxCredits
            // 3. Course prerequisites must be satisfied
             // Already registered?
            foreach (var c in RegisteredCourses)
            {
                if (string.Equals(c.CourseCode, course.CourseCode, StringComparison.OrdinalIgnoreCase))
                    return false;
            }
            if (GetTotalCredits() + course.Credits > MaxCredits)
                return false;
            if (!course.HasPrerequisites(CompletedCourses))
                return false;
            return true;
        }

        public bool AddCourse(Course course)
        {
            // TODO:
            // 1. Call CanAddCourse
            // 2. Check course capacity
            // 3. Add course to RegisteredCourses
            // 4. Call course.EnrollStudent()
            if (!CanAddCourse(course) || course.IsFull())
                return false;
            RegisteredCourses.Add(course);
            course.EnrollStudent();
            return true;
        }

        public bool DropCourse(string courseCode)
        {
            // TODO:
            // 1. Find course by code
            // 2. Remove from RegisteredCourses
            // 3. Call course.DropStudent()
             Course found = null;
            foreach (var c in RegisteredCourses)
            {
                if (string.Equals(c.CourseCode, courseCode, StringComparison.OrdinalIgnoreCase))
                {
                    found = c;
                    break;
                }
            }
            if (found == null)
                return false;
            RegisteredCourses.Remove(found);
            found.DropStudent();
            return true;
        }

        public void DisplaySchedule()
        {
            // TODO:
            // Display course code, name, and credits
            // If no courses registered, display appropriate message
             if (RegisteredCourses.Count == 0)
            {
                Console.WriteLine("No courses registered.");
                return;
            }
            Console.WriteLine("Course Code ,Course Name ,Credits");
            foreach (var c in RegisteredCourses)
                Console.WriteLine($"{c.CourseCode}{c.CourseName}{c.Credits}");
        }
    }
}
