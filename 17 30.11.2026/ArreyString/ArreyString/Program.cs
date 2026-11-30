namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple");

            //ńäide 1
            var cities = Tuple.Create("Tallin", "Pariis", "Rooma", "London", "Helsingi");
            //Tuple all on viis erinvat väärtust ja sellepärast saab antud juhul 5 item-t sisestada
            Console.WriteLine("Euroopa linn: " + cities.Item5);
            Console.WriteLine("-------------------------------");

            //näide 2
            string[] city = { "Tallin", "Pariis", "Rooma", "London", "Helsingi" };
            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine("Euroopa linn: " + city[i]);
            }
            //for loopi abil kuvatakse kõik city muutuja all olevad
            //väärtused konsooli. Kui lisan [], siis see tähendab, et
            //muutuja on massiivne e array
            Console.WriteLine("-------------------------------");

            //naide 3
            Console.WriteLine("Euroopa linn " + city[4]);
            Console.WriteLine("-------------------------------");

            //näide 4
            Random number = new Random();
            int randomNumber = number.Next(0, 4);
            Console.WriteLine("Euroopa linn: " + city[randomNumber]);
        }
    }
}
