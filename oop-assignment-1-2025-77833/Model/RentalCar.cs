using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace oop_assignment_1_2025_77833.Model
{
    public class RentalCar
    {
        public string manufacturer {  get; set; } string Empty;
        public string model {  get; set; } 
        public string bodyType { get; set; }
        public string registrationNumber { get; set; }

        public double price { get; set; } = 0.0;

        public bool borrowed { get; set; } = false;

        public RentalCar()
        {
            Console.WriteLine("RentalCar instance created.");
        }

        public RentalCar(string manufacturer, string model, string bodyType, string registrationNumber, double price)
        {
            if (string.IsNullOrWhiteSpace(manufacturer))
            {
                throw new ArgumentNullException("Manufacturer cannot be null or empty.", nameof(manufacturer));
            }
            if (string.IsNullOrWhiteSpace(model)) 
            { 
                throw new ArgumentNullException("Model cannot be null or empty.", nameof(model)); 
            }
            if (string.IsNullOrWhiteSpace(bodyType))
            {
                throw new ArgumentNullException("BodyType cannot be null or empty", nameof(bodyType));
            }
            if (string.IsNullOrWhiteSpace(registrationNumber))
            {
                throw new ArgumentNullException("RegistrationNumber cannot be null or empty", nameof(registrationNumber));
            }

            Manufacturer = manufacturer;
            Model = model;
            BodyType = bodyType;
            RegistrationNumber = registrationNumber;
            Price = price;
        }
        public void Borrow()
        {
            Console.WriteLine("RentalCar Display Called");
            Console.WriteLine(new string('*', 40));
            Console.WriteLine($"Manufacturer: {Manufacturer}, Model: {Model}, Body Type: {BodyType}, Registration Number: {registrationNumber}, Borrowed: {Borrowed}");
        }


    }
}
