namespace DictionaryCountryCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var countries = new Dictionary<string, string>()
            {
                //kaka muutujad on siin, esimene on Key ja teine on väärtus
                {"fi", "Finland"},
                {"se", "Sweden"},
                {"de", "Germany"},
                {"fr", "France"},
                {"es", "Spain"},
            };

            Console.WriteLine("sisesta riigikood");
            string code = Console.ReadLine();

            foreach (var coutry in countries)
            {
                if (coutry.Key == code)
                {
                    Console.WriteLine("Riik on: " + coutry.Value);
                }
                else
                {
                    Console.WriteLine("Sellist riiki ei ole");
                }
                Console.WriteLine("-------------------------");
                foreach (var country in countries)
                {
                    if (coutry.Key == code)
                    {
                        Console.WriteLine("Riik on: " + country.Value);
                    }
                }
            }
        }
    }
}
