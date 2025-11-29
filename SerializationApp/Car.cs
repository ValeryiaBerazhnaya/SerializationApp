using System;
using System.Xml.Serialization;

namespace SerializationApp
{
    [Serializable]
    public class Car
    {
        [XmlAttribute("Model")]
        public string Model { get; set; }

        [XmlAttribute("Year")]
        public int Year { get; set; }

        [XmlElement("Color")]
        public string Color { get; set; }

        public Car() { }

        public Car(string model, int year, string color)
        {
            Model = model;
            Year = year;
            Color = color;
        }

        public override string ToString()
        {
            return $"Model: {Model}, Year: {Year}, Color: {Color}";
        }
    }
}
