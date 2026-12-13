using System;
using System.IO;

namespace AttendanceSystem
{
    internal class Program
    {
        static string[] names = new string[40];
        static bool[,] attendance = new bool[40, 30]; // true = present, false = absent
        static int studentCount = 0;

        // Entry point of the program that runs the main menu loop
        static void Main(string[] args)
        {
            int choice = 0;

            // Keep showing the menu until the user chooses Exit (8)
            do
            {
                ShowMenu();
                choice = ReadIntInRange("Enter your choice (1-8): ", 1, 8);
                Console.WriteLine();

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
                        int saveChoice = ReadIntInRange("Do you want to save before exiting? (1 = Yes, 0 = No): ", 0, 1);
                        if (saveChoice == 1)
                        {
                            SaveData();
                        }
                        Console.WriteLine("Exiting program. Goodbye!");
                        break;
                }

                Console.WriteLine();
            }
            while (choice != 8);
        }

        // Displays the main menu options on the console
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

        // Keeps asking the user until they enter a valid integer between min and max
        static int ReadIntInRange(string message, int min, int max)
        {
            int value = 0;
            bool valid = false;

            // Repeat until the user enters a valid number inside the allowed range
            do
            {
                Console.Write(message);
                string input = Console.ReadLine() + "";
                bool isNum = true;

                if (input.Length == 0)
                {
                    isNum = false;
                }
                else
                {
                    int start = 0;
                    if (input[0] == '-')
                    {
                        if (input.Length == 1)
                        {
                            isNum = false;
                        }
                        start = 1;
                    }

                    // Check each character to make sure it is a digit
                    for (int i = start; i < input.Length; i++)
                    {
                        if (input[i] < '0' || input[i] > '9')
                        {
                            isNum = false;
                            break;
                        }
                    }
                }

                if (isNum)
                {
                    if (input.Length > 9)
                    {
                        Console.WriteLine("Please enter a number between " + min + " and " + max + ".");
                    }
                    else
                    {
                        value = Convert.ToInt32(input);
                        if (value >= min && value <= max)
                        {
                            valid = true;
                        }
                        else
                        {
                            Console.WriteLine("Please enter a number between " + min + " and " + max + ".");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                }
            }
            while (valid == false);

            return value;
        }

        // Adds a new student to the names array if capacity is not full
        static void AddStudent()
        {
            Console.WriteLine("=============== ADD STUDENT ===============");

            if (studentCount >= 40)
            {
                Console.WriteLine("Cannot add more students. Maximum limit of 40 reached.");
                return;
            }

            string name = "";

            // Keep asking until the user enters a non-empty student name
            do
            {
                Console.Write("Enter student name: ");
                name = Console.ReadLine() + "";
                if (name.Length == 0)
                {
                    Console.WriteLine("Name cannot be empty.");
                }
            }
            while (name.Length == 0);

            names[studentCount] = name;

            // Initialize all 30 days as absent for the newly added student
            for (int d = 0; d < 30; d++)
            {
                attendance[studentCount, d] = false;
            }

            studentCount++;
            Console.WriteLine("Student added successfully. Total students: " + studentCount);
        }

        // Marks present or absent for every student on a chosen day
        static void MarkAttendance()
        {
            Console.WriteLine("============= MARK ATTENDANCE =============");

            if (studentCount == 0)
            {
                Console.WriteLine("No students found. Please add students first.");
                return;
            }

            int day = ReadIntInRange("Enter day (1-30): ", 1, 30);
            int dayIndex = day - 1;

            // Loop through every student and record attendance for the chosen day
            for (int i = 0; i < studentCount; i++)
            {
                int status = ReadIntInRange((i + 1) + ". " + names[i] + " (1 = Present, 0 = Absent): ", 0, 1);
                if (status == 1)
                {
                    attendance[i, dayIndex] = true;
                }
                else
                {
                    attendance[i, dayIndex] = false;
                }
            }

            Console.WriteLine("Attendance marked for Day " + day + ".");
        }

        // Calculates the attendance percentage of one student over 30 days
        static double CalculatePercentage(int studentIndex)
        {
            int presentDays = 0;

            // Count how many days the student was marked present
            for (int d = 0; d < 30; d++)
            {
                if (attendance[studentIndex, d] == true)
                {
                    presentDays++;
                }
            }

            double percentage = presentDays * 100.0 / 30;
            return percentage;
        }

        // Displays the attendance percentage of every student
        static void ShowPercentages()
        {
            Console.WriteLine("========== ATTENDANCE PERCENTAGE ==========");

            if (studentCount == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine("No.  Name                Percentage");
            Console.WriteLine("==========================================");

            // Print each student's index, name, and attendance percentage
            for (int i = 0; i < studentCount; i++)
            {
                int num = i + 1;
                if (num < 10)
                {
                    Console.Write(num + ".   ");
                }
                else
                {
                    Console.Write(num + ".  ");
                }

                if (names[i].Length <= 18)
                {
                    Console.Write(names[i]);
                    // Print spaces to align the percentage column
                    for (int s = names[i].Length; s < 20; s++)
                    {
                        Console.Write(" ");
                    }
                }
                else
                {
                    // Print the first 17 characters if the name is too long
                    for (int c = 0; c < 17; c++)
                    {
                        Console.Write(names[i][c]);
                    }
                    Console.Write(".. ");
                }

                double pct = CalculatePercentage(i);
                double roundedPct = Convert.ToInt32(pct * 100) / 100.0;
                Console.WriteLine(roundedPct.ToString() + "%");
            }
        }

        // Displays students whose attendance percentage is below 75%
        static void ShowLowAttendance()
        {
            Console.WriteLine("======= STUDENTS BELOW 75% ATTENDANCE =======");

            if (studentCount == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            bool found = false;

            // Check each student and print only those below 75%
            for (int i = 0; i < studentCount; i++)
            {
                double pct = CalculatePercentage(i);
                if (pct < 75.0)
                {
                    double roundedPct = Convert.ToInt32(pct * 100) / 100.0;
                    Console.WriteLine((i + 1) + ". " + names[i] + " - " + roundedPct.ToString() + "%");
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("All students have 75% or higher attendance.");
            }
        }

        // Prints a full 30-day attendance table for all students
        static void ShowMonthlyReport()
        {
            Console.WriteLine("======================================== MONTHLY ATTENDANCE REPORT ========================================");

            if (studentCount == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.Write("Student Name      ");

            // Print day numbers 1 to 30 as column headers
            for (int d = 1; d <= 30; d++)
            {
                if (d < 10)
                {
                    Console.Write(d + "  ");
                }
                else
                {
                    Console.Write(d + " ");
                }
            }
            Console.WriteLine();
            Console.WriteLine("============================================================================================================");

            // Print one row per student with P or A for each of the 30 days
            for (int i = 0; i < studentCount; i++)
            {
                if (names[i].Length <= 16)
                {
                    Console.Write(names[i]);
                    // Pad the student name with spaces to keep columns aligned
                    for (int s = names[i].Length; s < 18; s++)
                    {
                        Console.Write(" ");
                    }
                }
                else
                {
                    // Print the first 15 characters if the name is longer than 16
                    for (int c = 0; c < 15; c++)
                    {
                        Console.Write(names[i][c]);
                    }
                    Console.Write(".. ");
                }

                // Print P for present or A for absent for each day
                for (int d = 0; d < 30; d++)
                {
                    if (attendance[i, d] == true)
                    {
                        Console.Write("P  ");
                    }
                    else
                    {
                        Console.Write("A  ");
                    }
                }

                Console.WriteLine();
            }
        }

        // Saves student count, names, and 30-day attendance records to attendance.txt
        static void SaveData()
        {
            string[] lines = new string[1 + studentCount * 31];
            lines[0] = studentCount.ToString();
            int index = 1;

            // Store each student's name followed by 30 lines of 1 or 0
            for (int i = 0; i < studentCount; i++)
            {
                lines[index] = names[i];
                index++;

                // Write 1 for present and 0 for absent for each day
                for (int d = 0; d < 30; d++)
                {
                    if (attendance[i, d] == true)
                    {
                        lines[index] = "1";
                    }
                    else
                    {
                        lines[index] = "0";
                    }
                    index++;
                }
            }

            File.WriteAllLines("attendance.txt", lines);
            Console.WriteLine("Data saved to attendance.txt successfully.");
        }

        // Loads student count, names, and 30-day attendance records from attendance.txt
        static void LoadData()
        {
            if (File.Exists("attendance.txt") == false)
            {
                Console.WriteLine("File attendance.txt does not exist.");
                return;
            }

            string[] lines = File.ReadAllLines("attendance.txt");
            if (lines.Length == 0)
            {
                Console.WriteLine("File attendance.txt is empty.");
                return;
            }

            int count = Convert.ToInt32(lines[0]);
            if (count < 0 || count > 40 || lines.Length < 1 + count * 31)
            {
                Console.WriteLine("File format is invalid.");
                return;
            }

            studentCount = count;
            int index = 1;

            // Read each student's name and 30 days of attendance from the file lines
            for (int i = 0; i < studentCount; i++)
            {
                names[i] = lines[index];
                index++;

                // Read 1 as present (true) and 0 as absent (false) for each day
                for (int d = 0; d < 30; d++)
                {
                    int val = Convert.ToInt32(lines[index]);
                    if (val == 1)
                    {
                        attendance[i, d] = true;
                    }
                    else
                    {
                        attendance[i, d] = false;
                    }
                    index++;
                }
            }

            Console.WriteLine("Loaded " + studentCount + " student(s) from attendance.txt.");
        }
    }
}
