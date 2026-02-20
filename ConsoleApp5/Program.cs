using System;

/////////////////////////////
// Q1 Part 1: Enums (Day of the Week)
/////////////////////////////

namespace Enums
{
    enum DayOfWeek
    {
        Saturday,
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a day number (0-6): ");
            int number = int.Parse(Console.ReadLine());

            DayOfWeek day = (DayOfWeek)number;
            Console.WriteLine($"Day: {day}");

            switch (day)
            {
                case DayOfWeek.Saturday:
                case DayOfWeek.Sunday:
                    Console.WriteLine("It's the Weekend");
                    break;
                default:
                    Console.WriteLine("It's a Workday");
                    break;
            }

            // Q2 Part 2: Arrays

            Console.Write("Enter the size of the array: ");
            int size = int.Parse(Console.ReadLine());
            int[] numbers = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            int sum = 0;
            int max = numbers[0];
            int min = numbers[0];

            for (int i = 0; i < size; i++)
            {
                sum += numbers[i];
                if (numbers[i] > max) max = numbers[i];
                if (numbers[i] < min) min = numbers[i];
            }

            double average = (double)sum / size;

            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Average: {average}");
            Console.WriteLine($"Maximum: {max}");
            Console.WriteLine($"Minimum: {min}");

            Console.Write("Array in reverse: ");
            for (int i = size - 1; i >= 0; i--)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();

            // Q3 Part 2: Student Grades Matrix

            int[,] grades = new int[3, 4];

            for (int student = 0; student < 3; student++)
            {
                Console.WriteLine($"Enter grades for Student {student + 1}:");
                for (int subject = 0; subject < 4; subject++)
                {
                    Console.Write($"Grade {subject + 1}: ");
                    grades[student, subject] = int.Parse(Console.ReadLine());
                }
            }

            double totalSum = 0;

            for (int student = 0; student < 3; student++)
            {
                int studentSum = 0;
                for (int subject = 0; subject < 4; subject++)
                {
                    studentSum += grades[student, subject];
                }
                double avg = (double)studentSum / 4;
                totalSum += studentSum;
                Console.WriteLine($"Student {student + 1} average: {avg}");
            }

            double classAverage = totalSum / (3 * 4);
            Console.WriteLine($"Class average: {classAverage}");

            // Part 3: Functions (Methods)

            static double Add(double a, double b) => a + b;
            static double Subtract(double a, double b) => a - b;
            static double Multiply(double a, double b) => a * b;
            static double Divide(double a, double b)
            {
                if (b == 0)
                {
                    Console.WriteLine("Cannot divide by zero!");
                    return 0;
                }
                return a / b;
            }

            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());
            Console.Write("Enter operation (+, -, *, /): ");
            string op = Console.ReadLine();

            double result = 0;
            switch (op)
            {
                case "+": result = Add(num1, num2); break;
                case "-": result = Subtract(num1, num2); break;
                case "*": result = Multiply(num1, num2); break;
                case "/": result = Divide(num1, num2); break;
                default: Console.WriteLine("Invalid operation!"); break;
            }
            Console.WriteLine($"Result: {result}");

            static void CalculateCircle(double radius, out double area, out double circumference)
            {
                area = Math.PI * radius * radius;
                circumference = 2 * Math.PI * radius;
            }

            Console.Write("Enter radius: ");
            double r = double.Parse(Console.ReadLine());
            CalculateCircle(r, out double circleArea, out double circleCircumference);
            Console.WriteLine($"Area: {circleArea}, Circumference: {circleCircumference}");

            // Mini Student Grade Manager

            enum Grade { A, B, C, D, F }

        static Grade ToGrade(int score)
        {
            if (score >= 90) return Grade.A;
            if (score >= 80) return Grade.B;
            if (score >= 70) return Grade.C;
            if (score >= 60) return Grade.D;
            return Grade.F;
        }

        static double CalculateAverage(int[] scores)
        {
            int sum = 0;
            foreach (int s in scores) sum += s;
            return (double)sum / scores.Length;
        }

        static void GetMinMax(int[] scores, out int min, out int max)
        {
            min = scores[0];
            max = scores[0];
            foreach (int s in scores)
            {
                if (s < min) min = s;
                if (s > max) max = s;
            }
        }

        int[] scores = new int[5];
            for (int i = 0; i< 5; i++)
            {
                Console.Write($"Enter score for Student {i + 1}: ");
                scores[i] = int.Parse(Console.ReadLine());
    }

            for (int i = 0; i< 5; i++)
            {
                Console.WriteLine($"Student {i + 1}: Score = {scores[i]}, Grade = {ToGrade(scores[i])}");
            }

double avgScore = CalculateAverage(scores);
GetMinMax(scores, out int minScore, out int maxScore);

Console.WriteLine($"Class Average: {avgScore}");
Console.WriteLine($"Minimum Score: {minScore}");
Console.WriteLine($"Maximum Score: {maxScore}");
        }
    }
}
