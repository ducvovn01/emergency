using System.Collections.Generic;
namespace SwinAdventure
{
    public class IdentifiableObject
    {
        private List<string> _identifiers;
        public void AddIdentifier(string id)
        {
            _identifiers.Add(id.ToLower());
        }
        public IdentifiableObject(string[] idents)
        {
            _identifiers = new List<string>();
            foreach (string s in idents)
            {
                AddIdentifier(s.ToLower());
            }
        }
        

        public void RemoveIdentifier(string id)
        {
            _identifiers.Remove(id.ToLower());
        }
        public string FirstID
        {
            get
            {
                if (_identifiers.Count > 0)
                {
                    return _identifiers[0];
                }
                else
                {
                    return "";
                }
            }
        }
        public int IdentifierCount
        {
            get
            {
                return _identifiers.Count;
            }
        }
        public bool AreYou (string id)
        {
            return _identifiers.Contains(id.ToLower());
        }
        public void PrivilegeEscalation(string pin)
        {
            if (pin == "9480")
            {
                _identifiers[0] = "001";
            }
        }
    }
}