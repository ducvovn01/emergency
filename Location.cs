using SwinAdventure;

namespace SwinAdventure {
    public class Location : GameObject {
        private Inventory _inventory;
        private List<Path> _paths = new List<Path>();

        public Location (string[] ids, string name, string desc) : base(ids, name, desc) {
            _inventory = new Inventory();
        }
        public Inventory Inventory {
            get {
                return _inventory;
            }
        }
        public void AddPath(Path p)
        {
            _paths.Add(p);
        }
        public Path GetPath(string direction)
        {
            foreach (Path p in _paths)
            {
                if (p.AreYou(direction))
                {
                    return p;
                }
            }
            return null;
        }
        public GameObject Locate  (string id) {
            if (AreYou(id)) {
                return this;
            }
            else {
                return Inventory.Fetch(id);
            }
        }
        public override string FullDescription {
            get {
                string nameDescription = "an unknown location";
                string inventoryDescription;

                if (nameDescription != null && nameDescription != "") {
                    nameDescription = Name;
                }
                else {
                    nameDescription = "an unknown location";
                }
                if (_inventory != null && _inventory.ItemList != null) {
                    inventoryDescription = _inventory.ItemList;
            } else {
                inventoryDescription = "no items are in this location";
            }

            return "You are in " + nameDescription + ". " + base.FullDescription + "\n Here, you can see: \n" + inventoryDescription;
            }
        }
    }
}