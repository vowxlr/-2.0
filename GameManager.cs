using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _041225
{
    internal class GameManager
    {
        Settlement settlement;
        int gameTime;
        public GameManager(Settlement Settlement,int GameTime)
        {
            this.settlement = Settlement;
            this.gameTime = GameTime;
        }
        public void SimulateProduction()
        {
            Console.WriteLine($"Производительность за {gameTime} минут: {settlement.GetTotalProduction() * gameTime}");
        }
        public int IsInt()
        {
            while(true)
            {
                Console.WriteLine("Введите число: ");
                string n = Console.ReadLine().Trim();
                if(int.TryParse(n, out int newn))
                {
                    return newn;
                }
            }
        }
    }
}
