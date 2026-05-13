using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Personel_Kayit
{
    public partial class frmIstatistik : Form
    {
        public frmIstatistik()
        {
            InitializeComponent();
        }

        string connectionString = "Server=localhost; Port=5432; Username=postgres; Password=dbhunter; Database=csharp";
        private void frmIstatistik_Load(object sender, EventArgs e)
        {
            // toplam personel sayısı
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string query = "Select Count(*) from Customer";
            var command = new NpgsqlCommand(query, connection);
            NpgsqlDataReader reader = command.ExecuteReader(); //ExecuteReader() SELECT sorgularında kullanılır  tablo verilerini okumaya yarar
            //NpgsqlDataReader  = Bu, gelen verileri satır satır dolaşan okuyucudur.
            while (reader.Read()) // “Veri olduğu sürece devam et” demek.
            {
                // reader[0] “Şu anki satırın 0. indeksindeki kolonu”
                lblToplamPersonel.Text = reader[0].ToString();
            }
            /*
             count(*) zaten TEK SATIR döndürür. Bu yüzden while yerine genelde: 
            if(reader.Read())
            {
            lblToplamPersonel.Text = reader[0].ToString();
            }
            daha mantıklı çünkü sadece 1 kayıt gelecek döngüye gerek yok.
            */
            connection.Close();

            // EVLİ PERSONEL SAYISI
            connection.Open();
            string query2 = "select count(*) from Customer where customerstatus = true";
            var command2 = new NpgsqlCommand(query2, connection);
            NpgsqlDataReader reader2 = command2.ExecuteReader();
            if (reader2.Read())
            {
                lblEvli.Text = reader2[0].ToString();
            }
            connection.Close();

            //BEKAR PERSONEL SAYISI
            connection.Open();
            string query3 = "select Count(*) from Customer where customerstatus = false";
            var command3 = new NpgsqlCommand(query3, connection);
            NpgsqlDataReader reader3 = command3.ExecuteReader();
            if (reader3.Read()) {
            lblBekar.Text = reader3[0].ToString();
            }
            connection.Close();


            //ŞEHİR SAYISI
            connection.Open();
            var command4 = new NpgsqlCommand("select count(distinct(customercity)) from Customer", connection);
            NpgsqlDataReader reader4 = command4.ExecuteReader();
            if (reader4.Read())
            {
                lblSehir.Text = reader4[0].ToString();
            }
            connection.Close();


            //TOPLAM MAAŞ
            connection.Open ();
            var command5 = new NpgsqlCommand("select sum(customersalary) from Customer", connection);
            NpgsqlDataReader reader5 = command5.ExecuteReader();
            if (reader5.Read())
            {
                lblToplamMaas.Text = reader5[0].ToString();
            }
            connection.Close();

            // ORTALAMA MAAŞ
            connection.Open ();
            var command6 = new NpgsqlCommand("select avg(customersalary) from Customer", connection);
            NpgsqlDataReader reader6 = command6.ExecuteReader();
            if (reader6.Read())
            {
                lblOrtalamaMaas.Text = reader6[0].ToString();
            }
            connection.Close();

        }
    }
}
