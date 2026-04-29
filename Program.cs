/*
 * ============================================================
 *        STUDENT TRACKING SYSTEM - MINI PROJECT
 *        Course : BCA - 3rd Semester
 *        Language: C# Console Application
 *        Description: A simple student tracking system that
 *                     allows adding, viewing, searching, and
 *                     managing student records and marks.
 * ============================================================
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentTrackingSystem
{
    // -------------------------------------------------------
    // CLASS: Student
    // Purpose: Represents a single student with all details
    // -------------------------------------------------------
    class Student
    {
        // Properties (data fields) for each student
        public int RollNumber { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Branch { get; set; }
        public int Semester { get; set; }
        public List<Subject> Subjects { get; set; }

        // Constructor: called when a new Student object is created
        public Student(int roll, string name, string email, string branch, int semester)
        {
            RollNumber = roll;
            Name = name;
            Email = email;
            Branch = branch;
            Semester = semester;
            Subjects = new List<Subject>(); // Empty list of subjects at start
        }

        // Method: Calculate percentage from all subjects
        public double GetPercentage()
        {
            if (Subjects.Count == 0) return 0;
            double total = 0;
            foreach (Subject s in Subjects)
                total += s.MarksObtained;
            return (total / (Subjects.Count * 100.0)) * 100; // Max marks per subject = 100
        }

        // Method: Returns grade based on percentage
        public string GetGrade()
        {
            double percent = GetPercentage();
            if (percent >= 90) return "A+";
            else if (percent >= 80) return "A";
            else if (percent >= 70) return "B+";
            else if (percent >= 60) return "B";
            else if (percent >= 50) return "C";
            else if (percent >= 40) return "D";
            else return "F (Fail)";
        }

        // Method: Returns attendance status
        public string GetAttendanceStatus(double attendance)
        {
            if (attendance >= 75) return "Regular";
            else return "Shortage (Below 75%)";
        }
    }

    // -------------------------------------------------------
    // CLASS: Subject
    // Purpose: Stores one subject's name and marks
    // -------------------------------------------------------
    class Subject
    {
        public string SubjectName { get; set; }
        public int MarksObtained { get; set; }

        // Constructor
        public Subject(string name, int marks)
        {
            SubjectName = name;
            MarksObtained = marks;
        }
    }

    // -------------------------------------------------------
    // CLASS: AttendanceRecord
    // Purpose: Tracks attendance of a student
    // -------------------------------------------------------
    class AttendanceRecord
    {
        public int RollNumber { get; set; }
        public string StudentName { get; set; }
        public int TotalClasses { get; set; }
        public int ClassesAttended { get; set; }

        public AttendanceRecord(int roll, string name, int total, int attended)
        {
            RollNumber = roll;
            StudentName = name;
            TotalClasses = total;
            ClassesAttended = attended;
        }

        // Method: Calculate attendance percentage
        public double GetAttendancePercent()
        {
            if (TotalClasses == 0) return 0;
            return ((double)ClassesAttended / TotalClasses) * 100;
        }
    }

    // -------------------------------------------------------
    // CLASS: StudentManager
    // Purpose: Contains all operations on students (CRUD)
    // -------------------------------------------------------
    class StudentManager
    {
        // List to store all students in memory
        private List<Student> studentList = new List<Student>();

        // List to store attendance records
        private List<AttendanceRecord> attendanceList = new List<AttendanceRecord>();

        // Auto-increment roll number tracker
        private int nextRollNumber = 101;

        // ---- METHOD: Add Student ----
        public void AddStudent()
        {
            Console.Clear();
            PrintHeader("ADD NEW STUDENT");

            Console.Write("  Enter Student Name     : ");
            string name = Console.ReadLine();

            Console.Write("  Enter Email Address    : ");
            string email = Console.ReadLine();

            Console.Write("  Enter Branch (BCA/BSc) : ");
            string branch = Console.ReadLine();

            Console.Write("  Enter Semester (1-6)   : ");
            int semester;
            while (!int.TryParse(Console.ReadLine(), out semester) || semester < 1 || semester > 6)
            {
                Console.Write("  Invalid! Enter Semester (1-6): ");
            }

            // Create student with auto-assigned roll number
            Student newStudent = new Student(nextRollNumber, name, email, branch, semester);
            studentList.Add(newStudent);
            nextRollNumber++;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  [SUCCESS] Student added! Roll Number: {newStudent.RollNumber}");
            Console.ResetColor();
            Pause();
        }

        // ---- METHOD: View All Students ----
        public void ViewAllStudents()
        {
            Console.Clear();
            PrintHeader("ALL STUDENTS");

            if (studentList.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  No students found. Please add students first.");
                Console.ResetColor();
                Pause();
                return;
            }

            // Table header
            Console.WriteLine($"  {"Roll",-6} {"Name",-20} {"Branch",-10} {"Sem",-5} {"Subjects",-10} {"Percentage",-12} {"Grade",-10}");
            Console.WriteLine("  " + new string('-', 76));

            foreach (Student s in studentList)
            {
                Console.WriteLine($"  {s.RollNumber,-6} {s.Name,-20} {s.Branch,-10} {s.Semester,-5} {s.Subjects.Count,-10} {s.GetPercentage(),-12:F1}% {s.GetGrade(),-10}");
            }

            Console.WriteLine($"\n  Total Students: {studentList.Count}");
            Pause();
        }

        // ---- METHOD: Search Student ----
        public void SearchStudent()
        {
            Console.Clear();
            PrintHeader("SEARCH STUDENT");

            Console.Write("  Search by (1) Roll Number  (2) Name : ");
            string choice = Console.ReadLine();

            Student found = null;

            if (choice == "1")
            {
                Console.Write("  Enter Roll Number: ");
                int roll;
                if (int.TryParse(Console.ReadLine(), out roll))
                    found = studentList.FirstOrDefault(s => s.RollNumber == roll);
            }
            else if (choice == "2")
            {
                Console.Write("  Enter Name (partial allowed): ");
                string name = Console.ReadLine().ToLower();
                found = studentList.FirstOrDefault(s => s.Name.ToLower().Contains(name));
            }

            if (found == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  Student not found!");
                Console.ResetColor();
            }
            else
            {
                PrintStudentDetails(found);
            }
            Pause();
        }

        // ---- METHOD: Add Marks for a Student ----
        public void AddMarks()
        {
            Console.Clear();
            PrintHeader("ADD MARKS");

            Console.Write("  Enter Roll Number: ");
            int roll;
            if (!int.TryParse(Console.ReadLine(), out roll))
            {
                Console.WriteLine("  Invalid roll number.");
                Pause();
                return;
            }

            Student s = studentList.FirstOrDefault(st => st.RollNumber == roll);

            if (s == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  Student not found!");
                Console.ResetColor();
                Pause();
                return;
            }

            Console.WriteLine($"\n  Student: {s.Name} | Semester: {s.Semester}");
            Console.Write("  How many subjects? : ");
            int count;
            while (!int.TryParse(Console.ReadLine(), out count) || count < 1)
                Console.Write("  Enter valid number: ");

            s.Subjects.Clear(); // Reset old marks if re-entering

            for (int i = 0; i < count; i++)
            {
                Console.Write($"  Subject {i + 1} Name   : ");
                string subName = Console.ReadLine();

                int marks = -1;
                Console.Write($"  Marks (out of 100) : ");
                while (!int.TryParse(Console.ReadLine(), out marks) || marks < 0 || marks > 100)
                    Console.Write("  Enter marks (0-100): ");

                s.Subjects.Add(new Subject(subName, marks));
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  [SUCCESS] Marks added for {s.Name}. Percentage: {s.GetPercentage():F1}%  Grade: {s.GetGrade()}");
            Console.ResetColor();
            Pause();
        }

        // ---- METHOD: Add/View Attendance ----
        public void ManageAttendance()
        {
            Console.Clear();
            PrintHeader("ATTENDANCE MANAGEMENT");

            Console.WriteLine("  (1) Add Attendance   (2) View All Attendance");
            Console.Write("  Your choice: ");
            string ch = Console.ReadLine();

            if (ch == "1")
            {
                Console.Write("\n  Enter Roll Number   : ");
                int roll;
                if (!int.TryParse(Console.ReadLine(), out roll)) { Pause(); return; }

                Student s = studentList.FirstOrDefault(st => st.RollNumber == roll);
                if (s == null) { Console.WriteLine("  Student not found!"); Pause(); return; }

                Console.Write("  Total Classes Held  : ");
                int total;
                while (!int.TryParse(Console.ReadLine(), out total) || total < 0)
                    Console.Write("  Enter valid number  : ");

                Console.Write("  Classes Attended    : ");
                int attended;
                while (!int.TryParse(Console.ReadLine(), out attended) || attended < 0 || attended > total)
                    Console.Write("  Enter valid number  : ");

                // Remove old record if exists, then add new
                attendanceList.RemoveAll(a => a.RollNumber == roll);
                attendanceList.Add(new AttendanceRecord(roll, s.Name, total, attended));

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n  [SUCCESS] Attendance saved. Attendance: {((double)attended / total * 100):F1}%");
                Console.ResetColor();
            }
            else if (ch == "2")
            {
                if (attendanceList.Count == 0)
                {
                    Console.WriteLine("\n  No attendance records found.");
                }
                else
                {
                    Console.WriteLine($"\n  {"Roll",-6} {"Name",-20} {"Total",-8} {"Attended",-10} {"Percent",-10} {"Status"}");
                    Console.WriteLine("  " + new string('-', 64));

                    foreach (var a in attendanceList)
                    {
                        string status = a.GetAttendancePercent() >= 75 ? "Regular" : "SHORT";
                        ConsoleColor color = a.GetAttendancePercent() >= 75 ? ConsoleColor.Green : ConsoleColor.Red;
                        Console.ForegroundColor = color;
                        Console.WriteLine($"  {a.RollNumber,-6} {a.StudentName,-20} {a.TotalClasses,-8} {a.ClassesAttended,-10} {a.GetAttendancePercent(),-10:F1}% {status}");
                        Console.ResetColor();
                    }
                }
            }
            Pause();
        }

        // ---- METHOD: Generate Report Card ----
        public void GenerateReportCard()
        {
            Console.Clear();
            PrintHeader("GENERATE REPORT CARD");

            Console.Write("  Enter Roll Number: ");
            int roll;
            if (!int.TryParse(Console.ReadLine(), out roll)) { Pause(); return; }

            Student s = studentList.FirstOrDefault(st => st.RollNumber == roll);
            if (s == null) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("  Student not found!"); Console.ResetColor(); Pause(); return; }

            AttendanceRecord att = attendanceList.FirstOrDefault(a => a.RollNumber == roll);

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("  ║           STUDENT REPORT CARD                   ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.WriteLine($"\n  Roll Number  : {s.RollNumber}");
            Console.WriteLine($"  Name         : {s.Name}");
            Console.WriteLine($"  Email        : {s.Email}");
            Console.WriteLine($"  Branch       : {s.Branch}");
            Console.WriteLine($"  Semester     : {s.Semester}");

            if (att != null)
                Console.WriteLine($"  Attendance   : {att.GetAttendancePercent():F1}%  [{(att.GetAttendancePercent() >= 75 ? "Regular" : "SHORTAGE")}]");

            if (s.Subjects.Count > 0)
            {
                Console.WriteLine("\n  Subject-Wise Marks:");
                Console.WriteLine("  " + new string('-', 38));
                Console.WriteLine($"  {"Subject",-20} {"Marks",6} {"Status",8}");
                Console.WriteLine("  " + new string('-', 38));

                foreach (Subject sub in s.Subjects)
                {
                    string status = sub.MarksObtained >= 40 ? "PASS" : "FAIL";
                    Console.ForegroundColor = sub.MarksObtained >= 40 ? ConsoleColor.Green : ConsoleColor.Red;
                    Console.WriteLine($"  {sub.SubjectName,-20} {sub.MarksObtained,6}/100   {status}");
                    Console.ResetColor();
                }

                Console.WriteLine("  " + new string('-', 38));
                Console.WriteLine($"  {"Total Percentage:",-22} {s.GetPercentage(),6:F1}%");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  {"Final Grade:",-22} {s.GetGrade(),8}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n  [No marks added yet]");
                Console.ResetColor();
            }

            Console.WriteLine("\n  ══════════════════════════════════════════════════");
            Pause();
        }

        // ---- METHOD: Delete Student ----
        public void DeleteStudent()
        {
            Console.Clear();
            PrintHeader("DELETE STUDENT");

            Console.Write("  Enter Roll Number to delete: ");
            int roll;
            if (!int.TryParse(Console.ReadLine(), out roll)) { Pause(); return; }

            Student s = studentList.FirstOrDefault(st => st.RollNumber == roll);

            if (s == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  Student not found.");
                Console.ResetColor();
            }
            else
            {
                Console.Write($"  Confirm delete '{s.Name}'? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    studentList.Remove(s);
                    attendanceList.RemoveAll(a => a.RollNumber == roll);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("  [SUCCESS] Student deleted.");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("  Delete cancelled.");
                }
            }
            Pause();
        }

        // ---- METHOD: Show Summary Statistics ----
        public void ShowStatistics()
        {
            Console.Clear();
            PrintHeader("STATISTICS SUMMARY");

            if (studentList.Count == 0)
            {
                Console.WriteLine("  No data to show.");
                Pause();
                return;
            }

            int totalStudents = studentList.Count;
            int withMarks = studentList.Count(s => s.Subjects.Count > 0);
            double avgPercent = withMarks > 0
                ? studentList.Where(s => s.Subjects.Count > 0).Average(s => s.GetPercentage())
                : 0;

            int gradeAPlus = studentList.Count(s => s.GetGrade() == "A+");
            int gradeA = studentList.Count(s => s.GetGrade() == "A");
            int fail = studentList.Count(s => s.GetGrade() == "F (Fail)");
            int shortage = attendanceList.Count(a => a.GetAttendancePercent() < 75);

            Console.WriteLine($"  Total Students         : {totalStudents}");
            Console.WriteLine($"  Students with Marks    : {withMarks}");
            Console.WriteLine($"  Class Average          : {avgPercent:F1}%");
            Console.WriteLine($"  Students with A+ Grade : {gradeAPlus}");
            Console.WriteLine($"  Students with A  Grade : {gradeA}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Students Failed        : {fail}");
            Console.WriteLine($"  Attendance Shortage    : {shortage}");
            Console.ResetColor();

            Pause();
        }

        // ---- HELPER: Print student details ----
        private void PrintStudentDetails(Student s)
        {
            Console.WriteLine($"\n  Roll Number  : {s.RollNumber}");
            Console.WriteLine($"  Name         : {s.Name}");
            Console.WriteLine($"  Email        : {s.Email}");
            Console.WriteLine($"  Branch       : {s.Branch}");
            Console.WriteLine($"  Semester     : {s.Semester}");
            Console.WriteLine($"  Subjects     : {s.Subjects.Count}");
            if (s.Subjects.Count > 0)
            {
                Console.WriteLine($"  Percentage   : {s.GetPercentage():F1}%");
                Console.WriteLine($"  Grade        : {s.GetGrade()}");
            }
        }

        // ---- HELPER: Print a section header ----
        public static void PrintHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ┌─────────────────────────────────────────────────┐");
            Console.WriteLine($"  │   {title,-47}│");
            Console.WriteLine("  └─────────────────────────────────────────────────┘");
            Console.ResetColor();
            Console.WriteLine();
        }

        // ---- HELPER: Pause and wait for key ----
        public static void Pause()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\n  Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }

    // -------------------------------------------------------
    // CLASS: Program
    // Purpose: Entry point — shows the main menu
    // -------------------------------------------------------
    class Program
    {
        static void Main(string[] args)
        {
            // Set console title
            Console.Title = "Student Tracking System | BCA Mini Project";

            StudentManager manager = new StudentManager();

            // Seed some demo data so the project isn't empty on first run
            SeedDemoData(manager);

            bool running = true;

            // Main application loop
            while (running)
            {
                Console.Clear();
                PrintMainMenu();

                Console.Write("  Enter your choice (1-9): ");
                string input = Console.ReadLine();

                // Route to the appropriate module
                switch (input)
                {
                    case "1": manager.AddStudent(); break;
                    case "2": manager.ViewAllStudents(); break;
                    case "3": manager.SearchStudent(); break;
                    case "4": manager.AddMarks(); break;
                    case "5": manager.ManageAttendance(); break;
                    case "6": manager.GenerateReportCard(); break;
                    case "7": manager.DeleteStudent(); break;
                    case "8": manager.ShowStatistics(); break;
                    case "9":
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n  Thank you for using Student Tracking System!");
                        Console.WriteLine("  Goodbye!\n");
                        Console.ResetColor();
                        running = false;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n  Invalid choice. Please enter 1-9.");
                        Console.ResetColor();
                        StudentManager.Pause();
                        break;
                }
            }
        }

        // ---- METHOD: Print the main menu ----
        static void PrintMainMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
  ╔══════════════════════════════════════════════════════╗
  ║          STUDENT TRACKING SYSTEM v1.0               ║
  ║          BCA Mini Project | 3rd Semester            ║
  ╚══════════════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(@"
  ┌─────────────────────────────────────────────┐
  │  MAIN MENU                                  │
  ├─────────────────────────────────────────────┤
  │  1. Add New Student                         │
  │  2. View All Students                       │
  │  3. Search Student                          │
  │  4. Add / Update Marks                      │
  │  5. Manage Attendance                       │
  │  6. Generate Report Card                    │
  │  7. Delete Student                          │
  │  8. Statistics Summary                      │
  │  9. Exit                                    │
  └─────────────────────────────────────────────┘");
            Console.ResetColor();
        }

        // ---- METHOD: Add sample demo students ----
        // This gives pre-loaded data so you can test immediately
        static void SeedDemoData(StudentManager manager)
        {
            // We'll directly access the internal method by re-using the manager
            // For demo: we add 3 students manually through the list
            // (In real project, you can remove this or keep it for testing)

            // NOTE: Since studentList is private, demo data is pre-loaded
            // using the public AddStudent flow alternatively.
            // For simplicity, the system starts fresh — use option 1 to add students.
            // You can uncomment the lines below to pre-load data if needed.

            /*
            Example of how to pre-load (would need public access to list):
            studentList.Add(new Student(101, "Rahul Sharma", "rahul@bca.edu", "BCA", 3));
            studentList.Add(new Student(102, "Priya Verma",  "priya@bca.edu", "BCA", 3));
            */
        }
    }
}