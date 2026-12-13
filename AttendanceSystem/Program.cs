using System;
using System.IO;

namespace AttendanceSystem
{
    internal class Program
    {
        static string[] names = new string[40];
        static bool[,] attendance = new bool[40, 30]; // true = present, false = absent
        static int studentCount = 0;

        // Start the program and keep showing the menu until the user exits
        static void Main(string[] args)
        {
            int choice = 0;
            // Repeat the menu until the user enters 8 to exit
            do
            {
                ShowMenu();
                choice = ReadIntInRange("Enter your choice (1-8): ", 1, 8);
                Console.WriteLine();
                RunMenuChoice(choice);
                Console.WriteLine();
            }
            while (choice != 8);
        }

        // Send the user's menu choice to the right group of actions
        static void RunMenuChoice(int choice)
        {
            // Options 1 to 4 are student and percentage actions
            if (choice <= 4)
            {
                RunStudentChoice(choice);
            }
            else
            {
                RunReportAndFileChoice(choice);
            }
        }

        // Run menu options 1, 2, 3, or 4
        static void RunStudentChoice(int choice)
        {
            switch (choice)
            {
                case 1:
                    AddStudent();
                    break;
                case 2:
                    MarkAttendance();
                    break;
                case 3:
                    ShowPercentages();
                    break;
                case 4:
                    ShowLowAttendance();
                    break;
            }
        }

        // Run menu options 5, 6, 7, or 8
        static void RunReportAndFileChoice(int choice)
        {
            switch (choice)
            {
                case 5:
                    ShowMonthlyReport();
                    break;
                case 6:
                    SaveData();
                    break;
                case 7:
                    LoadData();
                    break;
                case 8:
                    ExitProgram();
                    break;
            }
        }

        // Ask if the user wants to save before closing the program
        static void ExitProgram()
        {
            int saveChoice = ReadIntInRange("Save before exiting? (1 = Yes, 0 = No): ", 0, 1);
            // Save the data if the user picked 1
            if (saveChoice == 1)
            {
                SaveData();
            }
            Console.WriteLine("Goodbye!");
        }

        // Show all 8 menu options on the screen
        static void ShowMenu()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("    STUDENT ATTENDANCE MANAGEMENT SYSTEM  ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Add student");
            Console.WriteLine("2. Mark attendance for one day");
            Console.WriteLine("3. Show attendance percentage of all students");
            Console.WriteLine("4. Show students with attendance below 75%");
            Console.WriteLine("5. Show monthly attendance report");
            Console.WriteLine("6. Save data to file");
            Console.WriteLine("7. Load data from file");
            Console.WriteLine("8. Exit");
            Console.WriteLine("==========================================");
        }

        // Keep asking for a number until it is inside min and max
        static int ReadIntInRange(string message, int min, int max)
        {
            int number = 0;
            // Repeat until the user types a number inside the allowed range
            do
            {
                Console.Write(message);
                number = Convert.ToInt32(Console.ReadLine());
                // Show an error if the number is too small or too big
                if (number < min || number > max)
                {
                    Console.WriteLine("Invalid number. Try again.");
                }
            } while (number < min || number > max);
            return number;
        }

        // Add one new student to the names list
        static void AddStudent()
        {
            Console.WriteLine("==== ADD STUDENT ====");
            // Check if the array already holds 40 students
            if (studentCount >= 40)
            {
                Console.WriteLine("Cannot add more than 40 students.");
            }
            else
            {
                Console.Write("Enter student name: ");
                names[studentCount] = Console.ReadLine();
                ClearStudentDays(studentCount);
                studentCount = studentCount + 1;
                Console.WriteLine("Student added. Total students: " + studentCount);
            }
        }

        // Set all 30 days to absent for a new student
        static void ClearStudentDays(int studentNumber)
        {
            // Go through all 30 days and set each one to false
            for (int d = 0; d < 30; d++)
            {
                attendance[studentNumber, d] = false;
            }
        }

        // Ask for a day and mark attendance for all students
        static void MarkAttendance()
        {
            Console.WriteLine("==== MARK ATTENDANCE ====");
            // Check if there are any students in the list
            if (studentCount == 0)
            {
                Console.WriteLine("No students found. Please add students first.");
            }
            else
            {
                int dayNumber = ReadIntInRange("Enter day (1-30): ", 1, 30);
                MarkOneDayForAll(dayNumber);
                Console.WriteLine("Attendance marked for Day " + dayNumber + ".");
            }
        }

        // Ask present or absent for each student on one day
        static void MarkOneDayForAll(int dayNumber)
        {
            int dayIndex = dayNumber - 1;
            // Go through each student from first to last
            for (int i = 0; i < studentCount; i++)
            {
                int status = ReadIntInRange(names[i] + " (1 = Present, 0 = Absent): ", 0, 1);
                // Store true if 1 was entered, or false if 0 was entered
                if (status == 1)
                {
                    attendance[i, dayIndex] = true;
                }
                else
                {
                    attendance[i, dayIndex] = false;
                }
            }
        }

        // Count present days for one student and return whole-number percentage
        static int CalculatePercentage(int studentNumber)
        {
            int presentDays = 0;
            // Check all 30 days for this student
            for (int d = 0; d < 30; d++)
            {
                // Add 1 to presentDays if the student was present
                if (attendance[studentNumber, d] == true)
                {
                    presentDays = presentDays + 1;
                }
            }
            int percentage = presentDays * 100 / 30;
            return percentage;
        }

        // Show the attendance percentage of every student
        static void ShowPercentages()
        {
            Console.WriteLine("==== ATTENDANCE PERCENTAGES ====");
            // Check if there are any students to display
            if (studentCount == 0)
            {
                Console.WriteLine("No students found.");
            }
            else
            {
                // Print each student's name and percentage one by one
                for (int i = 0; i < studentCount; i++)
                {
                    int percentage = CalculatePercentage(i);
                    Console.WriteLine(names[i] + " - " + percentage + "%");
                }
            }
        }

        // Show students whose attendance percentage is below 75%
        static void ShowLowAttendance()
        {
            Console.WriteLine("==== STUDENTS BELOW 75% ====");
            // Check if there are any students in the list
            if (studentCount == 0)
            {
                Console.WriteLine("No students found.");
            }
            else
            {
                PrintLowAttendanceList();
            }
        }

        // Go through all students and print those below 75%
        static void PrintLowAttendanceList()
        {
            bool foundLow = false;
            // Check each student's percentage one by one
            for (int i = 0; i < studentCount; i++)
            {
                int percentage = CalculatePercentage(i);
                // Print the student if their attendance is under 75%
                if (percentage < 75)
                {
                    Console.WriteLine(names[i] + " - " + percentage + "%");
                    foundLow = true;
                }
            }
            // Show a message if no student was below 75%
            if (foundLow == false)
            {
                Console.WriteLine("No student is below 75%.");
            }
        }

        // Show the 30-day attendance report for all students
        static void ShowMonthlyReport()
        {
            Console.WriteLine("==== MONTHLY ATTENDANCE REPORT ====");
            // Check if there are any students to display
            if (studentCount == 0)
            {
                Console.WriteLine("No students found.");
            }
            else
            {
                // Print the report for each student one by one
                for (int i = 0; i < studentCount; i++)
                {
                    PrintStudentReport(i);
                }
            }
        }

        // Print one student's name and P or A for all 30 days
        static void PrintStudentReport(int studentNumber)
        {
            Console.WriteLine(names[studentNumber]);
            // Print P or A for each of the 30 days
            for (int d = 0; d < 30; d++)
            {
                // Print P if the student was present, or A if absent
                if (attendance[studentNumber, d] == true)
                {
                    Console.Write("P ");
                }
                else
                {
                    Console.Write("A ");
                }
            }
            Console.WriteLine();
        }

        // Save student count, names, and attendance to attendance.txt
        static void SaveData()
        {
            int totalLines = 1 + studentCount * 31;
            string[] lines = new string[totalLines];
            // Put studentCount on the first line
            lines[0] = "" + studentCount;
            int lineNumber = 1;
            // Write each student's name and 30 days into the lines array
            for (int i = 0; i < studentCount; i++)
            {
                lines[lineNumber] = names[i];
                lineNumber = lineNumber + 1;
                lineNumber = SaveStudentDays(i, lines, lineNumber);
            }
            File.WriteAllLines("attendance.txt", lines);
            Console.WriteLine("Data saved to attendance.txt.");
        }

        // Put 30 lines of "1" or "0" for one student into the lines array
        static int SaveStudentDays(int studentNumber, string[] lines, int lineNumber)
        {
            // Go through all 30 days for this student
            for (int d = 0; d < 30; d++)
            {
                // Save "1" if present, or "0" if absent
                if (attendance[studentNumber, d] == true)
                {
                    lines[lineNumber] = "1";
                }
                else
                {
                    lines[lineNumber] = "0";
                }
                lineNumber = lineNumber + 1;
            }
            return lineNumber;
        }

        // Load student count, names, and attendance from attendance.txt
        static void LoadData()
        {
            // Check if the file exists before trying to open it
            if (File.Exists("attendance.txt") == false)
            {
                Console.WriteLine("File attendance.txt does not exist.");
            }
            else
            {
                string[] lines = File.ReadAllLines("attendance.txt");
                // Read studentCount from the first line
                studentCount = Convert.ToInt32(lines[0]);
                int lineNumber = 1;
                // Read each student's name and 30 days from the file lines
                for (int i = 0; i < studentCount; i++)
                {
                    names[i] = lines[lineNumber];
                    lineNumber = lineNumber + 1;
                    lineNumber = LoadStudentDays(i, lines, lineNumber);
                }
                Console.WriteLine("Data loaded from attendance.txt.");
            }
        }

        // Read 30 lines of "1" or "0" for one student from the lines array
        static int LoadStudentDays(int studentNumber, string[] lines, int lineNumber)
        {
            // Go through all 30 days for this student
            for (int d = 0; d < 30; d++)
            {
                int savedValue = Convert.ToInt32(lines[lineNumber]);
                // Set true if the line was 1, or false if it was 0
                if (savedValue == 1)
                {
                    attendance[studentNumber, d] = true;
                }
                else
                {
                    attendance[studentNumber, d] = false;
                }
                lineNumber = lineNumber + 1;
            }
            return lineNumber;
        }
    }
}
