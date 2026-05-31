using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DamageCalculator
{
    internal class ArrowDamage
    {
        private const decimal BASE_Multiplier = 0.35M;
        private const decimal MAGIC_Multiplier = 2.5M;
        private const decimal FLAME_DAMAGE = 1.25M;
        private int roll;
        private bool flaming;
        private bool magic;
        public int Damage { get; private set; }

        public int Roll
        {
            get { return roll; }
            set { roll = value; CalculateDamage(); }
        }
        public void CalculateDamage()
        {
            decimal baseDamage = Roll * BASE_Multiplier;
            if (magic) baseDamage *= MAGIC_Multiplier;
            if (flaming) Damage *= (int)Math.Ceiling(baseDamage + FLAME_DAMAGE);
            // Math.Ceiling可向上取整
            else Damage = (int)Math.Ceiling(baseDamage);
        }

        public bool Magic
        {
            get { return magic; }
            set
            {
                magic = value;
                CalculateDamage();
            }
        }

        public bool Flaming
        {
            get { return flaming; }
            set
            {
                flaming = value;
                CalculateDamage();
            }
        }

        public ArrowDamage(int startRoll)
        {
            roll = startRoll;
            CalculateDamage();
        }
    }
}
