namespace teamuppgift10sep
{
    internal class Program
    {   
        //metod som kollar om ett tal är jämt
        public static bool IsEven(int number)
        {
            return number % 2 == 0;
        }
        static void Main(string[] args)
        {
            int input;
            Console.WriteLine("Skriv ett heltal (O för att avsluta)");
            //loopar tills användaren skriver 0
            do
            {
                Console.WriteLine("Tal: ");
                input = int.Parse(Console.ReadLine());

                if (input == 0)
                {
                    Console.WriteLine("Programmet avslutas.");
                    break;
                }
                if (IsEven(input))
                {
                    Console.WriteLine($"{input} är ett jämt tal.");
                }
                else
                {
                    Console.WriteLine($"{input} är ett udda tal.");
                }

            } while (true); 

        }
    }
}
