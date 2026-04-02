using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testCS5b
{
     class Teacher:Employee
    {
        public string  Branch { get; set; }
        public void FindSalary() {

            salary = 5000;

        }
        public void SetValue2()
        {
            position = "Teacher";
            Branch = "CS";
        }
    }
}
