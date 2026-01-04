namespace CsharpTask6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a positive number");
            int N = int.Parse(Console.ReadLine());

            //call the method
            FindPrimesUpToN(N);
        }

         static void FindPrimesUpToN(int N) 
      
         {

            for (int number = 2; number <= N; number++)

            {
                bool isprime = true;

                for (int i = 2; i < number; i++)
                {

                    if (number % i == 0)

                    {
                        isprime = false;
                        break;
                    }

                }
                if (isprime)
                {
                    Console.WriteLine(number+ " ");

                }
            }








        }
    }
}
