using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_assignment_1_2025_77833.Model
{
    public static class RentalCarDriver
    {
        public static void Run()
        {
            RentalCar rentalCar = new RentalCar("Toyota", "Civic", "HatchBack", "5544", 25.765);
            rentalCar.Display();

            rentalCar.Borrow();

            rentalCar.Display();

            rentalCar.Borrow();

            rentalCar.ReturnItem();

            rentalCar.Display();

            Console.WriteLine($"Rental Car is borrowed: {rentalCar.isBorrowed()}");
            Console.WriteLine($"Rental Car is not borrowed: {rentalCar.isBorrowed()}");

            if (!rentalCar.isBorrowed())
            {
                rentalCar.Borrow();
            }

            try
            {
                RentalCar rentalCar = new RentalCar("", "", 3893);
                rentalItem.Display();
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Error creating RentalCar: {ex.Message}");

            }
            finally
            {
                Console.WriteLine("RentalCarDriver Run method completed.");
            }
        }
    }
}

