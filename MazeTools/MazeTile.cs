using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    /// <summary>
    /// Holds data for this tile of the maze
    /// </summary>
    internal class MazeTile
    {
        /// <summary>
        /// Int representing distance from the start of the maze
        /// </summary>
        public int Depth { get; set; }
        
        /// <summary>
        /// Char reprenting this sprite when displayed
        /// </summary>
        public char Sprite { get; set; }

        /// <summary>
        /// Bool representing if a maze tile is a wall or not
        /// </summary>
        public bool IsWall { get; set; }

        /// <summary>
        /// A bool representing if this tile of the maze is a deadend or not
        /// </summary>
        public bool IsDeadEnd { get; set; }

        /// <summary>
        /// An int representing if the fade of this tile when displayed
        /// </summary>
        public int FadeValue { get; set; }

        /// <summary>
        /// A bool representing if this tile of the maze has a player or not
        /// </summary>
        public bool HasPlayer { get; set; }

        /// <summary>
        /// A nullable Monster property for containing monster objects
        /// </summary>
        public Monster? MonsterContainer { get; set; }

        /// <summary>
        /// A nullable Item property for containing item objects
        /// </summary>
        public Item? ItemContainer { get; set; }

        /// <summary>
        /// A nullable item property for containing upgrade item objects
        /// </summary>
        public Item? UpgradeContainer { get; set; }

        /// <summary>
        /// Initializes tile with depth of 0 and sprite of '#'
        /// </summary>
        public MazeTile()
        {
            Depth = 0;
            Sprite = '█';
            IsDeadEnd = false;
            IsWall = true;
            FadeValue = 5;
        }

        /// <summary>
        /// Initializes maze with specified depth and sprite
        /// </summary>
        /// <param name="depth">Int representing distance from the start of the maze</param>
        /// <param name="sprite">Char representing this sprite when displayed</param>
        public MazeTile(int depth, char sprite)
        {
            Depth = depth;
            Sprite = sprite;
        }
    }
}
