using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PK遊戲.Competitions
{
    internal class TestGame : Competition
    {
        public override Player StartGame(List<Player> players)
        {
            foreach (var player in players)
            {
                Console.WriteLine($"輸出測試參賽者:{player.Number}");
            }

            return players.First();

        }
    }
}
