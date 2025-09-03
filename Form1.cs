using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace tutorial_9
{
    public partial class Form1 : Form
    {

        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""E:\24SOEIT13006_Bhimani Vandan\tutorial_9\student.mdf"";Integrated Security=True");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM student", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO student VALUES (@id,@name,@course,@dob,@address,@mob)", con);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt64(textBox1.Text));
                cmd.Parameters.AddWithValue("@name", textBox2.Text);
                cmd.Parameters.AddWithValue("@course", textBox3.Text);
                cmd.Parameters.AddWithValue("@dob", textBox4.Text);
                cmd.Parameters.AddWithValue("@address", textBox5.Text);
                cmd.Parameters.AddWithValue("@mob", Convert.ToInt64(textBox6.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Inserted");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { con.Close(); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE student SET name=@name, course=@course, dob=@dob, address=@address, mob=@mob WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt64(textBox1.Text));
                cmd.Parameters.AddWithValue("@name", textBox2.Text);
                cmd.Parameters.AddWithValue("@course", textBox3.Text);
                cmd.Parameters.AddWithValue("@dob", textBox4.Text);
                cmd.Parameters.AddWithValue("@address", textBox5.Text);
                cmd.Parameters.AddWithValue("@mob", Convert.ToInt64(textBox6.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Updated");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { con.Close(); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM student WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt64(textBox1.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Deleted");
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { con.Close(); }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["id"].Value.ToString();
                textBox2.Text = row.Cells["name"].Value.ToString();
                textBox3.Text = row.Cells["course"].Value.ToString();
                textBox4.Text = row.Cells["dob"].Value.ToString();
                textBox5.Text = row.Cells["address"].Value.ToString();
                textBox6.Text = row.Cells["mob"].Value.ToString();
            }
        }
    }
}
