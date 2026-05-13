using System;
using Npgsql;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Personel_Kayit
{
    public partial class frmGiris : Form
    {
        public frmGiris()
        {
            InitializeComponent();
        }
        string connectionString = "Server=localhost; Port=5432; Username=postgres; Password=dbhunter; Database=csharp";

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string query = "select * from AdminPanel where userNAme=@p1 and userPassword=@p2";
            var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("@p1", txtKullaniciAd.Text);
            command.Parameters.AddWithValue("@p2", txtSifre.Text);
            NpgsqlDataReader dr = command.ExecuteReader();
            if(dr.Read())
            {
                frmAnaForm frmAna = new frmAnaForm();
                frmAna.Show();
                this.Hide();
            }else
            {
                MessageBox.Show("Hatalı şifre ya da kullanıcı adı", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            connection.Close();

        }
    }
}
