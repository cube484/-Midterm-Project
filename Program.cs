

namespace program
{
    using static System.Console;
    using System;

    internal class Program
    {
        static void Main(string[] args)
        {
            WriteLine("Welcome to Reynolds Airline!");

            Write("Enter your name: ");
            string name = ReadLine() ?? "";

            Write("Enter your address: ");
            string address = ReadLine() ?? "";

            Write("Enter your travel date: ");
            string travelDate = ReadLine() ?? "";

            decimal bagTotal = CollectBags();
            decimal seatTotal = CollectSeats();

            // Calculate subtotal, 5% tax, and grand total.
            decimal subtotal = bagTotal + seatTotal;
            decimal tax = 0; // Calculate tax here.
            decimal grandTotal = subtotal + tax;

            WriteLine();
            WriteLine("********************************");
            WriteLine("    REYNOLDS AIRLINE RECEIPT");
            WriteLine("********************************");

            WriteLine("Name: " + name);
            WriteLine("Address: " + address);
            WriteLine("Travel Date: " + travelDate);

            WriteLine("Baggage Total: " + bagTotal.ToString("C2"));
            WriteLine("Seat Total: " + seatTotal.ToString("C2"));
            WriteLine("Subtotal: " + subtotal.ToString("C2"));
            WriteLine("Tax: " + tax.ToString("C2"));
            WriteLine("Grand Total: " + grandTotal.ToString("C2"));

            WriteLine("********************************");
            WriteLine("Thank you for choosing Reynolds Airline!");
        }

        // Collects baggage information.
        static decimal CollectBags()
        {
            decimal bagTotal = 0;

            Write("Do you have bags to check? (yes/no): ");
            string answer = ReadLine() ?? "";

            if (answer.ToLower() == "yes")
            {
                Write("How many bags? ");
                int bags = Convert.ToInt32(ReadLine());

                bagTotal = bags * 25m;
            }
            else
            {
                WriteLine("No checked bags.");
            }

            return bagTotal;
        }

        // Collects seat information.
        static decimal CollectSeats()
        {
            decimal seatTotal = 0;

            Write("Would you like to pay for seats? (yes/no): ");
            string answer = ReadLine() ?? "";

            if (answer.ToLower() == "yes")
            {
                Write("How many seats? ");
                int seats = Convert.ToInt32(ReadLine());

                // Calculate seatTotal at $30 per seat.
            }
            else
            {
                WriteLine("No paid seats.");
            }

            return seatTotal;
        }
    }
}
