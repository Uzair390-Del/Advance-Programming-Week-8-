using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testCS5b
{
     class Employee: Human
    {
        protected double salary { get; set; }
        protected  string position { get; set; }
        public void setValue()
        {
            Name = "John";
            SurName = "Smith";
            ID= 1;
            Gender = 'M';
            Age = 30;
        }

    }
}
