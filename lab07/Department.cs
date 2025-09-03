using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab07
{
      public class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }

        public Department()  //def ctor
        {
            DeptId = 0;
            DeptName = "Unknown";
        }

        public Department(int deptId, string deptName)  //para ctor
        {
            DeptId = deptId;
            DeptName = deptName;
        }

        public override string ToString()  
        {
            return $"{DeptId} - {DeptName}";
        }
    }
}
