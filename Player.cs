using System;
using System.IO;
using SwinAdventure;

namespace SwinAdventure
{
    public class Player : GameObject, IHaveInventory
    {
        private Inventory _inventory;
        private Location _location;
        public Player (string name, string desc) : base (new string[] {"me", "inventory"}, name, desc)
        {
            _inventory = new Inventory();
        }
        public Location Location {
            get {
                return _location;
            }
            set {
                _location = value;
            }
        }
        
        public  Inventory Inventory
        {
            get
            {
                return _inventory;
            }
        }
        public GameObject Locate (string id)
        {
            if (AreYou(id))
            {
                return this;
            }
            else
            {
                return Inventory.Fetch(id);
            }
        }
        public override string FullDescription
        {
            get
            {
                return $"You are {Name} {base.FullDescription}\n" + "You are carrying:\n" + Inventory.ItemList;
            }
        }
        public override void SaveTo(StreamWriter writer)
        {
            base.SaveTo(writer);
            writer.WriteLine(_inventory.ItemList);
        }
        public override void LoadFrom (StreamReader reader)
        {
            base.LoadFrom(reader);
            string ItemDescriptionList = reader.ReadLine();

            Console.WriteLine ("Player Information");
            Console.WriteLine (Name);
            Console.WriteLine (FullDescription);
            Console.WriteLine (ItemDescriptionList);

        }
        
    }
}