using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreeTier.DAL.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Area { get; set; }


        public ICollection<Employee>? Employees { get; set; }

   
        public bool Update(string name, string area , string modifier)
        {
            if (!string.IsNullOrEmpty(modifier))
            {

                Name = name;
                Area = area;
                return true;
            }
            return false;
        }
       
    }
}
