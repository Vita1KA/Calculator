namespace CalculatorApp
{
    internal class Program
    {
        static void Main()
        {
            var calculator = new Calculator();
            Console.WriteLine("<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<MegaCalculator3000>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
            Console.WriteLine("Press any key to exit...");
            Console.WriteLine("-----------------------------------");
            while (true)
            {
                Console.Write("Enter expression: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    break;

                try
                {
                    double result = calculator.Calculate(input);
                    Console.WriteLine($"Result: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine();
            }
        }
    }
}
