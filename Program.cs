using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _041225
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Building build1 = new Building("Пупа_1", 1000000, 100);
            Building build2 = new Building("Вупа_2", 500000, 35);
            Building[] buildings = new Building[2] { build1 , build2 };
            foreach(var b in buildings)
            {
                b.DisplayInfo();
            }
            Settlement settlement = new Settlement(5000000);

            settlement.AddBuilding(build1);
            settlement.AddBuilding(build1);
            settlement.AddBuilding(build1);
            settlement.AddBuilding(build1);
            settlement.AddBuilding(build2);
            settlement.AddBuilding(build2);

            Console.WriteLine($"Производительность городка: {settlement.GetTotalProduction()}");

            GameManager GameManager = new GameManager(settlement, 5);

            settlement.ShowBuildings();

            GameManager.SimulateProduction();

        }
    }
}
