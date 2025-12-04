using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _041225
{
    internal class Building
    {
        protected string name;
        protected int buildCost;
        protected int production;
        public Building(string Name, int BuildCost, int Production)
        {
            this.name = Name;
            this.buildCost = BuildCost;
            this.production = Production;
        }
        public string Name { get { return name; } }
        public int BuildCost { get { return buildCost; } }
        public int Production { get { return production; } }
        public void DisplayInfo()
        {
            Console.WriteLine($"Название: {name}, Стоимость: {buildCost}, Производство: {production} в минуту");
        }
    }
}
