// See https://aka.ms/new-console-template for more information
using CONSOLE_RPG_DND;
using CONSOLE_RPG_DND.Dice;
using CONSOLE_RPG_DND.Entities;
using System.Security.Cryptography.X509Certificates;


// esto eventualmente va a estar dentro de la clase especifica de cada tipo de personaje 
var attrs = new Dictionary<Attr, int>
{
    { Attr.Str, 3 },
    { Attr.Dex, 1 },
    { Attr.Con, 2 },
    { Attr.Inte, 0 },
    { Attr.Sab, 0 },
    { Attr.Char, -1 }
};

Fighter FIGHTER_1 = new Fighter("Fighter_1");
//Fighter FIGHTER_2 = new Fighter("Fighter_2");
Archer ARCHER_1 = new Archer("Archer_1");
//Archer ARCHER_2 = new Archer("Fighter_2");

//Console.WriteLine(FIGHTER_1 + "\n");
//Console.WriteLine(FIGHTER_2);
//Console.WriteLine(ARCHER_1 + "\n");
//Console.WriteLine(ARCHER_2);

do
{
    FIGHTER_1.LevelUp();
    Console.WriteLine(FIGHTER_1);
    Console.ReadKey();
    Console.Clear();
    ARCHER_1.LevelUp();
    Console.WriteLine(ARCHER_1);
    Console.ReadKey();
    Console.Clear();
} while (true);