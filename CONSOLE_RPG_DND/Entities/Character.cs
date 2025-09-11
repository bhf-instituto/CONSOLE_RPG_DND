using CONSOLE_RPG_DND.Dice;
using CONSOLE_RPG_DND.Entities;
using CONSOLE_RPG_DND.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CONSOLE_RPG_DND.Entities
{
    public enum Attr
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
        public Dictionary<Attr, int> Attributes { get; private set; }
        public int ArmorClass { get; set; }
        public int Level => HitDiceCount;
        public Dictionary<EquipSlots, Item> Equipment { get; set; }
        int CritMod { get; set; }
        //private int conMod => Attributes.ContainsKey(Entities.Attr.Con) ? Attributes[Entities.Attr.Con] : 0;
        private int conMod => Attributes.ContainsKey(Attr.Con) ? Attributes[Attr.Con] : 0;
        //private int dexMod => Attributes.ContainsKey()


        public Character(string name, int hitDieFaces, Dictionary<Attr, int> attributes)
        {
            Name = name;
            HitDieFaces = hitDieFaces;
            Attributes = attributes;
            Equipment = new Dictionary<EquipSlots, Item>();
            ArmorClass = 10 + Attributes[Attr.Dex];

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

            // Continuar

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
    public class Fighter : Character
    {
        public static Dictionary<Attr, int> FighterAttrs = new Dictionary<Attr, int>
        {
            { Attr.Str, 3 },
            { Attr.Dex, 1 },
            { Attr.Con, 2 },
            { Attr.Inte, 0 },
            { Attr.Sab, 0 },
            { Attr.Char, -1 }
        };

        public static Dictionary<EquipSlots, Item> FighterEquipment = new Dictionary<EquipSlots, Item>
        {
            { EquipSlots.MainHand, null },
            { EquipSlots.OffHand, null },
            { EquipSlots.Chest, null },
            //{ EquipSlots.Head, null },
            //{ EquipSlots.RingA, null },
            { EquipSlots.RingA, null }
        };

        public Fighter(string name) : base(name, 10, FighterAttrs)
        {
            Name = name;
        }
    }

    public class Archer : Character
    {
        public static Dictionary<Attr, int> ArcherAttrs = new Dictionary<Attr, int>
        {
            { Attr.Str, -1 },
            { Attr.Dex, 3 },
            { Attr.Con, 1 },
            { Attr.Inte, 1 },
            { Attr.Sab, 2 },
            { Attr.Char, -1 }
        };
        public static Dictionary<EquipSlots, Item> ArcherEquipment = new Dictionary<EquipSlots, Item>
        {
            { EquipSlots.MainHand, null },
            { EquipSlots.OffHand, null },
            { EquipSlots.Chest, null },
            //{ EquipSlots.Head, null },
            { EquipSlots.RingA, null },
            { EquipSlots.RingA, null }
        };
        public Archer(string name) : base(name, 6, ArcherAttrs)
        {
            Name = name;
        }
    }
}
