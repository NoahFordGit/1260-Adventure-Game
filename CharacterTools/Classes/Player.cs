using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal abstract class Player : ICharacter
    {
        protected Random rand = new Random();

        /// <summary>
        /// Int representing cooldown for move one
        /// </summary>
        public int MoveOneCooldown { get; set; }

        /// <summary>
        /// Int representing cooldown for move two
        /// </summary>
        public int MoveTwoCooldown { get; set; }

        /// <summary>
        /// Int representing cooldown for move three
        /// </summary>
        public int MoveThreeCooldown { get; set; }

        /// <summary>
        /// Int representing current health of the player
        /// </summary>
        public int CurrentHealth { get; set; }

        /// <summary>
        /// Int representing the maximum health of the player
        /// </summary>
        public int MaxHealth { get; set; }

        /// <summary>
        /// Int representing the damage value of the player
        /// </summary>
        public int Damage { get; set; }

        /// <summary>
        /// Bool representing if player is in combat
        /// </summary>
        public bool InCombat { get; set; }

        /// <summary>
        /// List of items representing player inventory
        /// </summary>
        public List<Item> Inventory { get; set; } = new List<Item>();

        /// <summary>
        /// Abstract function to be used by subclasses to select and perform move on an enemy
        /// </summary>
        /// <param name="display">Display function to be used</param>
        /// <param name="enemy">Enemy to be targetted by move</param>
        public abstract void Attack(ICharacterDisplay display, ICharacter enemy, ICharacter? self); // THIS IS HOW YOU ATTACK ENEMY

        /// <summary>
        /// Function to display players inventory
        /// </summary>
        /// <param name="display"></param>
        public void CheckInventory(ICharacterDisplay display, Player player, IItemDisplay itemDisplay, Monster? monster = null)
        {
            display.DisplayInventory(Inventory, player, itemDisplay, monster);
        }

        /// <summary>
        /// Virtual function to be used by subclasses to set variables when starting combat
        /// </summary>
        public virtual void StartCombat()
        {
            InCombat = true;
            MoveOneCooldown = 0;
            MoveTwoCooldown = 0;
            MoveThreeCooldown = 0;
        }

        /// <summary>
        /// Virtual function to be used by subclasses to change variables when ending a turn
        /// </summary>
        public virtual void EndTurn()
        {
            if (MoveOneCooldown > 0) { MoveOneCooldown -= 1; }
            if (MoveTwoCooldown > 0) { MoveTwoCooldown -= 1; }
            if (MoveThreeCooldown > 0) { MoveThreeCooldown -= 1; }
        }

        /// <summary>
        /// Function to reduce an amount of health from <see cref="CurrentHealth"/>
        /// </summary>
        /// <param name="damage">Amount to reduce from health</param>
        public void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
        }
    }
}
