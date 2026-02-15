namespace assignment_04_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q-03
            //Console.WriteLine(calc(12,3,9,4));
            #endregion

            #region Q-04
            //int number;

            //Console.Write("Enter a number: ");
            //number = int.Parse(Console.ReadLine());

            //int result = SumOfDigits(number);

            //Console.WriteLine("The sum of the digits of the number "
            //                  + number + " is: " + result);
            #endregion

            #region Q-05
            //Console.Write("enter number:");
            //int num= int.Parse( Console.ReadLine() );
            //Console.WriteLine(isprime(num));

            #endregion

            #region Q-06
            //int[] arr = { 1, 2, 3, 4, 5 };
            //int max =0,min = 0;
            //MinMaxArray(arr, ref max, ref min);
            //Console.WriteLine($"max:{max}");
            //Console.WriteLine($"min:{min}");
            #endregion

            #region Q-07
            //Console.Write("enter number:");
            // int num =int.Parse(Console.ReadLine());

            //int result=fact(num);
            //Console.WriteLine(result);
            #endregion

            #region Q-08
            //Console.Write("enter text:");
            //string text = Console.ReadLine();
            //Console.WriteLine(ChangeChar(text, 2, 'r')); 
            #endregion

        }

        static string calc(int a,int b,int c,int d)
        {
            int sum = a + b;
            int sub = c - d;
            return ($"sum:{sum},sub:{sub} ");
        }

        static int SumOfDigits(int num)
        {
            int sum = 0;

            while (num != 0)
            {
                int digit = num % 10;   // Get last digit
                sum += digit;          // Add digit to sum
                num = num / 10;        // Remove last digit
            }

            return sum;
        }

        static bool isprime(int num)
        {
            int count = 0;
            for (int i = 2; i < num; i++)
            {
                if(num % i == 0)
                {
                    count++;
                    return false;
                }
            }
            return true;
        }
        static void MinMaxArray(int[] arr,ref int max,ref int min)
        {
             max=arr[0];
             min=arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max) {
                    max = arr[i]; }
                if (arr[i] < min) min = arr[i]; 
            }


        }
        static int fact(int num)
        {
            int count = 1;
            for (int i = 1;i <= num; i++)
            {
                count *= i;
            }
            return count;
        }
        static string ChangeChar(string text, int index, char newChar)
        {
            char[] newtext=text.ToCharArray();
            newtext[index] = newChar;
            return new string(newtext);
        }
    }
}
