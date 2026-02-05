using System;

namespace Week4ChallengeLabs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1.

            Console.WriteLine("Is 7201432 contain 3? -> " + IsContainThree(7201432));
            Console.WriteLine("Is 87501 contain 3? -> " + IsContainThree(87501));

            // 2.

            Console.WriteLine("Result of DivisibleBy2Or3 -> " + DivisibleBy2Or3(15, 30));
            Console.WriteLine("Result of DivisibleBy2Or3 -> " + DivisibleBy2Or3(2, 90));
            Console.WriteLine("Result of DivisibleBy2Or3 -> " + DivisibleBy2Or3(7, 12));

            // 3.

            char[] arr = { 'h', 'e', 'l', 'l', 'o' };
            ReverseString(arr);

            Console.WriteLine("Result of reverse ['h', 'e', 'l', 'l', 'o'] -> ");

            foreach (char c in arr)
                Console.Write($"'{c}'");

            arr = [ 'H', 'a', 'n', 'n', 'a', 'h' ];
            ReverseString(arr);

            Console.WriteLine("\nResult of reverse [ 'H', 'a', 'n', 'n', 'a', 'h' ] -> ");
            foreach (char c in arr)
                Console.Write($"'{c}'");
        }

        public static bool IsContainThree(int num)
        {
            if(num == 0) return false;

            if (num % 10 == 3) return true;

            return IsContainThree(num / 10);
        }

        public static int DivisibleBy2Or3(int num1, int num2)
        {
            if ((num1 % 2 == 0 || num1 % 3 == 0) && (num2 % 2 == 0 || num2 % 3 == 0)) return num1 * num2;
            else return num1 + num2;
        }

        public static void ReverseString(char[] arr)
        {
            char temp;

            for (int i = 0; i < arr.Length / 2; i++)
            {
                temp = arr[i];
                arr[i] = arr[arr.Length - 1 - i];
                arr[arr.Length - 1 - i] = temp;
            }
        }
    }
}
