using Microsoft.Data.SqlClient;
using System.Data;
namespace EmployeeMnagement
{
    public partial class Form1 : Form
    {

        private string conString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=D:\WORK\VAP\LABS\LAB_7\EMPLOYEEMNAGEMENT\EMPLOYEEMNAGEMENT\EMPLOYEEDB.MDF;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_load;
        }

        private void Form1_load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using SqlConnection conn = new SqlConnection(conString);
                string query = "SELECT * FROM Employee";

                SqlDataAdapter ad = new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();
                ad.Fill(dt);

                dataGridView1.DataSource = dt;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
    }
}
