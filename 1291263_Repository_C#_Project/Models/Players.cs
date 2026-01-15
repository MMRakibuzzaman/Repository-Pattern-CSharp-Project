using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1291263_Repository_C__Project.Models
{
    public class Players : BaseEntry
    {
        public string Name { get; set; }
        public int Run { get; set; }
        public int Wickets { get; set; }
        public int TeamID { get; set; }
    }
}
