using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PK遊戲
{
    //1.利用類別生成4個人, 其數值包含攻擊 / 防禦 / 敏捷 / 血
    //    血固定為10,
    //    攻擊 / 防禦 / 敏捷以亂數產生, 值為6~10
    //2.比賽採1vs1, 淘汰賽,
    //    1號對2號, 3號對4號, 兩場比賽勝利者對決
    //    敏捷高的人先攻, 相同則以號碼低的人先攻
    //    每次攻擊扣的血量為自己的攻擊力 - 對方的防禦力,
    //    若自己的攻擊小於或等於對方防禦, 則對方還是扣1滴血(至少要能造成對方一點傷害)
    //3.顯示每回合的戰果(比如1號對2號造成X傷害)
    //    最後顯示贏家及其剩於血量
    //4.顯示冠軍是幾號
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入參賽人數: ");
            int count = int.Parse(Console.ReadLine());

            Console.WriteLine("選擇賽制: ");
            Console.WriteLine("1. 一般對打");
            Console.WriteLine("2. 單淘汰");
            Console.WriteLine("3. 雙淘汰");
            Console.WriteLine("4. 測試");

            int choice = int.Parse(Console.ReadLine());
            CompetitionType competitionType = (CompetitionType)choice;

            Game game = new Game(count, competitionType);
            game.Start();
        }
    }
}
