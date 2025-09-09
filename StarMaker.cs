public class StarMaker
{
    public static void PrintStar(int n)
    {
        if (n % 2 == 0) //Even number of rows
        {
            for (int j = 0; j < n; j++)
            {
                if (j < n / 2)
                {
                    int spaces = n / 2 - j - 1;
                    int stars = 2 * j + 1;
                    Console.WriteLine(new string(' ', spaces) + new string('*', stars));
                }
                else if (j == n / 2)
                {
                    int spaces = 0;
                    int stars = 2 * j - 1;
                    Console.WriteLine(new string(' ', spaces) + new string('*', stars));
                }
                else
                {
                    int spaces = j - n / 2;
                    int stars = 2 * (n - j - 1) + 1;
                    Console.WriteLine(new string(' ', spaces) + new string('*', stars));
                }
            }
        }

        else //Odd number of rows
        {
            for (int i = 0; i < n; i++)
            {
                if (i <= n / 2)
                {
                    int spaces = n / 2 - i;
                    int stars = 2 * i + 1;
                    Console.WriteLine(new string(' ', spaces) + new string('*', stars));
                }
                else
                {
                    int spaces = i - n / 2;
                    int stars = 2 * (n - i - 1) + 1;
                    Console.WriteLine(new string(' ', spaces) + new string('*', stars));
                }
            }
        }
    }
}