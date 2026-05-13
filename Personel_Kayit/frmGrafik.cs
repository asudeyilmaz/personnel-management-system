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
    public partial class frmGrafik : Form
    {
        public frmGrafik()
        {
            InitializeComponent();
        }
        string connectionString = "Server=localhost; Port=5432; Username=postgres; Password=dbhunter; Database=csharp";

        private void frmGrafik_Load(object sender, EventArgs e)
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            var command = new NpgsqlCommand("Select customerCity,Count(*) from Customer Group By customerCity", connection);
            NpgsqlDataReader dr1 = command.ExecuteReader();
            while(dr1.Read())
            {
                chart1.Series["Sehirler"].Points.AddXY(dr1[0], dr1[1]);
            }
            connection.Close();

            connection.Open();
            var command2 = new NpgsqlCommand("Select customerJob , avg(customerSalary) from Customer Group By customerJob", connection);
            NpgsqlDataReader dr2 = command2.ExecuteReader();
            while(dr2.Read())
            {
                chart2.Series["Meslek-Maas"].Points.AddXY(dr2[0], dr2[1]);
            }
            connection.Close();
        }
    }
}
