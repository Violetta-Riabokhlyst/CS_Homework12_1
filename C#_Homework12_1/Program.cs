namespace C__Homework12_1
{
    internal class Program
    {
        static bool isPrime(int n)
        {
            if (n < 2) return false;

            for (int i = 2; i < n; i++)
            {
                if (n % i == 0)
                    return false;
            }

            return true;
        }

        static bool isFibonacci(int n)
        {
            int a = 0;
            int b = 1;

            while (b < n)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }

            return b == n || n == 0;
        }
        static void Main(string[] args)
        {
            Random rnd = new Random();

            string primes = "";
            string fib = "";

            int primeCount = 0;
            int fibCount = 0;

            for (int i = 0; i < 100; i++)
            {
                int num = rnd.Next(1, 100);

                if (isPrime(num))
                {
                    primes += num + "\n";
                    primeCount++;
                }

                if (isFibonacci(num))
                {
                    fib += num + "\n";
                    fibCount++;
                }
            }

            File.WriteAllText("primes.txt", primes);
            File.WriteAllText("fibonacci.txt", fib);

            Console.WriteLine("Prime numbers: " + primeCount);
            Console.WriteLine("Fibonacci numbers: " + fibCount);
        }
    }
}
