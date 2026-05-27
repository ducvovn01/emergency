using System;
using System.Collections.Generic;
using System.Linq;
using SwinAdventure;

namespace MainProgram
{
    class MainClass
    {
        public static void Main(string[] args)
        {
            Location townhall = new Location(new string[] { "townhall", "city hall" }, "Town Hall", "A large building in the center of the city");
            Location forest = new Location(new string[] { "forest", "woods" }, "Forest", "A dense forest with trees and plants");

            Player _testPlayer;
            _testPlayer = new Player("Kieran", "105739480");

            Item sword = new Item(new string[] { "sword" }, "a bronze sword", "A sharp bronze sword left by a warrior.");
            Item shield = new Item(new string[] { "shield" }, "a wooden shield", "A sturdy wooden shield.");

            townhall.Inventory.Put(sword);
            townhall.Inventory.Put(shield);

            SwinAdventure.Path northPath = new SwinAdventure.Path(
                new string[] { "north", "n" }, 
                "north path", 
                "A narrow muddy path leading north into the dark woods.", 
                forest
            );

            townhall.AddPath(northPath);

            SwinAdventure.Path southPath = new SwinAdventure.Path(
                new string[] { "south", "s" }, 
                "south path", 
                "A clear gravel path leading back south to the town hall.", 
                townhall
            );

            forest.AddPath(southPath);

            Console.WriteLine(_testPlayer.AreYou("me"));
            Console.WriteLine(_testPlayer.AreYou("inventory"));

            List<IHaveInventory> myContainers = new List<IHaveInventory>();
            myContainers.Add(_testPlayer);

            Bag _testToolBag = new Bag(new string[] { "bag", "tool" }, "Tools Bag", "A bag that contains tools");
            Bag _testBag1 = new Bag(new string[] { "bag", "backpack", "rucksack" }, "Backpack", "A bag that can be used as a backpack");
            Bag _testBag2 = new Bag(new string[] { "bag" }, "Sack", "A bag that can be used as a sack");
            Bag _testBag3 = new Bag(new string[] { "bag", "pouch", "pocket" }, "Pouch", "A bag that can be used as a pouch");
            Bag _testBag4 = new Bag(new string[] { "bag", "satchel", "briefcase" }, "Satchel", "A bag that can be used as a satchel");
            Item _testItem2 = new Item(new string[] { "stew", "beef" }, "A Beef Stew", "A hearty beef stew");

            _testToolBag.Inventory.Put(_testItem2);
            _testPlayer.Inventory.Put(_testToolBag);
        
            myContainers.Add(_testToolBag);
            myContainers.Add(_testBag1);
            myContainers.Add(_testBag2);
            myContainers.Add(_testBag3);
            myContainers.Add(_testBag4);

            var sortedContainers = myContainers.OfType<Bag>().OrderBy(bag => bag.IdentifierCount).ToList();
            
            foreach (Bag bag in sortedContainers)
            {
                Console.WriteLine($"Bag: {bag.ShortDescription}, Identifier Count: {bag.IdentifierCount}");
            }

            foreach(IHaveInventory container in myContainers){
                if(container is Bag){
                    Bag bag = (Bag)container;
                }
                if(container is Player){
                    Console.WriteLine("This is a player");
                    Player player = (Player)container;
                }
            }

            _testPlayer.Location = townhall;

            StreamWriter writer = new StreamWriter("TestPlayer.txt");
            try {
                _testPlayer.SaveTo(writer);
            }
            finally
            {
                writer.Close();
            }
            
            if (!File.Exists("Test.txt")) { File.Create("Test.txt").Close(); }

            StreamReader reader = new StreamReader("Test.txt");
            try {
                _testPlayer.LoadFrom(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                reader.Close();
            }

            bool finished = false;
            
            LookCommand lookCmd = new LookCommand(new string[] { "look", "examine" });
            MoveCommand moveCmd = new MoveCommand(new string[] { "move", "go", "head", "leave" });

            List<string> lookCommandHistory = new List<string>();
            string lookCommandHistoryFile = "LookCommandHistory.txt";

            Console.WriteLine("\n=== COMMAND TEST (look, go north, exit) ===");
            Console.WriteLine(_testPlayer.Location.FullDescription);

            while (!finished)
            {
                Console.Write("\nCommand -> ");
                string command = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(command))
                {
                    continue;
                }

                if (command.ToLower() == "exit")
                {
                    finished = true;
                    break;
                }

                string[] commandWords = command
                    .Replace('-', ' ')
                    .ToLowerInvariant()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (commandWords.Length == 0) continue;

                string baseCommand = commandWords[0];

                if (lookCmd.AreYou(baseCommand))
                {
                    lookCommandHistory.Add(command);
                    Console.WriteLine(lookCmd.Execute(_testPlayer, commandWords));
                }
                else if (moveCmd.AreYou(baseCommand))
                {
                    Console.WriteLine(moveCmd.Execute(_testPlayer, commandWords));
                }
                else
                {
                    Console.WriteLine("I don't understand that command.");
                }
            }

            File.WriteAllLines(lookCommandHistoryFile, lookCommandHistory);

            Console.WriteLine("\nLook command history:");
            foreach (string lookCommand in File.ReadAllLines(lookCommandHistoryFile))
            {
                Console.WriteLine(lookCommand);
            }
        }
    }
}