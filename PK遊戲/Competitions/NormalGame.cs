using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PK遊戲.Competitions
{
    internal class NormalGame : Competition
    {
        public override Player StartGame(List<Player> players)
        {
            return Battle.StartBattle(players[0], players[1]);
        }
    }
}
