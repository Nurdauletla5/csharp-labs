using System;
using System.Text;

struct Aeroflot
{
    public string Destination; // баратын пункті
    public int FlightNumber;   // рейс нөмірі
    public string PlaneType;   // ұшақ типі
}

class Program
{
    static void PrintTable(Aeroflot[] flights)
    {
        Console.WriteLine("| " + "Пункт".PadRight(20) + " | " + "Рейс №".PadRight(8) + " | " + "Ұшақ типі".PadRight(15) + " |");
        Console.WriteLine(new string('-', 54));
        for (int i = 0; i < flights.Length; i++)
        {
            Console.WriteLine("| " + flights[i].Destination.PadRight(20) + " | "
                + flights[i].FlightNumber.ToString().PadRight(8) + " | "
                + flights[i].PlaneType.PadRight(15) + " |");
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Aeroflot[] flights = new Aeroflot[5];

        for (int i = 0; i < flights.Length; i++)
        {
            Console.WriteLine($"--- {i + 1}-рейс ---");

            Console.Write("Баратын пункті: ");
            flights[i].Destination = Console.ReadLine();

            if (i == 0)
            {
                // жеке жазба: 100 + тізімдегі нөмір (15)
                flights[i].FlightNumber = 115;
                Console.WriteLine("Рейс нөмірі: 115 (100 + 15)");
            }
            else
            {
                int number;
                Console.Write("Рейс нөмірі: ");
                while (!int.TryParse(Console.ReadLine(), out number))
                    Console.Write("Сан енгізіңіз: ");
                flights[i].FlightNumber = number;
            }

            Console.Write("Ұшақ типі: ");
            flights[i].PlaneType = Console.ReadLine();
        }

        Console.WriteLine();
        Console.WriteLine("Енгізілген тізім:");
        PrintTable(flights);

        // Көпіршікті сұрыптау: баратын пункті бойынша өсу ретімен
        for (int i = 0; i < flights.Length - 1; i++)
        {
            for (int j = 0; j < flights.Length - 1 - i; j++)
            {
                if (string.Compare(flights[j].Destination, flights[j + 1].Destination, StringComparison.OrdinalIgnoreCase) > 0)
                {
                    Aeroflot temp = flights[j];
                    flights[j] = flights[j + 1];
                    flights[j + 1] = temp;
                }
            }
        }

        Console.WriteLine();
        Console.WriteLine("Сұрыпталған тізім (пункт бойынша):");
        PrintTable(flights);

                Console.WriteLine();
        Console.Write("Іздейтін баратын пунктті енгізіңіз: ");
        string query = (Console.ReadLine() ?? "").Trim();

        bool found = false;
        for (int i = 0; i < flights.Length; i++)
        {
            if (string.Equals(flights[i].Destination.Trim(), query, StringComparison.OrdinalIgnoreCase))
            {
                if (!found)
                {
                    Console.WriteLine("Табылған рейстер:");
                    found = true;
                }
                Console.WriteLine($"Рейс №{flights[i].FlightNumber}, ұшақ типі: {flights[i].PlaneType}");
            }
        }

        if (!found)
        {
            Console.WriteLine("табылмады");
        }
    }
}
