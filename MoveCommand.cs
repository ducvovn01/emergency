using System;

namespace SwinAdventure
{
    public class MoveCommand : Command
    {
        public MoveCommand(string[] ids) : base(ids)
        {
        }

        public override string Execute(Player p, string[] text)
        {
           
            text = string.Join(" ", text).ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (text.Length == 1)
            {
                return "Where do you want to move to?";
            }
            else if (text.Length == 2)
            {
                string direction = text[1];
                
                
                Path path = p.Location.GetPath(direction);

                if (path != null)
                {
                    
                    path.MovePlayer(p);
                    return "You head " + direction + ".\n\n" + p.Location.FullDescription;
                }
                else
                {
                    
                    return "There is no path to the " + direction + ".";
                }
            }
            
            return "I don't know how to move like that.";
        }
    }
}