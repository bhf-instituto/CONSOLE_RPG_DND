// See https://aka.ms/new-console-template for more information
using CONSOLE_RPG_DND;
using System.Security.Cryptography.X509Certificates;


Console.WriteLine("Test de tirada de dados:\n");

do
{
    //var normal = Dice.RollD20(5, 5, advantage: true);
    //var advantage = Dice.RollD20(advantage : true);
    //var disadvantage = Dice.RollD20(disadvantage: true);
    //Console.WriteLine(normal);
    //Console.WriteLine(advantage);
    //Console.WriteLine(disadvantage);

    var damageRoll = Dice.RollDamage(2, 4, -5);
    Console.WriteLine(damageRoll);

    Console.ReadKey();
} while (true);