using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal class Sorcerer : Player
    {
        /// <summary>
        /// Boolean to check if we have fire fusion
        /// </summary>
        public bool FireFusion { get; set; }

        /// <summary>
        /// Boolean to check if we have ice fusion
        /// </summary>
        public bool IceFusion { get; set; }

        /// <summary>
        /// Boolean to check if we have thunder fusion
        /// </summary>
        public bool ThunderFusion { get; set; }

        /// <summary>
        /// Method to reset fusions
        /// </summary>
        public override void StartCombat()
        {
            base.StartCombat(); // reset cooldowns
            FireFusion = false; IceFusion = false; ThunderFusion = false; // reset fusion bools
        }

        /// <summary>
        /// Method to select move and attack
        /// </summary>
        /// <param name="display"></param>
        /// <param name="character"></param>
        /// <param name="guy"></param>
        public override void Attack(ICharacterDisplay display, ICharacter character, ICharacter? guy)
        {
            if (display is ISorcererDisplay sorcererDisplay && character is Monster enemy && guy is Player player) // I HATE YOU
            {
                sorcererDisplay.SorcererMoveDisplay(this);

                while (true)
                {
                    int move = sorcererDisplay.MoveInput();

                    // move selection
                    if (move == 0)
                    {
                        sorcererDisplay.InputErrorDisplay();
                        continue;
                    }

                    else if (move == 1 && MoveOneCooldown <= 0)
                        Flameburst(enemy, sorcererDisplay);

                    else if (move == 2 && MoveTwoCooldown <= 0)
                        FrostBolt(enemy, sorcererDisplay);

                    else if (move == 3 && MoveThreeCooldown <= 0)
                        Shockwave(enemy, sorcererDisplay);

                    else if (move == 4)
                    {
                        if (FireFusion && IceFusion && ThunderFusion)
                            ElementalConvergence(enemy, sorcererDisplay);

                        else
                        {
                            sorcererDisplay.DisplayUltimateNotReadyText();
                            continue;
                        }
                    }

                    else if (move == -1)
                    {
                        player.CheckInventory(sorcererDisplay, player, new Program(), enemy);
                    }

                    else
                    {
                        sorcererDisplay.DisplayOnCooldownText();
                        continue;
                    }

                    break;
                }
            }
        }

        /// <summary>
        /// Flameburst doing 90%-120% of damage
        /// </summary>
        /// <param name="enemy"></param>
        /// <param name="display"></param>
        public void Flameburst(Monster enemy, ISorcererDisplay display)
        {
            // 90% - 120% of damage value
            int damage = rand.Next((int)(Damage * 0.9), (int)(Damage * 1.2 + 1));
            enemy.TakeDamage(damage);

            FireFusion = true;
            MoveOneCooldown += 3; // cooldown of 2

            display.DisplayMoveFireAttack(damage);
        }

        /// <summary>
        /// Flameburst doing 100% of damage
        /// </summary>
        /// <param name="enemy"></param>
        /// <param name="display"></param>
        public void FrostBolt(Monster enemy, ISorcererDisplay display)
        {
            // 100% of damage value
            int damage = Damage;
            enemy.TakeDamage(damage);

            IceFusion = true;
            MoveTwoCooldown += 2; // cooldown of 2

            display.DisplayMoveIceAttack(damage);
        }

        /// <summary>
        /// Flameburst doing 100%-135% of damage
        /// </summary>
        /// <param name="enemy"></param>
        /// <param name="display"></param>
        public void Shockwave(Monster enemy, ISorcererDisplay display)
        {
            // 100% - 135% of damage value
            int damage = rand.Next(Damage, (int)(Damage * 1.35 + 1));
            enemy.TakeDamage(damage);

            ThunderFusion = true;
            MoveThreeCooldown += 2; // cooldown of 3

            display.DisplayMoveThunderAttack(damage);
        }

        /// <summary>
        /// Ultimate move using 3 fusions
        /// </summary>
        /// <param name="enemy"></param>
        /// <param name="display"></param>
        public void ElementalConvergence(Monster enemy, ISorcererDisplay display)
        {
            // 350% of attack value
            int damage = (int)(Damage * 3.5);
            enemy.TakeDamage(damage);

            FireFusion = false;
            IceFusion = false;
            ThunderFusion = false;

            display.DisplayMoveSorcUltimate(damage);
        }

        public Sorcerer()
        {
            MaxHealth = 150;
            CurrentHealth = 101;
            Damage = 20;
        }
    }
}
