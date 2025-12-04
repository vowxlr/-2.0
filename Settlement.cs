using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _041225
{
    internal class Settlement
    {
        Building[] buildings = new Building[5];
        protected int budget;
        public Settlement(int Budget)
        {
            this.budget = Budget;
        }
        public void AddBuilding(Building building)
        {
            for(int i = 0;  i < buildings.Length; i++)
            {
                if(buildings[buildings.Length - 1] != null)
                {
                    Console.WriteLine("Недостаточно места");
                    break;
                }
                if (budget < building.BuildCost)
                {
                    Console.WriteLine("Недостаточно средств");
                    break;
                }
                if (buildings[i] == null && budget >= building.BuildCost)
                {
                    buildings[i] = building;
                    budget -= building.BuildCost;
                    break;
                }
            }
        }
        public void ShowBuildings()
        {
            int j = 1;
            for(int i = 0; i < buildings.Length;i++)
            {
                if(buildings[i] != null)
                {
                    Console.Write(j + ") ");
                    buildings[i].DisplayInfo();
                    j++;
                }
            }
        }
        public int GetTotalProduction()
        {
            int totalProduction = 0;
            for(int i = 0; i < buildings.Length; i++)
            {
                if (buildings[i] != null)
                {
                    totalProduction += buildings[i].Production;
                }
            }
            return totalProduction;
        }
    }
}
