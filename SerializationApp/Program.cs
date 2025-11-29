using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace SerializationApp
{
    class Program
    {
        private static readonly string XmlFilePath = Path.Combine(Environment.CurrentDirectory, "data.xml");
        private static List<Car> cars = new List<Car>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Create 10 objects and print them");
                Console.WriteLine("2. Serialize objects to XML file");
                Console.WriteLine("3. Read and print XML file content");
                Console.WriteLine("0. Exit");
                Console.Write("Choose menu option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateAndPrint();
                        break;
                    case "2":
                        SerializeToXml();
                        break;
                    case "3":
                        PrintXmlFileContents();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
        }

        private static void CreateAndPrint()
        {
            cars = GenerateSampleCars(10);
            Console.WriteLine("\nGenerated objects:");
            for (int i = 0; i < cars.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {cars[i]}");
            }
        }

        private static List<Car> GenerateSampleCars(int n)
        {
            var rnd = new Random();
            var models = new[] { "Toyota", "BMW", "Audi", "Honda", "Ford", "Kia", "Hyundai", "Mazda", "Mercedes", "Nissan" };
            var colors = new[] { "Red", "Blue", "Black", "White", "Silver", "Green" };
            var list = new List<Car>();

            for (int i = 0; i < n; i++)
            {
                var model = models[i % models.Length];
                var year = rnd.Next(2000, 2025);
                var color = colors[rnd.Next(colors.Length)];
                list.Add(new Car(model, year, color));
            }

            return list;
        }

        private static void SerializeToXml()
        {
            if (cars == null || cars.Count == 0)
            {
                Console.WriteLine("You must create objects first (option 1).");
                return;
            }

            try
            {
                var serializer = new XmlSerializer(typeof(List<Car>), new XmlRootAttribute("Cars"));
                using (var fs = new FileStream(XmlFilePath, FileMode.Create))
                {
                    serializer.Serialize(fs, cars);
                }

                Console.WriteLine($"Objects have been serialized to: {XmlFilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Serialization error: {ex.Message}");
            }
        }

        private static void PrintXmlFileContents()
        {
            if (!File.Exists(XmlFilePath))
            {
                Console.WriteLine("XML file not found. Serialize objects first (option 2).");
                return;
            }

            try
            {
                string content = File.ReadAllText(XmlFilePath);
                Console.WriteLine("\nXML File Content:");
                Console.WriteLine(new string('-', 40));
                Console.WriteLine(content);
                Console.WriteLine(new string('-', 40));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
            }
        }
    }
}
