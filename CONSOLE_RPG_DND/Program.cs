// See https://aka.ms/new-console-template for more information
using CONSOLE_RPG_DND;
using CONSOLE_RPG_DND.Dice;
using CONSOLE_RPG_DND.Entities;
using System.Security.Cryptography.X509Certificates;


// esto eventualmente va a estar dentro de la clase especifica de cada tipo de personaje 
var attrs = new Dictionary<Attributes, int>
{
    { Attributes.Str, 3 },
    { Attributes.Dex, 1 },
    { Attributes.Con, 2 },
    { Attributes.Inte, 0 },
    { Attributes.Sab, 0 },
    { Attributes.Char, -1 }
};
Character PJ = new Character("Mirko", 10, attrs);
Console.WriteLine(PJ);
do
{
    PJ.LevelUp();
    Console.WriteLine(PJ);
    Console.ReadKey();
} while (true);