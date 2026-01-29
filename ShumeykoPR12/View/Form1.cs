using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShumeykoPR12.Model;

namespace ShumeykoPR12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {

           

            Model1 Model = new Model1();

            var user = Model.Пользователи.FirstOrDefault(x => x.Логин == textBoxLogin.Text &&
                        x.Пароль == textBoxPassword.Text);

            if (string.IsNullOrWhiteSpace(textBoxLogin.Text) ||
                string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль");
                return;
            }

            if (user == null)
            {
                MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные");
                return;
            }
            else
            {
                MessageBox.Show("Вы успешно авторизовались");
            }
        }
    }
}
