using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _1260_Adventure_Game.ItemTools
{
    internal class SuperHealthPotion : Item
    {
        /// <summary>
        /// Heals given player 100% of their health
        /// </summary>
        /// <param name="player">Player to be healed</param>
        public override void Effect(Player player, IItemDisplay display, Monster? monster = null)
        {
            player.CurrentHealth += (int)(0.6 * player.MaxHealth);

            if (player.CurrentHealth > player.MaxHealth)
                player.CurrentHealth = player.MaxHealth;

            display.DisplayAddInventoryText(EffectText);
        }

        public SuperHealthPotion()
        {
            EffectText = "This super magic potion as healed you 100% of your HP!";
            AddInventoryText = "Super Health Potion added to your inventory!";
            Name = "Super Health Potion";
        }
    }
}
