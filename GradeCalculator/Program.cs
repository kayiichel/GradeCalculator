using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter student's score: ");
            string input = Console.ReadLine();


            if (double.TryParse(input, out double score))
            {
                string grade = CalculateStudentGrade(score);
                Console.WriteLine($"The student's grade is: {grade}"); 
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }
 
        static string CalculateStudentGrade(double score)
        {
            if (score >= 90)
            {
                return "A";
            }
            else if (score >= 80)
            {
                return "B";
            }
            else if (score >= 70)
            {
                return "C";
            }
            else if (score >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }
    }
}
    

