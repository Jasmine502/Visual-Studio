using System;
using System.Collections.Generic;
using System.IO;

namespace Gen_1PokemonCaptureSimulation
{
    public class GameLogic
    {
        public int PB, GB, UB, SB, MB, MegaStone;
        public float Money;
        public Random Rnd = new Random();
        public const int MAX_HP = 255;
        public const int MIN_CATCH_MONEY = 200;
        public const int MAX_CATCH_MONEY = 1001;

        public GameLogic(int pb, int gb, int ub, int sb, int mb, int megaStone, float money)
        {
            PB = pb;
            GB = gb;
            UB = ub;
            SB = sb;
            MB = mb;
            MegaStone = megaStone;
            Money = money;
        }

        public bool TryCatch(float maxHP, float currentHP, float catchRate, float statVal, string ballType, out bool caught, out int reward)
        {
            float N = 0;
            caught = false;
            reward = 0;
            ballType = ballType.ToUpper();
            if (ballType.Contains("POK") && PB > 0)
            {
                PB--;
                N = Rnd.Next(0, 255);
            }
            else if (ballType.Contains("GRE") && GB > 0)
            {
                GB--;
                N = Rnd.Next(0, 200);
            }
            else if (ballType.Contains("ULT") && UB > 0)
            {
                UB--;
                N = Rnd.Next(0, 150);
            }
            else if (ballType.Contains("SAF") && SB > 0)
            {
                SB--;
                N = Rnd.Next(0, 150);
            }
            else if (ballType.Contains("MAS") && MB > 0)
            {
                MB--;
                caught = true;
                reward = CalculateCatchReward(catchRate, ballType);
                Money += reward;
                return true;
            }
            else
            {
                return false;
            }
            caught = N < (3 * maxHP - 2 * currentHP) * catchRate * statVal / (3 * maxHP);
            if (caught)
            {
                reward = CalculateCatchReward(catchRate, ballType);
                Money += reward;
            }
            return true;
        }

        public int CalculateCatchReward(float catchRate, string ballType)
        {
            int moneyToAdd = Rnd.Next(MIN_CATCH_MONEY, MAX_CATCH_MONEY);
            moneyToAdd *= (int)(255 / catchRate);
            if (ballType.ToUpper().Contains("MAS"))
            {
                moneyToAdd /= 10;
            }
            return moneyToAdd;
        }

        public void SaveGame(string savePath)
        {
            string saveData = $"{PB},{GB},{UB},{SB},{MB},{MegaStone},{Money}";
            File.WriteAllText(Path.Combine(savePath, "saveData.txt"), saveData);
        }

        public void LoadGame(string savePath)
        {
            string[] saveData = File.ReadAllText(Path.Combine(savePath, "saveData.txt")).Split(',');
            PB = int.Parse(saveData[0]);
            GB = int.Parse(saveData[1]);
            UB = int.Parse(saveData[2]);
            SB = int.Parse(saveData[3]);
            MB = int.Parse(saveData[4]);
            MegaStone = int.Parse(saveData[5]);
            Money = float.Parse(saveData[6]);
        }

        public bool PurchaseItem(int cost, Action onSuccess)
        {
            if (Money >= cost)
            {
                onSuccess();
                Money -= cost;
                return true;
            }
            return false;
        }
    }
}
