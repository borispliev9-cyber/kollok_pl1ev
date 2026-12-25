using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kollok_pliev
{
    internal static class Program
    {
        private static void Main()
        {
            Concrete.CreateCars();
            Console.WriteLine("=== Все автомобили (базовый набор) ===");
            Concrete.WriteAllCars();
            Concrete.AddCars();
            Console.WriteLine("\n=== Все автомобили (после добавления) ===");
            Concrete.WriteAllCars();
            var trucks = new List<Car>
                {
                    new Car("Mercedes", BodyType.Truck, 150, 100),
                    new Car("Volvo",    BodyType.Truck, 150, 100),
                    new Car("MAN",      BodyType.Truck, 200, 150)
                };
            Console.WriteLine("\n=== Грузовые автомобили ===");
            Concrete.WriteCars(trucks);
            Console.WriteLine("\n=== Подзадача 3: сортировка ===");
            CarSorter.CarSort();
        }
    }
}
