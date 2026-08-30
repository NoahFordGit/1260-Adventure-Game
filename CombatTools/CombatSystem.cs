using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal static class CombatSystem
    {

        /// <summary>
        /// Combat method to handle two ICharacters fighting
        /// </summary>
        /// <param name="character"></param>
        /// <param name="enemy"></param>
        /// <param name="display"></param>
        /// <param name="characterDisplay"></param>
        public static void Combat(Player character, Monster enemy, ICombatDisplay display, ICharacterDisplay characterDisplay)
        {
            character.StartCombat();

            while (true)
            {
                display.WipeScreen();
                display.UIDisplay(enemy, character);

                character.Attack(characterDisplay, enemy, character);
                character.EndTurn();

                if (enemy.CurrentHealth <= 0)
                {
                    display.PlayerWinDisplay();
                    character.InCombat = false;
                    break;
                }

                display.WipeScreen();
                display.UIDisplay(enemy, character);

                enemy.Attack(characterDisplay, character);

                if (character.CurrentHealth <= 0)
                {
                    display.PlayerLoseDisplay();
                    break;
                }
            }
        }
    }
}
