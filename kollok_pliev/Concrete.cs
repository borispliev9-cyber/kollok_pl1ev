using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kollok_pliev
{
    public static class Concrete
    {
        private static readonly List<Car> cars = new List<Car>();
        public static void AddCar(Car car) => cars.Add(car);
        public static void AddCar(string name, BodyType bodyType, int power, int maxSpeed)
            => cars.Add(new Car(name, bodyType, power, maxSpeed));
        public static List<Car> GetAllCars() => cars;
        public static void CreateCars()
        {
            AddCar("Audi", BodyType.Sedan, 180, 180);
            AddCar("Kia", BodyType.Sedan, 180, 180);
            AddCar("Toyota", BodyType.Sedan, 200, 200);
            AddCar("BMW", BodyType.SUV, 250, 250);
            AddCar("Mazda", BodyType.SUV, 250, 250);
        }
        public static void AddCars()
        {
            AddCar("Mercedes", BodyType.SUV, 300, 300);
            AddCar("Volvo", BodyType.SUV, 300, 300);
        }
        public static void WriteAllCars()
        {
            foreach (var car in cars)
                Console.WriteLine(car);
        }
        public static void WriteCars(IEnumerable<Car> list)
        {
            foreach (var car in list)
                Console.WriteLine(car);
        }
    }
}
