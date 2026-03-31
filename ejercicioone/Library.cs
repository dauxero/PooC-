using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicioone
{
    public class Library
    {
        private List<Material> inventory = new List<Material>();

        public void Add(Material m) => inventory.Add(m);
    
        public void AvailableList()
        {
            foreach (var m in inventory)
            {
                
                if (m is IPrestable p && p.StatusBorrowed) continue;
                System.Console.WriteLine(m.ObtainDescripcion());
            }
        }

        public Material Search(string title) =>
            inventory.FirstOrDefault(x => x.Title.ToLower() == title.ToLower());
    }
}
