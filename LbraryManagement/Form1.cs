using Microsoft.Data.SqlClient;
using System.Data;

namespace LbraryManagement
{
    public partial class Form1 : Form
    {
        private string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=D:\WORK\VAP\LABS\LAB_7\LBRARYMANAGEMENT\LBRARYMANAGEMENT\LIBRARY.MDF;
              Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using SqlConnection con = new SqlConnection(connectionString);

                string query = "SELECT * FROM Books";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;

                dataGridView1.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}