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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Employee employeDetails=new Employee();
            //employeDetails.EmployeeName = textBox2.Text;
            //employeDetails.EmployeeeGender = textBox3.Text;
            //employeDetails.EmployeePosition = textBox4.Text;
            Form4 form4 = new Form4();
            //form4.label1.Text = textBox2.Text;
            //form4.label2.Text = textBox3.Text;
            //form4.label3.Text = textBox4.Text;
            form4.ShowDialog();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
