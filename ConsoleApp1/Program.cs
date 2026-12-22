using System;
// 角色類別（引用講義 CS18）
class Character
{
    // 角色的基本資料
    public string Name = "";
    public int HP;
    public int MaxHP;
    public int Attack;
    public int Level = 1;
    public int EXP = 0;

    // 顯示角色資訊的方法
    public void ShowStatus()
    {
        Console.WriteLine("角色：" + Name);
        Console.WriteLine("生命值：" + HP + "/" + MaxHP);
        Console.WriteLine("攻擊力：" + Attack);
    }
    // 攻擊方法（引用 CS13 的亂數概念）
    public void AttackEnemy(Character enemy)
    {
        Random r = new Random();

        // 隨機產生傷害
        int damage = Attack + r.Next(6);

        // 扣除敵人的生命值
        enemy.HP = enemy.HP - damage;

        // 避免生命值小於 0
        if (enemy.HP < 0)
        {
            enemy.HP = 0;
        }

        Console.WriteLine(Name + " 發動攻擊！");
        Console.WriteLine(enemy.Name + " 受到 " + damage + " 點傷害！");
    }

    // 補血方法
    public void Heal()
    {
        HP = HP + 20;

        // 避免超過最大生命值
        if (HP > MaxHP)
        {
            HP = MaxHP;
        }

        Console.WriteLine(Name + " 使用補血！");
        Console.WriteLine("目前生命值：" + HP);
    }
    // 獲得經驗值及升級
    public void GetEXP(int exp)
    {
        EXP = EXP + exp;

        Console.ForegroundColor = ConsoleColor.Yellow;

        Console.WriteLine("獲得 " + exp + " 點經驗值！");

        // 每累積 50 點經驗值升一級
        while (EXP >= 50)
        {
            EXP = EXP - 50;
            Level++;

            // 提升角色能力
            MaxHP = MaxHP + 20;
            Attack = Attack + 10;

            // 升級後恢復全部生命值
            HP = MaxHP;

            Console.WriteLine("恭喜升級！");
            Console.WriteLine("目前等級：" + Level);
            Console.WriteLine("最大生命值：" + MaxHP);
            Console.WriteLine("攻擊力：" + Attack);
            Console.WriteLine("生命值已完全恢復！");
        }

        Console.ResetColor();
    }
    // 顯示角色生命值及血條
    public void ShowHP(ConsoleColor color)
    {
        Console.ForegroundColor = color;

        // 血條總長度為 20 格
        int length = 20;

        // 計算剩餘生命值所占的格數
        int count = HP * length / MaxHP;
        // 只要還有生命值，至少顯示一格血條
        if (HP > 0 && count == 0)
        {
            count = 1;
        }
        Console.Write(Name + " HP：[");

        // 顯示血條
        for (int i = 0; i < length; i++)
        {
            if (i < count)
            {
                Console.Write("█");
            }
            else
            {
                Console.Write("-");
            }
        }

        Console.WriteLine("] " + HP + "/" + MaxHP);

        Console.ResetColor();
    }
}
class Program
{
    // 顯示不同關卡的怪物圖案
    static void ShowMonster(int i)
    {
        Console.ForegroundColor = ConsoleColor.Red;

        switch (i)
        {
            case 0:

                Console.WriteLine(@"      _______      ");
                Console.WriteLine(@"    /         \    ");
                Console.WriteLine(@"   /  o     o  \   ");
                Console.WriteLine(@"  |      w      |  ");
                Console.WriteLine(@"   \___________/   ");
                break;

            case 1:

                Console.WriteLine(@"   /\       /\     ");
                Console.WriteLine(@"  /  \_____/  \    ");
                Console.WriteLine(@" |   >     <   |   ");
                Console.WriteLine(@" |     ___     |   ");
                Console.WriteLine(@"  \___________/    ");
                break;

            case 2:

                Console.WriteLine(@"  \  /\   /\  /    ");
                Console.WriteLine(@"   \/  \_/  \/     ");
                Console.WriteLine(@"   |  >   <  |     ");
                Console.WriteLine(@"   |   ___   |     ");
                Console.WriteLine(@"   \  VVVVV  /     ");
                Console.WriteLine(@"    \_______/      ");
                break;
        }

        Console.ResetColor();
    }
    static void Main(string[] args)
    {
        // 設定主控台視窗標題
        Console.Title = "RPG 勇者冒險物語";
        // 控制遊戲主選單是否繼續執行
        bool running = true;

        // 主選單迴圈
        while (running == true)
        {
            // 清除上一個畫面
            Console.Clear();

            // 設定文字顏色
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(@"========================================");
            Console.WriteLine(@"          RPG 勇者冒險物語              ");
            Console.WriteLine(@"          HERO'S ADVENTURE              ");
            Console.WriteLine(@"========================================");

            Console.ResetColor();

            // 恢復原本的文字顏色
            Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine("1. 開始遊戲");
        Console.WriteLine("2. 遊戲說明");
        Console.WriteLine("3. 離開遊戲");
        Console.WriteLine();

        // 讀取玩家選擇
        Console.Write("請輸入選項：");
        string choice = Console.ReadLine() ?? "";

        // 判斷玩家選擇（講義 CS19）
        switch (choice)
        {
            case "1":

                Console.Write("請輸入勇者姓名：");
                string name = Console.ReadLine() ?? "";

                // 建立勇者物件（講義 CS18）
                Character player = new Character();

                player.Name = name;
                player.HP = 100;
                player.MaxHP = 100;
                player.Attack = 20;

     
                // 關卡與怪物資料（引用講義 CS15 陣列）
                string[] stageName = { "迷霧森林", "幽暗洞窟", "魔王城堡" };
                    // 各關卡的劇情介紹
                    string[] story =
                    {
                        "你踏入了被迷霧籠罩的森林，突然一隻史萊姆擋住了你的去路！",

                        "穿越森林後，你來到幽暗的洞窟，一隻哥布林正等待著你！",

                        "經歷重重考驗，你終於抵達魔王城堡，最終決戰即將開始！"
};

                    string[] enemyName = { "史萊姆", "哥布林", "魔王" };

                int[] enemyHP = { 50, 80, 150 };

                int[] enemyAttack = { 10, 15, 25 };

                int[] enemyEXP = { 50, 50, 100 };

                Console.WriteLine();
                Console.WriteLine("歡迎你，勇者 " + name);
                Console.WriteLine("你的冒險即將開始！");

                Console.WriteLine();
                // 依序進行三個關卡
                for (int i = 0; i < enemyName.Length; i++)
                {
                    // 建立目前關卡的怪物
                    Character enemy = new Character();

                    enemy.Name = enemyName[i];
                    enemy.HP = enemyHP[i];
                    enemy.MaxHP = enemyHP[i];
                    enemy.Attack = enemyAttack[i];

                    Console.ForegroundColor = ConsoleColor.Cyan;

                    Console.WriteLine("==============================");
                    Console.WriteLine("第 " + (i + 1) + " 關：" + stageName[i]);
                    Console.WriteLine("==============================");
                        // 顯示目前關卡的劇情
                    Console.ForegroundColor = ConsoleColor.DarkCyan;

                    Console.WriteLine(story[i]);

                    Console.ResetColor();

                    Console.WriteLine();
                    Console.WriteLine("按 Enter 開始戰鬥...");
                    Console.ReadLine();

                    Console.ResetColor();

                    // 顯示勇者資訊
                    Console.ForegroundColor = ConsoleColor.Green;
                    player.ShowStatus();

                    Console.WriteLine();

                    // 顯示怪物資訊
                    Console.ForegroundColor = ConsoleColor.Red;
                    ShowMonster(i);

                    Console.ForegroundColor = ConsoleColor.Red;
                    enemy.ShowStatus();

                    Console.ResetColor();
                    // 設定初始回合數
                    int round = 1;

                // 當雙方生命值都大於 0 時，持續戰鬥
                while (player.HP > 0 && enemy.HP > 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("==============================");
                    Console.WriteLine("第 " + round + " 回合");
                    Console.WriteLine("==============================");

                    // 顯示勇者與怪物的生命值血條
                    player.ShowHP(ConsoleColor.Green);
                    enemy.ShowHP(ConsoleColor.Red);

                            Console.WriteLine();
                    Console.WriteLine("1. 攻擊");
                    Console.WriteLine("2. 防禦");
                    Console.WriteLine("3. 補血");

                    Console.Write("請選擇行動：");
                    string action = Console.ReadLine() ?? "";

                    // 記錄玩家是否防禦
                    bool defend = false;

                    Console.WriteLine();

                    // 將勇者的行動文字設為綠色
                    Console.ForegroundColor = ConsoleColor.Green;

                    // 判斷玩家行動（講義 CS13、CS19）
                    switch (action)
                    {
                        case "1":

                            player.AttackEnemy(enemy);
                            break;

                        case "2":

                            defend = true;
                            Console.WriteLine(player.Name + " 進入防禦狀態！");
                            break;

                        case "3":

                            player.Heal();
                            break;

                        default:

                            Console.ResetColor();
                            Console.WriteLine("輸入錯誤，請重新選擇！");
                            continue;
                     }
                    // 恢復原本的文字顏色
                    Console.ResetColor();
                    // 怪物死亡就結束戰鬥
                    if (enemy.HP <= 0)
                    {
                        break;
                    }

                    Console.WriteLine();

                    // 怪物反擊
                    Console.ForegroundColor = ConsoleColor.Red;

                    if (defend == true)
                    {
                        // 防禦時受到一半傷害
                        int damage = enemy.Attack / 2;

                        player.HP = player.HP - damage;

                        if (player.HP < 0)
                        {
                            player.HP = 0;
                        }

                        Console.WriteLine("防禦成功！");
                        Console.WriteLine("只受到 " + damage + " 點傷害！");
                    }
                    else
                    {
                        enemy.AttackEnemy(player);
                    }

                    Console.ResetColor();

                    // 進入下一回合
                    round++;
                }
                        Console.Clear();
                        // 判斷戰鬥勝負
                        if (player.HP > 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;

                            Console.WriteLine("恭喜你擊敗了 " + enemy.Name + "！");
                            Console.WriteLine("第 " + (i + 1) + " 關通關！");

                            Console.ResetColor();

                            // 獲得經驗值
                            player.GetEXP(enemyEXP[i]);

                            Console.WriteLine();

                            if (i < enemyName.Length - 1)
                            {
                                Console.WriteLine("按 Enter 繼續冒險...");
                            }
                            else
                            {
                                Console.WriteLine("按 Enter 查看冒險結算...");
                            }

                            Console.ReadLine();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;

                            Console.WriteLine("勇者倒下了！");
                            Console.WriteLine("GAME OVER");

                            Console.ResetColor();

                            break;
                        }

                    } // 關閉關卡 for 迴圈

                    // 遊戲最終結算
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("==============================");
                    Console.WriteLine("          冒險結算");
                    Console.WriteLine("==============================");

                    Console.ResetColor();

                    Console.WriteLine("勇者姓名：" + player.Name);
                    Console.WriteLine("最終等級：" + player.Level);
                    Console.WriteLine("最終攻擊力：" + player.Attack);

                    Console.ForegroundColor = ConsoleColor.Green;

                    Console.WriteLine("剩餘生命值：" + player.HP + "/" + player.MaxHP);

                    Console.ResetColor();

                    Console.WriteLine();

                    if (player.HP > 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;

                        Console.WriteLine("冒險結果：成功通關");
                        Console.WriteLine("恭喜你擊敗魔王，拯救了世界！");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;

                        Console.WriteLine("冒險結果：挑戰失敗");
                        Console.WriteLine("不要放棄，下次再挑戰吧！");
                    }

                    Console.ResetColor();
                    Console.WriteLine("==============================");
                    break;

                case "2":

                    Console.WriteLine("這是一款回合制戰鬥遊戲。");
                    Console.WriteLine("你可以攻擊、防禦或補血。");
                    Console.WriteLine("擊敗所有怪物即可通關！");
                    break;

                case "3":

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("感謝你的遊玩！");
                    Console.WriteLine("期待與你再次相遇，勇者！");
                    Console.ResetColor();

                    running = false;

                    break;

                default:

                Console.ResetColor();
                Console.WriteLine("輸入錯誤！");
                break;
        }
            // 尚未選擇離開遊戲
            if (running == true)
            {
                Console.WriteLine();
                Console.WriteLine("按 Enter 返回主選單...");
                Console.ReadLine();
            }

        } // 關閉主選單 while 迴圈
    }
}