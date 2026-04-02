using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testCS5b
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Teacher teacher = new Teacher();
            teacher.setValue();
            teacher.SetValue2();
            teacher.FindSalary();
            string allvalue = "";
            allvalue += "Name: " + teacher.Name + Environment.NewLine;
            allvalue += "Surname: " + teacher.SurName + Environment.NewLine;
            allvalue += "ID: " + teacher.ID + Environment.NewLine;
            textBox1.Text = allvalue;
        }
    }
}
