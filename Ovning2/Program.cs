using System.Text;

namespace Ovning2
{
    internal class Program
    {
        private static uint ReadPositiveInteger(string question, string errorMessage)
        {
            while (true)
            {
                Console.Write(question);
                if (uint.TryParse(Console.ReadLine(), out uint value))
                    return value;
                Console.WriteLine(errorMessage);
            }
        }

        private static (string type, uint price) TicketInfo(uint age)
        {
            if (age < 5 || age > 100)
                return ("Gratis", 0);
            if (age < 20)
                return ("Ungdomspris", 80);
            if (age > 64)
                return ("Pensionärspris", 90);
            return ("Standardpris", 120);
        }

        private static void RunProgram()
        {
            bool running = true;
            while (running)
            {
                Console.Write("""
                    Välkommen till huvudmenyn
                    Menyval 1: Ungdom eller pensionär
                    Menyval 2: Biosällskap
                    Menyval 3: Upprepa tio gånger
                    Menyval 4: Det tredje ordet
                    Menyval 0: Avsluta

                    Ange sifferval: 
                    """);

                // Vid null så hamnar vi i default case hos switch
                string? choice = Console.ReadLine();

                Console.WriteLine();
                switch (choice)
                {
                    case "0":
                        running = false;
                        break;

                    case "1":
                        uint age = ReadPositiveInteger("Ange ålder: ", "Fel, ange ett heltal.");
                        var ticket = TicketInfo(age);
                        Console.WriteLine($"{ticket.type}: {ticket.price} kr.");
                        break;

                    case "2":
                        uint personCount = ReadPositiveInteger("Antal personer: ", "Fel, ange ett heltal.");
                        uint totalCost = 0;
                        for (int i = 1; i <= personCount; i++)
                        {
                            uint personAge = ReadPositiveInteger($"Ange ålder för person {i}: ", "Fel, ange ett heltal.");
                            ticket = TicketInfo(personAge);
                            totalCost += ticket.price;
                        }
                        Console.WriteLine($"För sällskapet på {personCount} personer blir kostnaden {totalCost} kr.");
                        break;

                    case "3":
                        Console.Write("Ange en text: ");
                        string? text = Console.ReadLine();
                        var result = new StringBuilder();

                        // Exempel på output: 1. Input, 2. Input, 3. Input osv.
                        for (int i = 1; i <= 10; i++)
                        {
                            result.Append($"{i}. {text}");
                            if (i < 10) result.Append(", ");
                        }
                        Console.WriteLine(result);

                        break;

                    case "4":
                        Console.Write("Ange minst tre ord: ");
                        var words = Console.ReadLine();

                        // Om words är null så orsakar split ett NullReferenceException
                        if (words == null)
                        {
                            Console.WriteLine("Felaktig input (null)");
                            break;
                        }

                        string[] parts = words.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length < 3)
                        {
                            Console.WriteLine("Du måste ange minst 3 ord.");
                        }
                        else
                        {
                            string third = parts[2];
                            Console.WriteLine($"Det tredje ordet är: {third}");
                        }
                        break;

                    default:
                        Console.WriteLine("Felaktig input");
                        break;
                }
                Console.WriteLine();
            }
        }

        private static void Main(string[] args)
        {
            RunProgram();
        }
    }
}