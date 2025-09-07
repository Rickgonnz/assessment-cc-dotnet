using System.Runtime.CompilerServices;
using Lib.Repository.Entities;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Lib.Repository.Services;

public static class BattleExtendedService
{
    public static Monster? BattleResult(Monster monsterA, Monster monsterB)
    {
        int hpA = monsterA.Hp;
        int hpB = monsterB.Hp;

        while (hpA > 0 && hpB > 0)
        {
            // who goes first?
            bool aFirst = false;

            if (monsterA.Speed > monsterB.Speed)
                aFirst = true;
            else if (monsterB.Speed > monsterA.Speed)
                aFirst = false;
            else
                aFirst = monsterA.Attack >= monsterB.Attack;

            if (aFirst)
            {
                // Attack from A to B
                int damageToB = CalculateDamage(monsterA.Attack, monsterB.Defense);
                hpB -= damageToB;

                if (hpB <= 0) break;

                // Attack from B to A
                int damageToA = CalculateDamage(monsterB.Attack, monsterA.Defense);
                hpA -= damageToA;
            }
            else
            {
                //Attack from B to A
                int damageToA = CalculateDamage(monsterB.Attack, monsterA.Defense);
                hpA -= damageToA;

                if (hpA <= 0) break;

                //Attack from A to B
                int damageToB = CalculateDamage(monsterA.Attack, monsterB.Defense);
                hpB -= damageToB;
            }
        }

        return hpA > 0 ? monsterA : monsterB;
    }
    public static int CalculateDamage(int attack, int defense)
    {
        return attack <= defense ? 1 : attack - defense;
    }
}

