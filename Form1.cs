using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Game_guess
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        class QA
        {
            public string Question { get; set; }
            public string Answer { get; set; }
        }

        List<QA> data = new List<QA>()
        {
            new QA { Question = "នៅពេលខ្ញុំក្មេង ខ្ញុំវែង នៅពេលខ្ញុំចាស់ ខ្ញុំខ្លី", Answer = "ទៀន" },
            new QA { Question = "ដើមលើគោក ផ្លែក្នុងទឹក", Answer = "បងសំណាញ់" },
            new QA { Question = "នាងអឺយនាងនួន នាងធំតែខ្លួនតែទាបជាងស្មៅ", Answer = "ភ្នំ" },
            new QA { Question = "ត្រពាំងគោកពី ស្រងៃដុះវី ក្មេងលេងកណ្តាល", Answer = "ភ្នែក" },
            new QA { Question = "នាងអឺយនាងនួន លាបម្សៅពេញខ្លួន លោតចូលទឹកបឹង", Answer = "ចេកចៀន" },
            new QA { Question = "ទឹកមួយថ្លុកកុកហោះរំលង", Answer = "ផ្លែក្រូច" },
            new QA { Question = "សត្វមួយមកពីជើង ក្បាលទៅមុខ ជើងជាន់ដែក", Answer = "រថភ្លើង" }
        };

        int index = 0;
        int countScore = 0;



        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAnswer.Clear();
            lblQuetion.Text = "";
            lblResult.Text = "";
            lblScore.Text = "ពិន្នុ: 0";

            txtAnswer.Focus();
        }

        private void btnAnswer_Click(object sender, EventArgs e)
        {

            string input = txtAnswer.Text.Trim();

            if (input == data[index].Answer)
            {
                lblResult.Text = " ត្រឹមត្រូវ";
                countScore++;
            }
            else
            {
                lblResult.Text = " ខុស (ចម្លើយ: " + data[index].Answer + ")";
                countScore = 1;
                countScore--;
            }

            lblScore.Text = "ពិន្ទុ: " + countScore;

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            index++;

            if (index >= data.Count)
            {
                MessageBox.Show("ចប់ហ្គេម!");
                index = 0;
            }

            lblQuetion.Text = data[index].Question;
            lblResult.Text = "";
            txtAnswer.Clear();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            index++;
            lblQuetion.Text = data[index].Question;
            if (index >= data.Count)
            {
                MessageBox.Show("ចប់ហ្គេម!");
                index = 0;
            }

            lblScore.Text = $"ពិន្នុ: {countScore}";
            lblQuetion.Text = data[index].Question;
            lblResult.Text = "";
            txtAnswer.Clear();
        }
    }

}
