using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kollok_pliev
{
    public static class CarSorter
    {
        public static void CarSort()
        {
            var list = Concrete.GetAllCars();
            list.Sort();
            Console.WriteLine("=== Сортировка по мощности (IComparable) ===");
            Concrete.WriteCars(list);
            list.Sort(new CarBySpeedComparer());
            Console.WriteLine("\n=== Сортировка по скорости (IComparer) ===");
            Concrete.WriteCars(list);
            list.Sort(new CarByNameComparer());
            Console.WriteLine("\n=== Сортировка по названию (IComparer) ===");
            Concrete.WriteCars(list);
            list.Sort((a, b) => a.Power.CompareTo(b.Power));
            Console.WriteLine("\n=== Сортировка по мощности (лямбда) ===");
            Concrete.WriteCars(list);
            var linqSorted = list.OrderByDescending(c => c.MaxSpeed).ToList();
            Console.WriteLine("\n=== Сортировка по скорости по убыванию (LINQ) ===");
            Concrete.WriteCars(linqSorted);
            list.Sort(new CarByPowerDescComparer());
            Console.WriteLine("\n=== Сортировка по мощности по убыванию (IComparer) ===");
            Concrete.WriteCars(list);
        }
    }
}
