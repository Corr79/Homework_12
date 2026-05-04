
//**************************************************************
// Author: Chad Orr
// Date: 5-4-2026
// Description: Homework 12
// Student Grade Calculator
//**************************************************************

using System;
using System.Collections.Generic;

public class GradeCalculator
{
    // class properties StudentName is a string and Grades is an array of int
    public string StudentName { get; set; }
    public int[] Grades { get; set; }

    // in Main name and grades get assigned
    public GradeCalculator(string name, int[] grades)
    {
        StudentName = name;
        Grades = grades;
    }

    // method uses foreach loop to add up total of all grades then returns 
    // that total divided by the lenght of Grades array
    public double CalculateAverage()
    {
        int sum = 0;
        
        foreach (int grade in Grades)
        {
            sum += grade;
        }
        // returns the average
        return (double)sum / Grades.Length;
    }

    // method gets letter grade for the avarage studne grade from CalculateAverage()
    public string GetLetterGrade()
    {
        double avg = CalculateAverage();

        if (avg >= 90)
            return "A";
        else if (avg >= 80)
            return "B";
        else if (avg >= 70)
            return "C";
        else if (avg >= 60)
            return "D";
        else
            return "F";
    }

    // method uses foreach loop to find highes grade
    // example: 85 is higher than 0 so 85 becomes highest, then it looks at 90 and 
    // 90 is higher than 85 so 90 becomes highest, continues until end of array
    public int GetHighestGrade()
    {
        int highest = Grades[0];

        foreach (int grade in Grades)
        {
            if (grade > highest)
                highest = grade;
        }
        return highest;

    }

    // acts just like GetHighestGrade() but for lowest number
    public int GetLowestGrade()
    {
        int lowest = Grades[0];

        foreach(int grade in Grades)
        {
            if (grade < lowest)
                lowest = grade;
        }
        return lowest;
    }

    // display the report
    public void DisplayGradeReport()
    {
        Console.WriteLine("\n===== GRADE REPORT =====\n");
        Console.WriteLine($"Student: {StudentName}\n");
        Console.Write("All Grades: ");
        foreach(int grade in Grades)
        {
            Console.Write(grade + " ");
        }

        Console.WriteLine("\n");
        Console.WriteLine($"Average Grade: {CalculateAverage():F2}");
        Console.WriteLine($"Letter Grade: {GetLetterGrade()}");
        Console.WriteLine($"Highest Grade: {GetHighestGrade()}");
        Console.WriteLine($"Lowest Grade: {GetLowestGrade()}");
    }

    // Bonus challange
    public bool IsPassingGrade()
    {
        return CalculateAverage() >= 70;
    }


}


class Program
{
    static void Main()
    {
        int[] grades = { 85, 90, 78, 92, 88, 76, 95 };

        // student object from GradeCalculator class, John Smith is name
        // and the grades array from above for grades
        GradeCalculator student = new GradeCalculator("John Smith", grades);

        // run DisplayGradeReport()
        student.DisplayGradeReport();

        // for aditional statistice part, use Calculate Average()
        // start a counter at 0 for above and below
        // then a foreach loop to add to counters
        double avg = student.CalculateAverage();
        int above = 0;
        int below = 0;

        foreach (int grade in student.Grades)
        {
            if (grade > avg)
                above++;
            else if (grade < avg)
                below++;
        }

        // this will get the difference between highest and lowest grades
        int range = student.GetHighestGrade() - student.GetLowestGrade();

        // display aditional stats
        Console.WriteLine("\nStatistics:");
        Console.WriteLine($"Grades Above Average: {above}");
        Console.WriteLine($"Grades Below Average: {below}");
        Console.WriteLine($"Grade Range: {range} points");



        // second student for testing code
        int[] grades2 = { 45, 70, 60, 12, 67 };

        GradeCalculator student2 = new GradeCalculator("Larry Appleton", grades2);

        student2.DisplayGradeReport();

        // for aditional statistice part, use Calculate Average()
        // start a counter at 0 for above and below
        // then a foreach loop to add to counters
        double avg2 = student2.CalculateAverage();
        int above2 = 0;
        int below2 = 0;

        foreach (int grade in student2.Grades)
        {
            if (grade > avg2)
                above2++;
            else if (grade < avg2)
                below2++;
        }

        // this will get the difference between highest and lowest grades
        int range2 = student2.GetHighestGrade() - student2.GetLowestGrade();

        // display aditional stats
        Console.WriteLine("\nStatistics:");
        Console.WriteLine($"Grades Above Average: {above2}");
        Console.WriteLine($"Grades Below Average: {below2}");
        Console.WriteLine($"Grade Range: {range2} points");


        // Bonus challange, allow user entry
        // make a list for students
        List<GradeCalculator> students = new List<GradeCalculator>();

        while (true)
        {
            Console.Write("\nEnter new student name (enter q to quit): ");
            string newStudent = Console.ReadLine();

            if (newStudent.ToLower() == "q")
                break;

            // make a list for grades
            List<int> gradeList = new List<int>();

            while (true)
            {
                Console.Write("Enter a grade (enter q to finish): ");
                string newGrade = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(newGrade))
                {
                    Console.WriteLine("Input can't be empty");
                    continue;
                }

                if (newGrade.ToLower() == "q")
                    break;

                if (int.TryParse(newGrade, out int grade))
                {
                    if (grade >= 0 && grade <= 100)
                    {
                        gradeList.Add(grade);
                    }
                    else
                    {
                        Console.WriteLine("Grade must be between 0 and 100.");
                    }
                }

                else
                {
                    Console.WriteLine("Please enter a valid number.");
                }
      
            }
            // if user enter a name but no grades then dont add student
            if (gradeList.Count == 0)
            {
                Console.WriteLine("No grades were entered. Student not added. \n");
                continue;
            }

            // the gradeList list has to be an array to work with the GradeCalculator class
            int[] gradesArray = gradeList.ToArray();

            // create a new student object from GradeCalculator class
            GradeCalculator newStudentObj = new GradeCalculator(newStudent, gradesArray);

            students.Add(newStudentObj);
            Console.WriteLine("Student added!\n");
                
        }

        foreach (GradeCalculator s in students)
        {
            s.DisplayGradeReport();
        }
         
    }
}


