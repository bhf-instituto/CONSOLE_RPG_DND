using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CONSOLE_RPG_DND.Dice
{
    public struct D20Result
    {
        public int Value { get; }
        public int Mod { get; }
        public int CritThreshold { get; }
        public bool IsCritHit { get; }
        public bool IsCritFail { get; }
        public bool Advantage { get; }
        public bool Disadvantage { get; }
        public int Roll1 { get; }
        public int Roll2 { get; }
        public int Result => Math.Max(Value + Mod, 1);

        // Constructor
        public D20Result(int value, int mod = 0, int critMod = 0,
                         bool advantage = false, bool disadvantage = false,
                         int roll1 = 0, int roll2 = 0)
        {
            Value = value;
            Mod = mod;
            CritThreshold = 20 - critMod;
            IsCritHit = value >= CritThreshold;
            IsCritFail = value == 1;

            Advantage = advantage;
            Disadvantage = disadvantage;
            Roll1 = roll1;
            Roll2 = roll2;
        }

        public override string ToString()
        {
            string advDis = "";
            if (Advantage) advDis = "Advantage";
            else if (Disadvantage) advDis = "Disadvantage";

            string rollsInfo = "";
            if (Advantage || Disadvantage)
                rollsInfo = $"Roll 1: {Roll1}, Roll 2: {Roll2}\n";

            return $"--- D20 Result ---\n" +
                   rollsInfo +
                   $"Final Roll: {Value}\n" +
                   $"Modifier: {Mod}\n" +
                   $"Result (Value + Mod, min 1): {Result}\n" +
                   $"Crit Threshold: {CritThreshold}\n" +
                   $"Is Crit Hit? {IsCritHit}\n" +
                   $"Is Crit Fail? {IsCritFail}\n" +
                   $"Adv/Dis: {advDis}\n";
        }
    }

    public struct DamageResult
    {
        public int[] Rolls { get; }
        public int Modifier { get; }
        public bool IsCrit { get; }
        public int Total { get; }

        public DamageResult(int[] rolls, int modifier = 0, bool isCrit = false)
        {
            Rolls = rolls;
            Modifier = modifier;
            IsCrit = isCrit;
            int sum = rolls.Sum();
            Total = isCrit ? sum * 2 + modifier : sum + modifier;
            if (Total <= 0) Total = 1;
        }

        public override string ToString()
        {
            string rollsStr = string.Join(", ", Rolls.Select((r, i) => $"d{i + 1}: {r}"));
            string critStr = IsCrit ? " (Crítico)" : "";
            return $"--- Damage Result{critStr} ---\n" +
                   $"Rolls: {rollsStr}\n" +
                   $"Modifier: {Modifier}\n" +
                   $"Total Damage: {Total}\n";
        }
    }


    public static class Roll
    {
        static Random rnd = new Random();

        public static D20Result D20(int mod = 0, int critMod = 0,
                                       bool advantage = false, bool disadvantage = false)
        {
            if (advantage && disadvantage)
                advantage = disadvantage = false; // Se cancelan

            int roll1 = rnd.Next(1, 21);
            int roll2 = rnd.Next(1, 21);
            int finalRoll = roll1;

            if (advantage)
                finalRoll = Math.Max(roll1, roll2);
            else if (disadvantage)
                finalRoll = Math.Min(roll1, roll2);

            return new D20Result(finalRoll, mod, critMod, advantage, disadvantage, roll1, roll2);
        }

        public static DamageResult Damage(int quantity, int faces, int mod = 0, bool isCrit = false)
        {
            int[] rolls = new int[quantity];
            for (int i = 0; i < quantity; i++)
                rolls[i] = rnd.Next(1, faces + 1);

            return new DamageResult(rolls, mod, isCrit);
        }
    }
}
