using _1260_Adventure_Game.ItemTools;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    /// <summary>
    /// Contains fields and methods to randomly generate a maze of a random size
    /// </summary>
    internal class Maze
    {
        int _maxDepth;

        /// <summary>
        /// Int representing width of the maze
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// Int representing height of the maze
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// Int representing player X coordinate
        /// </summary>
        public int PlayerX { get; set; } = 1;

        /// <summary>
        /// Int representing player Y coordinate
        /// </summary>
        public int PlayerY { get; set; } = 0;

        /// <summary>
        /// 2D <see cref="MazeTile"/> list that determines the layout of the maze
        /// </summary>
        public List<List<MazeTile>> MazeLayout { get; set; }

        /// <summary>
        /// 2d array of movement directions to take when generating maze
        /// </summary>
        int[][] _directions = new int[4][]
        {
            new int[] {0, 2}, // right
            new int[] {0, -2}, // left
            new int[] {-2, 0}, // up
            new int[] {2, 0}, // down
        };

        Random rand = new Random();

        /// <summary>
        /// Constructs Maze as 2D <see cref="MazeTile"/> List with random layout and size
        /// </summary>
        public Maze()
        {
            float tilePercent = 0;
            MazeLayout = InitializeMaze();

            // ensures maze is properly filled in
            while (tilePercent < 0.40) // expected open tile % should be around .46 - .44
            {
                GenerateMaze(1, 1);

                MazeLayout[0][1].Sprite = 'S';

                // find deepest tile and make it the exit
                int maxDepth = -1;
                int deepX = -1, deepY = -1;

                int openCount = 0; // # of open tiles on the maze

                for (int i = 0; i < Height; i++)
                {
                    for (int j = 0; j < Width; j++)
                    {
                        if (MazeLayout[i][j].Depth > maxDepth)
                        {
                            maxDepth = MazeLayout[i][j].Depth;
                            deepX = i;
                            deepY = j;
                        }

                        if (MazeLayout[i][j].Sprite == ' ')
                            openCount++;
                    }
                }

                tilePercent = (float) openCount / (Height * Width);
                MazeLayout[deepX][deepY].Sprite = 'E';
                _maxDepth = maxDepth;
            }

            PopulateMaze(MazeLayout);
            MazeLayout[PlayerY][PlayerX].HasPlayer = true;
        }

        /// <summary>
        /// Generates blank maze layout with random width and height
        /// </summary>
        private List<List<MazeTile>> InitializeMaze()
        {
            List<List<MazeTile>> output = [];
            Width = rand.Next(21, 26) * 2 - 1; // 41 - 51
            Height = rand.Next(11, 17) * 2 - 1; // 21 - 33

            // initialize blank maze
            for (int i = 0; i < Height; i++)
            {
                List<MazeTile> row = [];
                for (int j = 0; j < Width; j++)
                {
                    row.Add(new MazeTile());
                }

                output.Add(row);
            }

            return output;
        }
        
        /// <summary>
        /// Shuffles directions for random movement when generating maze
        /// </summary>
        private void ShuffleDirections() // Fisher-Yates shuffle - I DID NOT COME UP WITH THIS
        {
            for (int i = _directions.Length - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                var temp = _directions[i];

                _directions[i] = _directions[j];
                _directions[j] = temp;
            }
        }

        /// <summary>
        /// Updates blank maze to be a randomized maze layout
        /// </summary>
        /// <param name="x">X coordinate on grid</param>
        /// <param name="y">Y coordinate on grid</param>
        /// <param name="maze">Blank maze</param>
        /// <returns>Randomized maze layout</returns>
        private void GenerateMaze(int x, int y, int depth = 0) // DFS algorithm - I DID NOT COME UP WITH THIS, chatgpt is my guy (FOR RESEARCH AND LEARNING)
        {
            MazeLayout[x][y].Sprite = ' ';
            MazeLayout[x][y].IsWall = false;
            MazeLayout[x][y].Depth = depth;

            ShuffleDirections();

            bool isDeadEnd = true;

            foreach(var direction in _directions)
            {
                int nextX = x + direction[0], nextY = y + direction[1]; // Location of next cell
                int wallX = x + direction[0] / 2, wallY = y + direction[1] / 2; // Location of wall inbetween, to be replaced

                // if inbounds and is a wall
                if (nextX > 0 && nextX < Height - 1 && nextY > 0 && nextY < Width - 1 && MazeLayout[nextX][nextY].Sprite == '█')
                {
                    isDeadEnd = false;

                    MazeLayout[wallX][wallY].Sprite = ' ';
                    MazeLayout[wallX][wallY].IsWall = false;
                    MazeLayout[wallX][wallY].Depth = depth + 1;
                    GenerateMaze(nextX, nextY, depth + 1); // recursion
                }
            }

            // If tile is a deadend, increase depth by one and mark as deadend
            if (isDeadEnd)
            {
                MazeLayout[x][y].Depth += 1;
                MazeLayout[x][y].IsDeadEnd = true;
            }
        }

        /// <summary>
        /// Places object randomly in specified depth
        /// </summary>
        /// <param name="maze">Maze for objected to be placed in</param>
        /// <param name="minDepth">Minimum depth for the object</param>
        /// <param name="maxDept">Maximum depth for the object</param>
        private void PlaceMazeObject(List<List<MazeTile>> maze, int minDepth, int maxDepth, string type, Item? item = null, Monster? monster = null)
        {
            List<MazeTile> validTiles = new List<MazeTile>();

            foreach (var row in maze)
            {
                foreach (var tile in row)
                {
                    if (!tile.IsWall && tile.Sprite == ' ' && tile.Depth >= minDepth && tile.Depth <= maxDepth)
                    {
                        validTiles.Add(tile);
                    }
                }
            }

            if (validTiles.Count > 0)
            {
                MazeTile randomTile = validTiles[rand.Next(validTiles.Count)];

                if (type == "item")
                {
                    randomTile.ItemContainer = item;
                    randomTile.Sprite = '?';
                }

                if (type == "upgrade")
                {
                    randomTile.UpgradeContainer = item;
                    randomTile.Sprite = '?';
                }

                if (type == "monster")
                {
                    randomTile.MonsterContainer = monster;
                    randomTile.Sprite = 'M';
                }
            }
        }

        /// <summary>
        /// Function to populate maze with items and monsters
        /// </summary>
        /// <param name="maze">Generated maze to be populated</param>
        private void PopulateMaze(List<List<MazeTile>> maze)
        {
            // difficulty ranges by thirds
            int easyDepth = _maxDepth / 3;
            int mediumDepth = 2 * (_maxDepth / 3);
            int hardDepth = _maxDepth - 2;

            var items = new List<(Item item, int minDepth, int maxDepth)> // chatgpt helped with item format
            {
                (new HealthPotion(), 1, easyDepth),
                (new HealthPotion(), 1, easyDepth),
                (new HealthPotion(), easyDepth + 1, mediumDepth),
                (new HealthPotion(), mediumDepth + 1, hardDepth),
                (new HealthPotion(), mediumDepth + 1, hardDepth),
                
                (new SuperHealthPotion(), easyDepth + 1, mediumDepth),
                (new SuperHealthPotion(), mediumDepth + 1, hardDepth),
                (new SuperHealthPotion(), mediumDepth + 1, hardDepth),

                (new Flashbomb(), 1, easyDepth),
                (new Flashbomb(), easyDepth + 1, mediumDepth),
                (new Flashbomb(), easyDepth + 1, mediumDepth)
            };

            var upgrades = new List<(Item item, int minDepth, int maxDepth)>
            {
                (new WeaponUpgrade(), 1, easyDepth),
                (new WeaponUpgrade(), 1, easyDepth),
                (new WeaponUpgrade(), easyDepth + 1, mediumDepth),
                (new WeaponUpgrade(), easyDepth + 1, mediumDepth),
                (new WeaponUpgrade(), mediumDepth + 1, hardDepth),
                (new WeaponUpgrade(), mediumDepth + 1, hardDepth),

                (new WeaponUpgrade(), 1, easyDepth),
                (new HealthUpgrade(), easyDepth + 1, mediumDepth),
                (new HealthUpgrade(), easyDepth + 1, mediumDepth),
                (new HealthUpgrade(),  mediumDepth + 1, hardDepth),

                (new Trap(), 1, hardDepth),
                (new Trap(), 1 , hardDepth)
            };

            var monsters = new List<(Monster monster, int minDepth, int maxDepth)>
            {
                // easy monsters
                (new Kulu_Ya_Ku(), 1, easyDepth),
                (new Yian_Kut_Ku(), 1, easyDepth),
                (new Paolumu(), 1, easyDepth),

                // medium monsters
                (new Rathian(), easyDepth + 1, mediumDepth),
                (new Anjanath(), easyDepth + 1, mediumDepth),
                (new Zamtrios(), easyDepth + 1, mediumDepth),

                // hard monsters
                (new Arkveld(), mediumDepth + 1, hardDepth),
                (new Alatreon(), mediumDepth + 1, hardDepth),
                (new Fatalis(), mediumDepth + 1, hardDepth)
            };

            foreach (var (item, minDepth, maxDepth) in items)
            {
                PlaceMazeObject(maze, minDepth, maxDepth, "item", item: item);
            }

            foreach (var (item, minDepth, maxDepth) in upgrades)
            {
                PlaceMazeObject(maze, minDepth, maxDepth, "upgrade", item: item);
            }

            foreach (var (monster, minDepth, maxDepth) in monsters)
            {
                PlaceMazeObject(maze, minDepth, maxDepth, "monster", monster: monster);
            }
        }

        /// <summary>
        /// Method to check a mazetile for monsters or items and execute necessary logic
        /// </summary>
        /// <param name="tile"></param>
        public void CheckMazeObjects(MazeTile tile, Player player, ICombatDisplay display, ICharacterDisplay charDisplay, IItemDisplay itemDisplay)
        {
            if (tile.ItemContainer != null)
            {
                player.Inventory.Add(tile.ItemContainer);
                itemDisplay.DisplayAddInventoryText(tile.ItemContainer.AddInventoryText);

                // remove item
                tile.ItemContainer = null;
                tile.Sprite = ' ';
                tile.FadeValue = 5;

                display.WipeScreen();
            }

            if (tile.UpgradeContainer != null)
            {
                tile.UpgradeContainer.Effect(player, itemDisplay);

                // remove item
                tile.UpgradeContainer = null;
                tile.Sprite = ' ';
                tile.FadeValue = 5;

                display.WipeScreen();
            }

            if (tile.MonsterContainer != null)
            {
                CombatSystem.Combat(player, tile.MonsterContainer, display, charDisplay);

                // remove monster
                tile.MonsterContainer = null;
                tile.Sprite = ' ';
                tile.FadeValue = 5;

                display.WipeScreen();
            }

            if (tile.Sprite == 'E')
                charDisplay.WinGame();
        }

        /// <summary>
        /// Updates player position to give X and Y coordinates
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void UpdatePlayerPosition(int x, int y)
        {
            MazeLayout[PlayerY][PlayerX].HasPlayer = false;

            PlayerY = y;
            PlayerX = x;

            MazeLayout[PlayerY][PlayerX].HasPlayer = true;
        }
    }
}
