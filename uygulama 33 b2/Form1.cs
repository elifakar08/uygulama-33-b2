using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace uygulama_33_b2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button_Giris_Click(object sender, EventArgs e)
        {
            string kullanıcıAdi;
            long parola;
            try
            {
                kullanıcıAdi = textBox_KullaniciAdi.Text.ToString();
                parola = long.Parse(textBox_KullaniciSifresi.Text.ToString());
                MessageBox.Show("Giriş Başarılı. Hoşgeldiniz" + kullanıcıAdi);

            }
            catch(Exception)
            {
                MessageBox.Show("Şifreniz Sadece Sayılardan Oluşmalıdır.Tekrar Deneyiniz");
                textBox_KullaniciSifresi.Text = "";  

            }
        }
    }
}
