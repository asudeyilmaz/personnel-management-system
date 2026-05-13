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
    public partial class frmAnaForm : Form
    {
        public frmAnaForm()
        {
            InitializeComponent();
        }

        string connectionString = "Server=localhost; Port=5432; Username=postgres; Password=dbhunter; Database=csharp";
        void GetAllPersonel()
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string query = "Select * from Customer";
            var command = new NpgsqlCommand(query, connection);
            var adapter = new NpgsqlDataAdapter(command);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
            connection.Close();

        }
        void CleanTexts()
        {
            txtId.Text = "";
            txtJob.Text = "";
            txtName.Text = "";
            txtSurname.Text = "";
            cmbCity.Text = "";
            mskSalary.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            txtName.Focus();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            GetAllPersonel();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string query = "insert into Customer (customerName, customerSurname, customerJob,customerSalary,customerCity, customerStatus) values (@cName, @cSurname, @cJob, @cSalary, @cCity, @cStatus)";
            var command = new NpgsqlCommand(query, connection);
            string name = txtName.Text;
            string surname = txtSurname.Text;
            string job = txtJob.Text;
            string city = cmbCity.Text;
            bool status;
            if (radioButton1.Checked)
            {
                status = true;
            }
            else
            {
                status = false;
            }
            int salary = int.Parse(mskSalary.Text);
            command.Parameters.AddWithValue("@cName", name);
            command.Parameters.AddWithValue("@cSurname", surname);
            command.Parameters.AddWithValue("@cJob", job);
            command.Parameters.AddWithValue("@cSalary", salary);
            command.Parameters.AddWithValue("@cCity", city);
            command.Parameters.AddWithValue("@cStatus", status);
            command.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            GetAllPersonel();

        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            CleanTexts();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int clicked = dataGridView1.SelectedCells[0].RowIndex;

            txtId.Text = dataGridView1.Rows[clicked].Cells[0].Value.ToString();
            txtName.Text = dataGridView1.Rows[clicked].Cells[1].Value.ToString();
            txtSurname.Text = dataGridView1.Rows[clicked].Cells[2].Value.ToString();
            cmbCity.Text = dataGridView1.Rows[clicked].Cells[3].Value.ToString();
            mskSalary.Text = dataGridView1.Rows[clicked].Cells[4].Value.ToString();
            txtJob.Text = dataGridView1.Rows[clicked].Cells[5].Value.ToString();
            label8.Text = dataGridView1.Rows[clicked].Cells[6].Value.ToString();
            if(label8.Text == "True")
            {
                radioButton1.Checked=true;
                radioButton2.Checked=false;
            }
            else
            {
                radioButton1.Checked=false;
                radioButton2.Checked=true;
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string query = "delete from Customer where customerid=@customerId";
            var command = new NpgsqlCommand(query, connection);
            int id = int.Parse(txtId.Text);
            command.Parameters.AddWithValue("@customerId", id);
            command.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Kayıt Silindi","Bilgi",MessageBoxButtons.OK, MessageBoxIcon.Information);
            GetAllPersonel();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string query = "Update Customer Set customerName=@c1, customerSurname=@c2, customerCity=@c3, customerJob=@c4, customerSalary=@c5, customerStatus=@c6 where customerId=@c7";
            var command = new NpgsqlCommand(query, connection);
            bool status;
            if (radioButton1.Checked)
            {
                status = true;
            }
            else
            {
                status = false;
            }
            command.Parameters.AddWithValue("@c1", txtName.Text);
            command.Parameters.AddWithValue("@c2", txtSurname.Text);
            command.Parameters.AddWithValue("@c3", cmbCity.Text);
            command.Parameters.AddWithValue("@c4", txtJob.Text);
            command.Parameters.AddWithValue("@c5", int.Parse(mskSalary.Text));
            command.Parameters.AddWithValue("@c6", status);
            command.Parameters.AddWithValue("@c7", int.Parse(txtId.Text));
            command.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Kayıt Güncellendi", "Bilgi" , MessageBoxButtons.OK, MessageBoxIcon.Information);
            GetAllPersonel() ;
        }

        private void btnIstatistik_Click(object sender, EventArgs e)
        {
            frmIstatistik fr = new frmIstatistik();
            fr.Show();
        }

        private void btnGrafikler_Click(object sender, EventArgs e)
        {
            frmGrafik fr = new frmGrafik();
            fr.Show();
        }
    }
}
