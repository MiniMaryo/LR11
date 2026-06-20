using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using LabWork11_Kunev_Anton.Models;

namespace LabWork11_Kunev_Anton
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(textBoxLogin.Text) ||
            String.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            using (ModelEF model = new ModelEF())
            {
                if (model.Users.Any(x =>
                x.Login == textBoxLogin.Text.Trim() &&
                x.Password == textBoxPassword.Text))
                {
                    MessageBox.Show("Пользователь найден!");
                    return;
                }
            }
            MessageBox.Show("Пользователь не найден, пройдите проверку Captcha!");
            new CaptchForm().ShowDialog();
        }
    }
}

