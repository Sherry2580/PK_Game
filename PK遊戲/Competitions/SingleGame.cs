using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PK遊戲.Competitions
{
    internal class SingleGame : Competition
    {
        // 單淘汰
        public override Player StartGame(List<Player> players)
        {
            (Player champion, List<Player> losers) = SingleGameDetail(players);
            return champion;
        }
    }
}
