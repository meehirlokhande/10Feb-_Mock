using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Course_Registration_System
{
    // =========================
    // University System Class
    // =========================
    public class UniversitySystem
    {
        public Dictionary<string, Course> AvailableCourses { get; private set; }
        public Dictionary<string, Student> Students { get; private set; }

        public UniversitySystem()
        {
            AvailableCourses = new Dictionary<string, Course>();
            Students = new Dictionary<string, Student>();
        }

        public void AddCourse(string code, string name, int credits, int maxCapacity = 50, List<string> prerequisites = null)
        {
            // TODO:
            // 1. Throw ArgumentException if course code exists
            // 2. Create Course object
            // 3. Add to AvailableCourses
            if(AvailableCourses.ContainsKey(code)){
                throw new ArgumentException("Course code already exists");
            }else{
                Course course = new Course(code,name,credits,maxCapacity,prerequisites);
                AvailableCourses.Add(code,course);
                Console.WriteLine($"Course {code} added successfully");
            }
        }

        public void AddStudent(string id, string name, string major, int maxCredits = 18, List<string> completedCourses = null)
        {
            // TODO:
            // 1. Throw ArgumentException if student ID exists
            // 2. Create Student object
            // 3. Add to Students dictionary
            if(Students.ContainsKey(id)){
                throw new ArgumentException("Student ID already exists");
            }else{
                Student student = new Student(id,name,major,maxCredits,completedCourses);
                Students.Add(id,student);
                Console.WriteLine($"Student {id} added successfully");
            }
        }

        public bool RegisterStudentForCourse(string studentId, string courseCode)
        {
            // TODO:
            // 1. Validate student and course existence
            // 2. Call student.AddCourse(course)
            // 3. Display meaningful messages
            // if(Students.ContainsKey(studentId) && AvailableCourses.ContainsKey(courseCode)){
            //     Student student = Students[studentId];
            //     Course course = AvailableCourses[courseCode];
            //     Student.AddCourse(course);
             if (!Students.ContainsKey(studentId))
            {
                Console.WriteLine("Student not found.");
                return false;
            }
            if (!AvailableCourses.ContainsKey(courseCode))
            {
                Console.WriteLine("Course not found.");
                return false;
            }
            var student = Students[studentId];
            var course = AvailableCourses[courseCode];
            if (course.IsFull())
            {
                Console.WriteLine("Course is full.");
                return false;
            }
            if (!student.CanAddCourse(course))
            {
                Console.WriteLine("Prerequisites not met or credit limit exceeded or already registered.");
                return false;
            }
            bool ok = student.AddCourse(course);
            if (ok)
                Console.WriteLine($"Registration successful! Total credits: {student.GetTotalCredits()}/{student.MaxCredits}.");
            return ok;
        }

        public bool DropStudentFromCourse(string studentId, string courseCode)
        {
            // TODO:
            // 1. Validate student existence
            // 2. Call student.DropCourse(courseCode)
             if (!Students.ContainsKey(studentId))
            {
                Console.WriteLine("Student not found.");
                return false;
            }
            bool ok = Students[studentId].DropCourse(courseCode);
            if (!ok)
                Console.WriteLine("Course not in schedule.");
            return ok;
        }

        public void DisplayAllCourses()
        {
            // TODO:
            // Display course code, name, credits, enrollment info
             if (AvailableCourses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return;
            }
            Console.WriteLine("Available Courses:");
            Console.WriteLine("Code\tName\tCredits\tEnrollment");
            foreach (var c in AvailableCourses.Values)
                Console.WriteLine($"{c.CourseCode}\t{c.CourseName}\t{c.Credits}\t{c.GetCurrentEnrollment()}/{c.MaxCapacity}");
        }

        public void DisplayStudentSchedule(string studentId)
        {
            // TODO:
            // Validate student existence
            // Call student.DisplaySchedule()
           if (!Students.ContainsKey(studentId))
            {
                Console.WriteLine("Student not found.");
                return;
            }
            Students[studentId].DisplaySchedule();
        }

        public void DisplaySystemSummary()
        {
            // TODO:
            // Display total students, total courses, average enrollment
            int totalStudents = Students.Count;
            int totalCourses = AvailableCourses.Count;
            int sumEnrollment = 0;
            foreach (var c in AvailableCourses.Values)
                sumEnrollment += c.GetCurrentEnrollment();
            double avg = totalCourses > 0 ? (double)sumEnrollment / totalCourses : 0.0;
            Console.WriteLine("System Summary:");
            Console.WriteLine($"- Total Students: {totalStudents}");
            Console.WriteLine($"- Total Courses: {totalCourses}");
            Console.WriteLine($"- Average Enrollment: {avg:F1}");
        }
    }
}

