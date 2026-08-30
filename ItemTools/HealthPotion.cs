using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal class HealthPotion : Item
    {
        /// <summary>
        /// Heals given player 60% of their health
        /// </summary>
        /// <param name="player">Player to be healed</param>
        public override void Effect(Player player, IItemDisplay display, Monster? monster = null)
        {
            player.CurrentHealth += (int)(0.6 * player.MaxHealth);

            if (player.CurrentHealth > player.MaxHealth)
                player.CurrentHealth = player.MaxHealth;

            display.DisplayAddInventoryText(EffectText);
        }

        public HealthPotion()
        {
            EffectText = "This magic potion as healed you 60% of your HP!";
            AddInventoryText = "Health Potion added to your inventory!";
            Name = "Health Potion";
        }
    }
}
