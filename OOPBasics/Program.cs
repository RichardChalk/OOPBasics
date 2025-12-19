namespace OOPBasics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var richard = new Person
            {
                Name = "Richard",
                Age = 54,
                IsAdult = true,
                Address = new Address
                {
                    Street = "Storgatan",
                    StreetNumber = 138,
                    ZipCode = "12354",
                    City = "Stockholm",
                    Country = "Sweden"
                },
                Car = new Car
                {
                    Brand = "Ford",
                    Model = "Anglia",
                    Year = 1945,
                    Mileage = 43567,
                    Price = 100235.00m
                }
            };

            var linda = new Person
            {
                Name = "Linda",
                Age = 49,
                IsAdult = true,
                Address = richard.Address, // delar samma adress
                Car = richard.Car          // delar samma bil
            };

            richard.Spouse = linda;
            linda.Spouse = richard;

            var lucas = new Person
            {
                Name = "Lucas",
                Age = 10,
                IsAdult = false
            };

            PrintPerson("Person 1:", richard);
            PrintPerson("Person 2:", linda);
            PrintPerson("Person 3:", lucas);

        }

        static void PrintPerson(string title, Person person)
        {
            Console.WriteLine("==================================");
            Console.WriteLine(title);
            Console.WriteLine("----------------------------------");
            Console.WriteLine(person);
            Console.WriteLine();
        }
    }
}
