using System;

namespace Game
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            game_engine();
            dice_game();
        }

        static void game_engine()
        {
            int money = 100;   // quỹ ban đầu
            int winCount = 0;  // số ván thắng
            int loseCount = 0; // số ván thua

            Console.WriteLine("\n=== Chao mung den voi tro choi doan so ===\n");

            bool continuePlaying = true;

            while (continuePlaying && money > 0)
            {
                // chọn level
                int level;
                Console.WriteLine("\nLevel:\n\t1.Kho: 4 lan choi\n\t2.Trung binh: 7 lan choi\n\t3.De: 10 lan choi");
                Console.Write("Ban chon cap do nao? [1/2/3]: ");
                while (!(int.TryParse(Console.ReadLine(), out level) && level >= 1 && level <= 3))
                {
                    Console.WriteLine("Vui long nhap so hop le (1, 2 hoac 3).");
                }

                int solanchoi = (level == 1) ? 4 : (level == 2 ? 7 : 10);
                int prizeWin = (level == 1) ? 10 : (level == 2 ? 7 : 4);
                int prizeLose = prizeWin;

                Random rnd = new Random();
                int comp_num = rnd.Next(0, 100) + 1;

                bool is_won = false;

                for (int i = 0; i < solanchoi; i++)
                {
                    int man_num;
                    Console.Write($"{i + 1}.Ban doan so [1-100]: ");
                    while (!int.TryParse(Console.ReadLine(), out man_num) && man_num >= 1 && man_num <= 100)
                    {
                        Console.WriteLine("Vui long nhap so nguyen tu 1 den 100.");
                    }

                    if (man_num == comp_num)
                    {
                        is_won = true;
                        Console.WriteLine("Chuc mung! Ban doan dung so cua may!");
                        break;
                    }
                    else if (man_num > comp_num)
                    {
                        Console.WriteLine("So ban doan LON hon so may nghi.");
                    }
                    else
                    {
                        Console.WriteLine("So ban doan NHO hon so may nghi.");
                    }
                }

                if (is_won)
                {
                    money += prizeWin;
                    winCount++;
                }
                else
                {
                    Console.WriteLine($"May nghi ra so {comp_num}. Ban da thua!");
                    money -= prizeLose;
                    loseCount++;
                }

                Console.WriteLine($"\nSo tien hien co: {money}$");

                if (money <= 0)
                {
                    Console.WriteLine("Het tien roi, game over!");
                    break;
                }

                Console.Write("Ban co muon choi tiep khong? <c/k>: ");
                string t1 = Console.ReadLine();
                if (t1.ToLower().Equals("k"))
                {
                    continuePlaying = false;
                }
            }

            // Thống kê cuối cùng
            Console.WriteLine("\n=== Thong ke ket qua ===");
            Console.WriteLine($"So van thang: {winCount}");
            Console.WriteLine($"So van thua: {loseCount}");
            Console.WriteLine($"So tien con lai: {money}$");
            Console.WriteLine("Cam on ban da choi!");
        }
        static void dice_game()
        {
            int money = 100, win = 0, lose = 0, round = 0;
            Random rnd = new Random();

            do
            {
                round++;
                Console.WriteLine($"\n--- VAN {round} ---");
                Console.WriteLine($"Tien hien tai: {money}$");

                // người chơi đoán
                Console.Write("Ban doan Tai / Xiu / 5 (t/x/5): ");
                string guess = Console.ReadLine().ToLower();

                // gieo xúc xắc
                int die_1 = rnd.Next(6) + 1;
                int die_2 = rnd.Next(6) + 1;
                int pair_of_dice = die_1 + die_2;
                Console.WriteLine($"Ket qua: {die_1} + {die_2} = {pair_of_dice}");

                // kiểm tra đoán đúng hay sai
                if ((pair_of_dice > 5 && guess == "t") ||
                    (pair_of_dice < 5 && guess == "x") ||
                    (pair_of_dice == 5 && guess == "5"))
                {
                    int prize = (pair_of_dice == 5) ? 15 : 5;
                    Console.WriteLine($"Ban doan DUNG! +{prize}$");
                    money += prize;
                    win++;
                }
                else
                {
                    Console.WriteLine("Ban doan SAI! -5$");
                    money -= 5;
                    lose++;
                }

                // hết tiền thì dừng
                if (money <= 0)
                {
                    Console.WriteLine("Ban da het tien!");
                    break;
                }

                // hỏi tiếp tục
                Console.Write("Choi tiep khong? (c/k): ");
                string tl = Console.ReadLine().ToLower();
                if (tl == "k")
                {
                    Console.WriteLine("Bye, hen gap lai!");
                    break;
                }

            } while (true);

            // thống kê tổng hợp
            Console.WriteLine("\n===== THONG KE =====");
            Console.WriteLine($"Tong so van: {round}");
            Console.WriteLine($"Thang: {win}, Thua: {lose}");
            Console.WriteLine($"Tien con lai: {money}$");
        }

    }
}