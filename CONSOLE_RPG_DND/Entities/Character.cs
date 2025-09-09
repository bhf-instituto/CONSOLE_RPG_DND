using CONSOLE_RPG_DND.Dice;
using CONSOLE_RPG_DND.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CONSOLE_RPG_DND.Entities
{
    public enum Attributes
    {
        Str,
        Dex,
        Con,
        Sab,
        Inte,
        Char
    }
    public enum EquipSlots
    {
        MainHand,
        OffHand,
        Chest,
        Head,
        RingA,
        RingB
    }
    public class Character
    {
        public string Name { get; set; }
        public int HitDieFaces { get; set; }
        public int HitDiceCount { get; private set; }
        public int HitPoints { get; set; }
        public Dictionary<Attributes, int> Attributes { get; private set; }
        public int ArmorClass { get; set; }
        public int Level => HitDiceCount;
        public Dictionary<EquipSlots, Item> Equipment { get; set; }
        int CritMod { get; set; }
        private int conMod => Attributes.ContainsKey(Entities.Attributes.Con) ? Attributes[Entities.Attributes.Con] : 0;


        public Character(string name, int hitDieFaces, Dictionary<Attributes, int> attributes)
        {
            Name = name;
            this.HitDieFaces = hitDieFaces;
            Attributes = attributes;
            Equipment = new Dictionary<EquipSlots, Item>();

            //Lvl 1 (Máximo HitDie y Cantidad = Level = 1)
            HitDiceCount = 1;
            HitPoints = hitDieFaces + conMod;
        }

        public void LevelUp()
        {
            //Aumento el Hp Máximo.
            HitDiceCount++;
            Dice.DamageResult newHitPoints = Dice.Roll.Damage(1, HitDieFaces, conMod);
            Console.WriteLine(newHitPoints);
            HitPoints += newHitPoints.Total;


        }

        public override string ToString()
        {
            return $"--- Character ---\n" +
                   $"Name: {Name}\n" +
                   $"Level: {Level}\n" +
                   $"HP: {HitPoints}\n" +
                   $"AC: {ArmorClass}\n" +
                   $"HitDie: {HitDiceCount}d{HitDieFaces} \n" +
                   $"Con Mod: {conMod}\n";
        }
    }
}
