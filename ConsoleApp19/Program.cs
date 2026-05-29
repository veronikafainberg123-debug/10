using System;

class Program

{
    public static class Task
    {
        // 1
        public static double Task1(double a, double b)
        {
            return a + b;
        }

        // 2
        public static double Task2(double a, double b)
        {
            return a - b;
        }

        // 3
        public static double Task3(double a, double b)
        {
            return a * b;
        }

        // 4
        public static double Task4(double a, double b)
        {
            return a / b;
        }

        // 5
        public static double Task5(double number)
        {
            return number * number;
        }

        // 6
        public static double Task6(double number)
        {
            return number * number * number;
        }

        // 7
        public static bool Task7(int number)
        {
            return number % 2 == 0;
        }

        // 8
        public static bool Task8(int number)
        {
            return number % 2 != 0;
        }

        // 9
        public static double Task9(double a, double b)
        {
            return a > b ? a : b;
        }

        // 10
        public static double Task10(double a, double b)
        {
            return a < b ? a : b;
        }

        // 11
        public static double Task11(double number)
        {
            return number < 0 ? -number : number;
        }

        // 12
        public static double Task12(double radius)
        {
            return Math.PI * radius * radius;
        }

        // 13
        public static bool Task13(int number)
        {
            if (number <= 1) return false;
            for (int i = 2; i * i <= number; i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        // 14
        public static double Task14(double width, double height)
        {
            return 2 * (width + height);
        }

        // 15
        public static double Task15(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        // 16
        public static double Task16(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        // 17
        public static double Task17(double a, double b)
        {
            return (a + b) / 2;
        }

        // 18
        public static int Task18(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // 19
        public static int Task19(int a, int b)
        {
            if (a == 0 || b == 0) return 0;
            return Math.Abs(a * b) / Task18(a, b);
        }

        // 20
        public static bool Task20(double number, double min, double max)
        {
            return number >= min && number <= max;
        }
    }
}