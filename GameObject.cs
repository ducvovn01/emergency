using System;
using System.IO;
namespace SwinAdventure
{
    public abstract class GameObject : IdentifiableObject
    {
        private string _description;
        private string _name;
        public GameObject (string[] idents, string name, string desc) : base (idents)
        {
            //Code goes here
            _name = name;
            _description = desc;
        }
       
        public string Name
        {
            get
            {
                return _name;
            }
        }
        public string ShortDescription
        {
            get
            {
                return _description;
            }
        }
        public virtual string FullDescription {
            get
            {
                return _description;
            }
        }
        public virtual void SaveTo (StreamWriter writer)
        {
            writer.WriteLine(_name);
            writer.WriteLine(_description);
        }


        public virtual void LoadFrom (StreamReader reader)
        {
            _name = reader.ReadLine();
            _description = reader.ReadLine();
        }
    }
}