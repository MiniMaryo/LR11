using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabWork11_Kunev_Anton.Models
{
    public partial class CaptchForm : Form
    {
        private static readonly Random Random = new Random();

        public CaptchForm()
        {
            InitializeComponent();
        }

        private string Captch;

        private void textBoxCaptch_TextChanged(object sender, EventArgs e)
        {
            if (textBoxCaptch.Text == Captch)
            {
                timer1.Stop();
                this.Close();
            }
        }
        private void CaptchForm_Load(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void CreateCaptch()
        {
            timer1.Stop();
            string combination = "0123456789АБВГДЕЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            Captch = "";
            for (int i = 0; i < 5; i++)
                Captch += combination[Random.Next(combination.Length)];
            LabelCaptch.Text = Captch;
            textBoxCaptch.Text = "";
            timer1.Start();
        }
    }
}

