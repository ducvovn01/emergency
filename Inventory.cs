
namespace SwinAdventure
{
    public class Inventory
    {
        private List <Item> _items;
        public Inventory ()
        {
            _items = new List<Item>();
        }
        public void Put (Item itm)
        {
            _items.Add(itm);
        }
        
        public Item Take (string id)
        {
            Item found_item = Fetch(id);
            if (found_item != null)
            {
                _items.Remove(found_item);
            }
            return null;
        }
        public Item Fetch (string id)
        {
            foreach (Item item in _items)
            {
                if (item.AreYou(id)) {
                    return item;
                }
                
            }
            return null;
            
        }
        public string ItemList
        {
            get
            {
                string itemLists = "";
                List<string> ItemDescriptionList = new List<String>();
                foreach (Item item in _items)
                {
                    itemLists += item.Name + ", ";
                }
                
                if (itemLists.Length > 2)
                {
                    itemLists = itemLists.Substring(0, itemLists.Length - 2);
                }
                return itemLists;
            }
        }
        public bool HasItem (string id)
        {
            return Fetch(id) != null;
        }
        public void RemoveItem (Item itm)
        {
            _items.Remove(itm);
        }
        
    }
}