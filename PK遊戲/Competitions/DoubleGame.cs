using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PK遊戲.Competitions
{
    internal class DoubleGame : Competition
    {
        // 雙淘汰
        public override Player StartGame(List<Player> players)
        {
            // 打勝部淘汰賽
            Console.WriteLine("勝部開始");
            (Player winnerChampion, List<Player> winnerlosers) = SingleGameDetail(players);
            // 敗部單淘汰賽
            Console.WriteLine("敗部開始");
            // 重置血量與能力
            foreach (Player p in winnerlosers)
            {
                p.Reset();
            }
            (Player loserChampion, List<Player> loserlosers) = SingleGameDetail(winnerlosers);
            // 決賽
            Console.WriteLine("總決賽");
            // 重置血量與能力
            winnerChampion.Reset();
            loserChampion.Reset();
            Player finalChampion = Battle.StartBattle(winnerChampion, loserChampion);
            return finalChampion;
        }
    }
}
