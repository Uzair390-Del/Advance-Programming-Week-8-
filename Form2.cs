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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public void hideGrpBox()
        {
            //groupBox1.Visible = false;
            radioButton1.Visible = false;
            radioButton2.Visible = false;
            radioButton3.Visible = false;
         
        }
        public void showGrpBox()
        {
            //groupBox1.Visible = true;
            radioButton1.Visible = true;
            radioButton2.Visible = true;
            radioButton3.Visible = true;
        }
        public void settextBox(string text)
        {
            textBox1.Text = text;
        }
        public void settextBox(string text,int age)
        {
            textBox1.Text = text.ToLower();
            textBox2.Text = age.ToString();
        }
        public void clearTextBox()
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //hideGrpBox();
            //settextBox("UZAIR",25);
            //string gender = setGender();
            //MessageBox.Show(gender);
            //int sum = add(5, 10);
            //MessageBox.Show(sum.ToString());
            int sum = add(Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text));
            //MessageBox.Show(sum.ToString());
            label1.Text = sum.ToString();
        }
        string setGender() { 
            string gender = "Male";
            gender = gender.ToUpper();
            return gender;
        }
        int add(int num1, int num2)
        {
            int sum = num1 + num2;
            return sum;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            showGrpBox();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            clearTextBox();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();   
        }
    }
}
