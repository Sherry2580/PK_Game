using PK遊戲.Competitions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Competition 抽象父類別
// NormalGame, SingleGame, DoubleGame三個子類別新增在資料夾底下

namespace PK遊戲
{
    internal class Game
    {
        public CompetitionType competitionType;
        public List<Player> players;

        public Game(int playerCount, CompetitionType competitionType)
        {
            this.competitionType = competitionType;
            players = new List<Player>();  // 建一個所有玩家的名單

            // 建立each玩家
            for (int i = 1; i <= playerCount; i++)
            {
                players.Add(new Player(i));
            }
        }
        public void Start()
        {
            // 顯示每個參賽者的所有數值
            foreach (Player currentPlayer in players)
            {
                currentPlayer.ShowInformation();
            }
            //Competition competition = null;
            //switch (competitionType)
            //{
            //    case CompetitionType.Normal:
            //        competition = new NormalGame();
            //        break;
            //    case CompetitionType.Single:
            //        competition = new SingleGame();
            //        break;
            //    case CompetitionType.Double:
            //        competition = new DoubleGame();
            //        break;
            //}

            // 反射
            Type type = Type.GetType($"PK遊戲.Competitions.{competitionType}Game");
            Competition competition = (Competition)Activator.CreateInstance(type);
            Player champion = competition.StartGame(players);
            Console.WriteLine($"冠軍是{champion.Number}號!!!剩餘血量：{champion.HP}");
        }
    }
}
