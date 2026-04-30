using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
25人
2^4 = 16 , 2^5 = 32
32-25=7 (缺7個人-> 這7個人直接晉級，輪空)
25-7=18 (所以第一輪要有其中18個人先打)
18/2=9 (第一輪會產生9個贏家)
9+7=16 (所以第二輪開始就有2^4 = 16個人)
*/

namespace PK遊戲
{
    internal class Battle
    {
        public static Player StartBattle(Player a, Player b)
        {
            Player winner = null;
            // 敏捷高的人先攻, 相同則以號碼低的人先攻
            (Player first, Player second) = b.Number > a.Number ? (a, b) : (b, a);
            (first, second) = a.Agile > b.Agile ? (a, b) : (first, second);

            // 有人沒血量了就停戰
            while (a.HP > 0 && b.HP > 0)
            {
                first.PK(second);
                if (second.HP <= 0)
                    break;
                second.PK(first);
            }

            winner = a.HP > 0 ? a : b;
            return winner;
        }
    }
}
