// See https://aka.ms/new-console-template for more information
using DamageCalculator;
using static System.Runtime.InteropServices.JavaScript.JSType;


SwordDamage swordDamage = new SwordDamage(RollDice(3));
ArrowDamage arrowDamage = new ArrowDamage(RollDice(1));

while (true)
{
    Console.WriteLine("0 for no magic/flaming, 1 for magic, 2 for flaming, 3 for both, anything else to quit: ");
    char number = Console.ReadKey().KeyChar;
    if (number != '0' && number != '1' && number != '2' && number != '3') return;

    Console.WriteLine("\nS for sword, A for arrow, anything else to quit: ");
    // Char.ToUpper 可將小寫轉成大寫
    char weaponKey = Char.ToUpper(Console.ReadKey().KeyChar);

    switch (weaponKey)
    {
        case 'S':
            swordDamage.Roll = RollDice(3);
            swordDamage.Magic = (number == '1' || number == '3');
            swordDamage.Flaming = (number == '2' || number == '3');
            Console.WriteLine(
                $"\n Rolled {swordDamage.Roll} for {swordDamage.Damage}HP\n");
            break;

        case 'A':
            arrowDamage.Roll = RollDice(1);
            arrowDamage.Magic = (number == '1' || number == '3');
            arrowDamage.Flaming = (number == '2' || number == '3');
            Console.WriteLine(
                 $"\n Rolled {arrowDamage.Roll} for {arrowDamage.Damage}HP\n");
            break;

        //default:
            //break;
    }
}
int RollDice(int numberOfRolls)
{
    int total = 0;
    for(int i = 0; i < numberOfRolls; i++)
    {
        total += Random.Shared.Next(1,7);
    }
    return total;
}

