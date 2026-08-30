using System.Numerics;
using System;

namespace _1260_Adventure_Game
{
    internal class Program : IClassDisplay, ICombatDisplay, ISorcererDisplay, IMonsterDisplay, IItemDisplay
    {
        // IClassDisplay methods
        /// <summary>
        /// Returns an Int represeting selected move, or 0 if invalid
        /// </summary>
        /// <returns>Int representing selected move, or 0 if invalid</returns>
        public int MoveInput()
        {
            string? sInput = Console.ReadLine();
            int input;

            if (int.TryParse(sInput, out input) && input > 0 && input <= 4)
                return input;

            else if (sInput == "I")
                return -1; // if you type in -1 you should die

            else
                return 0;
        }

        /// <summary>
        /// Displays text for invalid inputs
        /// </summary>
        public void InputErrorDisplay()
        {
            Console.WriteLine("\nMake sure your input is valid!");
        }

        /// <summary>
        /// Displays text for moves that are on cooldown
        /// </summary>
        /// <param name="turns"></param>
        public void DisplayOnCooldownText()
        {
            Console.WriteLine($"\nThis move is on cooldown!");
        }

        /// <summary>
        /// Displays text indicating the ultimate is ready yet
        /// </summary>
        public void DisplayUltimateNotReadyText()
        {
            Console.WriteLine("\nYour Ultimate move isn't ready yet!");
        }

        /// <summary>
        /// Displays text for winning the game via writeline
        /// </summary>
        public void WinGame()
        {
            Console.Clear();
            Console.WriteLine(@"                                                                                                                                                                                                                                                                                            
YYYYYYY       YYYYYYY     OOOOOOOOO     UUUUUUUU     UUUUUUUU     WWWWWWWW                           WWWWWWWWIIIIIIIIIINNNNNNNN        NNNNNNNN
Y:::::Y       Y:::::Y   OO:::::::::OO   U::::::U     U::::::U     W::::::W                           W::::::WI::::::::IN:::::::N       N::::::N
Y:::::Y       Y:::::Y OO:::::::::::::OO U::::::U     U::::::U     W::::::W                           W::::::WI::::::::IN::::::::N      N::::::N
Y::::::Y     Y::::::YO:::::::OOO:::::::OUU:::::U     U:::::UU     W::::::W                           W::::::WII::::::IIN:::::::::N     N::::::N
YYY:::::Y   Y:::::YYYO::::::O   O::::::O U:::::U     U:::::U       W:::::W           WWWWW           W:::::W   I::::I  N::::::::::N    N::::::N
   Y:::::Y Y:::::Y   O:::::O     O:::::O U:::::D     D:::::U        W:::::W         W:::::W         W:::::W    I::::I  N:::::::::::N   N::::::N
    Y:::::Y:::::Y    O:::::O     O:::::O U:::::D     D:::::U         W:::::W       W:::::::W       W:::::W     I::::I  N:::::::N::::N  N::::::N
     Y:::::::::Y     O:::::O     O:::::O U:::::D     D:::::U          W:::::W     W:::::::::W     W:::::W      I::::I  N::::::N N::::N N::::::N
      Y:::::::Y      O:::::O     O:::::O U:::::D     D:::::U           W:::::W   W:::::W:::::W   W:::::W       I::::I  N::::::N  N::::N:::::::N
       Y:::::Y       O:::::O     O:::::O U:::::D     D:::::U            W:::::W W:::::W W:::::W W:::::W        I::::I  N::::::N   N:::::::::::N
       Y:::::Y       O:::::O     O:::::O U:::::D     D:::::U             W:::::W:::::W   W:::::W:::::W         I::::I  N::::::N    N::::::::::N
       Y:::::Y       O::::::O   O::::::O U::::::U   U::::::U              W:::::::::W     W:::::::::W          I::::I  N::::::N     N:::::::::N
       Y:::::Y       O:::::::OOO:::::::O U:::::::UUU:::::::U               W:::::::W       W:::::::W         II::::::IIN::::::N      N::::::::N
    YYYY:::::YYYY     OO:::::::::::::OO   UU:::::::::::::UU                 W:::::W         W:::::W          I::::::::IN::::::N       N:::::::N
    Y:::::::::::Y       OO:::::::::OO       UU:::::::::UU                    W:::W           W:::W           I::::::::IN::::::N        N::::::N
    YYYYYYYYYYYYY         OOOOOOOOO           UUUUUUUUU                       WWW             WWW            IIIIIIIIIINNNNNNNN         NNNNNNN
");
            Console.WriteLine("Press anything to quit");

            Console.ReadKey(true);
            Environment.Exit(0);
        }

        // IDisplay methods
        /// <summary>
        /// Displays UI on screen via writeline
        /// </summary>
        /// <param name="sprite">Text depicting monster</param>
        public void UIDisplay(Monster monster, Player player)
        {
            Console.WriteLine(monster.Sprite);
            Console.WriteLine($"---------- {monster.Name} ----------");
            Console.WriteLine($"ENEMY HP: {monster.CurrentHealth}/{monster.MaxHealth}   YOUR HP: {player.CurrentHealth}/{player.MaxHealth}");
        }

        /// <summary>
        /// Uses <see cref="Console.Clear"/> to clear screen
        /// </summary>
        public void WipeScreen()
        {
            Console.Clear();
        }

        /// <summary>
        /// Displays text for the player winning
        /// </summary>
        public void PlayerWinDisplay()
        {
            Console.WriteLine("\nYou slayed the monster! Press anything to continue.");
            Console.ReadKey(true);
        }

        /// <summary>
        /// Displays text for the player losing
        /// </summary>
        public void PlayerLoseDisplay()
        {
            Console.Clear();
            Console.WriteLine(
                @"
YYYYYYY       YYYYYYY     OOOOOOOOO     UUUUUUUU     UUUUUUUU     DDDDDDDDDDDDD      IIIIIIIIIIEEEEEEEEEEEEEEEEEEEEEEDDDDDDDDDDDDD        
Y:::::Y       Y:::::Y   OO:::::::::OO   U::::::U     U::::::U     D::::::::::::DDD   I::::::::IE::::::::::::::::::::ED::::::::::::DDD     
Y:::::Y       Y:::::Y OO:::::::::::::OO U::::::U     U::::::U     D:::::::::::::::DD I::::::::IE::::::::::::::::::::ED:::::::::::::::DD   
Y::::::Y     Y::::::YO:::::::OOO:::::::OUU:::::U     U:::::UU     DDD:::::DDDDD:::::DII::::::IIEE::::::EEEEEEEEE::::EDDD:::::DDDDD:::::D  
YYY:::::Y   Y:::::YYYO::::::O   O::::::O U:::::U     U:::::U        D:::::D    D:::::D I::::I    E:::::E       EEEEEE  D:::::D    D:::::D 
   Y:::::Y Y:::::Y   O:::::O     O:::::O U:::::D     D:::::U        D:::::D     D:::::DI::::I    E:::::E               D:::::D     D:::::D
    Y:::::Y:::::Y    O:::::O     O:::::O U:::::D     D:::::U        D:::::D     D:::::DI::::I    E::::::EEEEEEEEEE     D:::::D     D:::::D
     Y:::::::::Y     O:::::O     O:::::O U:::::D     D:::::U        D:::::D     D:::::DI::::I    E:::::::::::::::E     D:::::D     D:::::D
      Y:::::::Y      O:::::O     O:::::O U:::::D     D:::::U        D:::::D     D:::::DI::::I    E:::::::::::::::E     D:::::D     D:::::D
       Y:::::Y       O:::::O     O:::::O U:::::D     D:::::U        D:::::D     D:::::DI::::I    E::::::EEEEEEEEEE     D:::::D     D:::::D
       Y:::::Y       O:::::O     O:::::O U:::::D     D:::::U        D:::::D     D:::::DI::::I    E:::::E               D:::::D     D:::::D
       Y:::::Y       O::::::O   O::::::O U::::::U   U::::::U        D:::::D    D:::::D I::::I    E:::::E       EEEEEE  D:::::D    D:::::D 
       Y:::::Y       O:::::::OOO:::::::O U:::::::UUU:::::::U      DDD:::::DDDDD:::::DII::::::IIEE::::::EEEEEEEE:::::EDDD:::::DDDDD:::::D  
    YYYY:::::YYYY     OO:::::::::::::OO   UU:::::::::::::UU       D:::::::::::::::DD I::::::::IE::::::::::::::::::::ED:::::::::::::::DD   
    Y:::::::::::Y       OO:::::::::OO       UU:::::::::UU         D::::::::::::DDD   I::::::::IE::::::::::::::::::::ED::::::::::::DDD     
    YYYYYYYYYYYYY         OOOOOOOOO           UUUUUUUUU           DDDDDDDDDDDDD      IIIIIIIIIIEEEEEEEEEEEEEEEEEEEEEEDDDDDDDDDDDDD   
");
            Console.WriteLine("Press anything to close the game");
            Console.ReadKey(true);

            Environment.Exit(0);
        }

        // ISorcererDisplay methods
        /// <summary>
        /// Displays sorcerer movelist via writeline 
        /// </summary>
        /// <param name="sorcerer"></param>
        public void SorcererMoveDisplay(Sorcerer sorcerer)
        {
            Console.WriteLine("\n----- MOVES -----      --- FUSIONS ---");

            if (sorcerer.FireFusion)
                Console.WriteLine("1. Flame Burst         INFERNO SURGE");
            else
                Console.WriteLine("1. Flame Burst");

            if (sorcerer.IceFusion)
                Console.WriteLine("2. Frost Bolt          FROSTFIRE");
            else
                Console.WriteLine("2. Frost Bolt");

            if (sorcerer.ThunderFusion)
                Console.WriteLine("3. Shockwave           ICESPARK");
            else
                Console.WriteLine("3. Shockwave");

            if (sorcerer.FireFusion && sorcerer.IceFusion && sorcerer.ThunderFusion)
                Console.WriteLine("4. Elemental Convergence (READY)");
            else
                Console.WriteLine("4. Elemental Convergence");

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine($"Cooldowns: Flame Burst {sorcerer.MoveOneCooldown}, Frost Bolt {sorcerer.MoveTwoCooldown}, Shockwave {sorcerer.MoveThreeCooldown}");

            Console.WriteLine("\nType 1 - 4 to use your moves or \"I\" to you use your inventory");
        }

        /// <summary>
        /// Displays text describing the Sorcerer's fire move
        /// </summary>
        /// <param name="damage"></param>
        public void DisplayMoveFireAttack(int damage)
        {
            Console.WriteLine($"\nA surge of fire engulfs the enemy, dealing {damage} damage with a fiery explosion! Press anything to continue.");
            Console.ReadKey(true);
        }

        /// <summary>
        /// Displays text describing the Sorcerer's ice move
        /// </summary>
        /// <param name="damage"></param>
        public void DisplayMoveIceAttack(int damage)
        {
            Console.WriteLine($"\nA shard of ice flies towards the enemy, striking them for {damage} damage and chilling their resolve! Press anything to continue.");
            Console.ReadKey(true);
        }

        /// <summary>
        /// Displays text describing the Sorcerer's thunder move
        /// </summary>
        /// <param name="damage"></param>
        public void DisplayMoveThunderAttack(int damage)
        {
            Console.WriteLine($"\nA powerful surge of electricity crashes into the enemy, dealing {damage} damage! Press anything to continue.");
            Console.ReadKey(true);
        }

        /// <summary>
        /// Displays text describing the Sorcerer's Ultimate move
        /// </summary>
        /// <param name="damage"></param>
        public void DisplayMoveSorcUltimate(int damage)
        {
            Console.WriteLine($"\nA cataclysmic eruption of elemental energy engulfs the enemy, dealing a devastating {damage} damage! Press anything to continue.");
            Console.ReadKey(true);
        }

        // IMonsterDisplay methods
        /// <summary>
        /// Displays monster attack text via writeline
        /// </summary>
        /// <param name="damage"></param>
        public void DisplayAttack(int damage)
        {
            Console.WriteLine($"\nThe monster hit for {damage} Damage! Press anything to continue.");
            Console.ReadKey(true);
        }

        /// <summary>
        /// Displays monster stun duration via writeline
        /// </summary>
        /// <param name="turns"></param>
        public void DisplayStun(int turns)
        {
            Console.WriteLine($"\nThe monster is stunned for {turns} turn(s)! Press anything to continue");
            Console.ReadKey(true);
        }

        // IItemDisplay methods
        /// <summary>
        /// Displays item text via writeline
        /// </summary>
        /// <param name="item"></param>
        public void DisplayItemText(string itemText)
        {
            Console.WriteLine($"\n{itemText} Press anything to continue");
            Console.ReadKey(true);
        }

        /// <summary>
        /// Displays item text when added to the inventory via writeline
        /// </summary>
        /// <param name="inventoryText"></param>
        public void DisplayAddInventoryText(string inventoryText)
        {
            Console.WriteLine($"\n{inventoryText} Press anything to continue");
            Console.ReadKey(true);
        }

        // IInventory
        /// <summary>
        /// Displays inventory via writeline
        /// </summary>
        /// <param name="items"></param>
        public void DisplayInventory(List<Item> items, Player player, IItemDisplay display, Monster? monster = null)
        {
            int input;

            while (true)
            {

                // Display
                Console.Clear();
                Console.WriteLine("--------- Inventory ---------");
                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {items[i].Name}");
                }

                if (items.Count == 0)
                    Console.WriteLine("\nYou have no items! Type 0 to leave.");

                else if (items.Count == 1)
                    Console.WriteLine("\nType 1 to use your item or 0 to leave.");

                else
                    Console.WriteLine($"\nType 1-{items.Count} to use your items or 0 to leave.");

                // Use items / Exit
                if (int.TryParse(Console.ReadLine(), out input))
                {
                    if (input == 0)
                        return;

                    else if (input <= items.Count && input > 0)
                    {
                        items[input - 1].Effect(player, display, monster);
                        items.Remove(items[input - 1]);

                        continue;
                    }
                }

                Console.WriteLine("\nMake sure your input is valid");
                continue;
            }
        }

        // Program methods
        /// <summary>
        /// Prints maze as text into the console
        /// </summary>
        public static void PrintMaze(Maze maze, Player player)
        {
            Console.SetCursorPosition(0, 0); // chatgpt clutch

            int visionRange = 3;
            int halfVision = visionRange / 2;

            for (int i = 0; i < maze.Height; i++)
            {
                for (int j = 0; j < maze.Width; j++)
                {
                    bool inVisionRadius =
                        (i >= maze.PlayerY - halfVision && i <= maze.PlayerY + halfVision) &&
                        (j >= maze.PlayerX - halfVision && j <= maze.PlayerX + halfVision);

                    if (inVisionRadius && maze.MazeLayout[i][j].IsWall)
                        maze.MazeLayout[i][j].FadeValue = 1;

                    if (maze.MazeLayout[i][j].IsWall || 
                        maze.MazeLayout[i][j].Sprite == 'E' || 
                        maze.MazeLayout[i][j].Sprite == '?' || 
                        maze.MazeLayout[i][j].Sprite == 'M')
                    {
                        int distance = Math.Max(
                            Math.Abs(maze.PlayerY - i),
                            Math.Abs(maze.PlayerX - j)
                        ) - halfVision;

                        switch (distance)
                        {
                            case 1:
                                if (maze.MazeLayout[i][j].FadeValue > 2)
                                    maze.MazeLayout[i][j].FadeValue = 2;
                                break;

                            case 2:
                                if (maze.MazeLayout[i][j].FadeValue > 3)
                                    maze.MazeLayout[i][j].FadeValue = 3;
                                break;

                            case 3:
                                if (maze.MazeLayout[i][j].FadeValue > 4)
                                    maze.MazeLayout[i][j].FadeValue = 4;
                                break;
                        }
                    }

                    if (maze.MazeLayout[i][j].HasPlayer) // player
                        Console.Write('@');

                    else if (maze.MazeLayout[i][j].Sprite == 'S') // start
                        Console.Write('S');

                    else if (maze.MazeLayout[i][j].Sprite == 'E' && maze.MazeLayout[i][j].FadeValue < 5) // exit
                        Console.Write('E');

                    else if (maze.MazeLayout[i][j].ItemContainer != null && maze.MazeLayout[i][j].FadeValue < 5) // item
                        Console.Write('?');

                    else if (maze.MazeLayout[i][j].UpgradeContainer != null && maze.MazeLayout[i][j].FadeValue < 5) // upgrade/item
                        Console.Write('?');

                    else if (maze.MazeLayout[i][j].MonsterContainer != null && maze.MazeLayout[i][j].FadeValue < 5) // monster
                        Console.Write('M');

                    else if (inVisionRadius && maze.MazeLayout[i][j].IsWall || maze.MazeLayout[i][j].FadeValue == 1)
                        Console.Write('█');

                    else if (maze.MazeLayout[i][j].FadeValue == 2)
                        Console.Write('▓');

                    else if (maze.MazeLayout[i][j].FadeValue == 3)
                        Console.Write('▒');

                    else if (maze.MazeLayout[i][j].FadeValue == 4)
                        Console.Write('░');

                    else
                        Console.Write(' ');
                }

                Console.WriteLine();
            }

            Console.WriteLine("------------------------------");
            Console.WriteLine($"HP: {player.CurrentHealth}/{player.MaxHealth} ATK: {player.Damage}");
            Console.WriteLine("Use WASD or Arrow Keys to move - Type \"I\" to check your inventory");
        }

        /// <summary>
        /// Method to check a mazetile for monsters or items and execute necessary logic
        /// </summary>
        /// <param name="tile"></param>
        public static void CheckMazeObjects(MazeTile tile, Player player, ICombatDisplay display, ICharacterDisplay charDisplay, IItemDisplay itemDisplay)
        {
            if (tile.ItemContainer != null)
            {
                tile.ItemContainer.Effect(player, itemDisplay);

                // remove item
                tile.ItemContainer = null;
                tile.Sprite = ' ';
                tile.FadeValue = 5;
            }

            if (tile.MonsterContainer != null)
            {
                CombatSystem.Combat(player, tile.MonsterContainer, display, charDisplay);

                // remove monster
                tile.MonsterContainer = null;
                tile.Sprite = ' ';
                tile.FadeValue = 5;
            }

            if (tile.Sprite == 'E')
                return;
                //something
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Please play in fullscreen! Press anything to continue");
            Console.ReadKey(true);
            Console.Clear();

            Console.WriteLine(
                @"
 ____   _______  ___      _______    _______  ______   __   __  _______  __    _  _______  __   __  ______    _______    _______  _______  __   __  _______ 
|    | |       ||   |    |  _    |  |   _   ||      | |  | |  ||       ||  |  | ||       ||  | |  ||    _ |  |       |  |       ||   _   ||  |_|  ||       |
 |   | |____   ||   |___ | | |   |  |  |_|  ||  _    ||  |_|  ||    ___||   |_| ||_     _||  | |  ||   | ||  |    ___|  |    ___||  |_|  ||       ||    ___|
 |   |  ____|  ||    _  || | |   |  |       || | |   ||       ||   |___ |       |  |   |  |  |_|  ||   |_||_ |   |___   |   | __ |       ||       ||   |___ 
 |   | | ______||   | | || |_|   |  |       || |_|   ||       ||    ___||  _    |  |   |  |       ||    __  ||    ___|  |   ||  ||       ||       ||    ___|
 |   | | |_____ |   |_| ||       |  |   _   ||       | |     | |   |___ | | |   |  |   |  |       ||   |  | ||   |___   |   |_| ||   _   || ||_|| ||   |___ 
 |___| |_______||_______||_______|  |__| |__||______|   |___|  |_______||_|  |__|  |___|  |_______||___|  |_||_______|  |_______||__| |__||_|   |_||_______|

(Press anything to continue)
");
            Console.ReadKey(true);
            Console.Clear();

            Player player = new Sorcerer();
            Maze maze = new Maze();

            // all the displays
            ICharacterDisplay characterDisplay = new Program();
            IItemDisplay itemDisplay = new Program();
            ISorcererDisplay sorcDisplay = new Program();
            ICombatDisplay combatDisplay = new Program();

            IClassDisplay classDisplay;

            if (player is Sorcerer)
                classDisplay = sorcDisplay;

            while (true)
            {
                PrintMaze(maze, player);
                ConsoleKeyInfo key = Console.ReadKey(true);

                // up
                if ((key.Key == ConsoleKey.W || key.Key == ConsoleKey.UpArrow) && maze.PlayerY - 1 >= 0)
                {
                    if (!maze.MazeLayout[maze.PlayerY - 1][maze.PlayerX].IsWall)
                    {
                        maze.CheckMazeObjects(maze.MazeLayout[maze.PlayerY - 1][maze.PlayerX], player, combatDisplay, characterDisplay, itemDisplay);
                        maze.UpdatePlayerPosition(maze.PlayerX, maze.PlayerY - 1);
                    }
                }

                // down
                if ((key.Key == ConsoleKey.S || key.Key == ConsoleKey.DownArrow) && maze.PlayerY + 1 < maze.MazeLayout.Count)
                {
                    if (!maze.MazeLayout[maze.PlayerY + 1][maze.PlayerX].IsWall)
                    {
                        maze.CheckMazeObjects(maze.MazeLayout[maze.PlayerY + 1][maze.PlayerX], player, combatDisplay, characterDisplay, itemDisplay);
                        maze.UpdatePlayerPosition(maze.PlayerX, maze.PlayerY + 1);
                    }
                }

                // left
                if ((key.Key == ConsoleKey.A || key.Key == ConsoleKey.LeftArrow) && maze.PlayerX - 1 >= 0)
                {
                    if (!maze.MazeLayout[maze.PlayerY][maze.PlayerX - 1].IsWall)
                    {
                        maze.CheckMazeObjects(maze.MazeLayout[maze.PlayerY][maze.PlayerX - 1], player, combatDisplay, characterDisplay, itemDisplay);
                        maze.UpdatePlayerPosition(maze.PlayerX - 1, maze.PlayerY);
                    }
                }

                // right
                if ((key.Key == ConsoleKey.D || key.Key == ConsoleKey.RightArrow) && maze.PlayerX + 1 < maze.MazeLayout[0].Count)
                {
                    if (!maze.MazeLayout[maze.PlayerY][maze.PlayerX + 1].IsWall)
                    {
                        maze.CheckMazeObjects(maze.MazeLayout[maze.PlayerY][maze.PlayerX + 1], player, combatDisplay, characterDisplay, itemDisplay);
                        maze.UpdatePlayerPosition(maze.PlayerX + 1, maze.PlayerY);
                    }
                }

                // inventory
                if (key.Key == ConsoleKey.I)
                {
                    player.CheckInventory(characterDisplay, player, itemDisplay);
                    continue;
                }
            }
        }
    }
}