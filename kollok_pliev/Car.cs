using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kollok_pliev
{
    public class Car : IComparable<Car>
    {
        public string Name { get; set; }
        public BodyType BodyType { get; set; }
        public int Power { get; set; }
        public int MaxSpeed { get; set; }

        public Car(string name, BodyType bodyType, int power, int maxSpeed)
        {
            Name = name;
            BodyType = bodyType;
            Power = power;
            MaxSpeed = maxSpeed;
        }

        public override string ToString()
            => $"{Name}, {BodyType}, мощность: {Power} л.с., скорость: {MaxSpeed} км/ч.";


        public int CompareTo(Car other)
        {
            if (other is null) return 1;

            int byPower = Power.CompareTo(other.Power);
            if (byPower != 0) return byPower;

            return MaxSpeed.CompareTo(other.MaxSpeed);
        }
    }
}
