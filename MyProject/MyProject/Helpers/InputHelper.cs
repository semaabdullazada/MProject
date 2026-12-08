namespace ShopApplication.Helpers
{
    public static class InputHelper
    {
        public static string ReadString(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string value = Console.ReadLine() ?? "";
                if (value.Trim().ToLower() == "q")
                {
                    throw new OperationCanceledException();
                }

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }

                Console.WriteLine("Input cannot be empty");
            }

        }

        public static int ReadInt(string message, int min = 1)
        {
            while (true)
            {
                Console.WriteLine(message);

                if (int.TryParse(Console.ReadLine(), out int value)
                    && value >= min)
                {
                    return value;
                }

                Console.WriteLine("Invalid number. Try again.");
            }
        }

        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.WriteLine(message);

                if (decimal.TryParse(Console.ReadLine(), out decimal value)
                    && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Invalid price. Try again.");
            }
        }
    }
}