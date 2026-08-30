using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal interface IItemDisplay
    {
        public void DisplayItemText(string itemText);
        public void DisplayAddInventoryText(string inventoryText);
    }
}
