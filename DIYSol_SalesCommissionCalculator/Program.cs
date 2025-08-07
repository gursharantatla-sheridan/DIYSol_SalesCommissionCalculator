namespace DIYSol_SalesCommissionCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double salesTotal = 0;

            do
            {
                // display items and price
                Console.WriteLine("\nItem\tPrice");
                Console.WriteLine("1\t239.99");
                Console.WriteLine("2\t129.75");
                Console.WriteLine("3\t99.95");
                Console.WriteLine("4\t350.89");

                Console.Write("\nEnter Item number (-1 to exit): ");
                int item = Convert.ToInt32(Console.ReadLine());

                // exit loop if -1 entered
                if (item == -1)
                    break;

                // find item price and add it to total sales
                switch (item)
                {
                    case 1:
                        salesTotal += 239.99;
                        break;

                    case 2:
                        salesTotal += 129.75;
                        break;

                    case 3:
                        salesTotal += 99.95;
                        break;

                    case 4:
                        salesTotal += 350.89;
                        break;

                    default:
                        Console.WriteLine("\nInvalid input. Please try again");
                        break;
                }

                Console.WriteLine("\nTotal Sales = " + salesTotal.ToString("C"));
            } while (true);

            // commission is 9% of total sales
            double commission = salesTotal * 0.09;

            // earnings is $200 plus commission
            double earnings = commission + 200;

            // display output
            Console.WriteLine("\nTotal Sales = " + salesTotal.ToString("C"));
            Console.WriteLine("\nCommission = " + commission.ToString("C"));
            Console.WriteLine("Earnings = " + earnings.ToString("C"));
        }
    }
}
