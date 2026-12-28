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

namespace assment_account_banks_system
{
    public partial class Form1 : Form

    {
        SqlConnection con = new SqlConnection("data source =DESKTOP-96VLVE2;initial catalog= Bankk;" +
       "integrated security=true");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void bloadrecord_Click(object sender, EventArgs e)
        {
            try
            {
                {
                    string query = "SELECT * FROM Accountss";

                    SqlCommand cmd = new SqlCommand(query, con);

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    DataTable dt = new DataTable();

                    dt.Load(dr);

                    dvgAccount.DataSource = dt;

                    dr.Close();
                }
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

        

        private void bsave_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "INSERT INTO Accountss (FullName, Deposit, DateOfCreateAccount) VALUES (@FullName, @Deposit, ISNULL(CONVERT(DATE, NULLIF(@Date, '')), GETDATE()))";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FullName", txtAccountName.Text);
                cmd.Parameters.AddWithValue("@Deposit", decimal.Parse(txtdeposit.Text));
                cmd.Parameters.AddWithValue("@Date", txtDatacreate.Text.Trim());

                if (!txtAccountName.Text.All(char.IsLetter))
                {
                    MessageBox.Show("Please enter letters only!");
                    return;
                }



                cmd.ExecuteNonQuery();

                MessageBox.Show("Data Saved Successfully!");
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
        
        

        private void bupdate_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "UPDATE Accountss SET FullName=@FullName, Deposit=@Deposit WHERE AccountID=@Id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", int.Parse(txtAccountID.Text));
                cmd.Parameters.AddWithValue("@FullName", txtAccountName.Text);
                cmd.Parameters.AddWithValue("@Deposit", decimal.Parse(txtdeposit.Text));
                cmd.Parameters.AddWithValue("@Date", txtDatacreate.Text.Trim());

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("The Data Was Updated Successfully!");
                }
                else
                {
                    MessageBox.Show("Data Wasn't Found!");
                }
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

        private void bdelet_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(
                    "Delete This Record?",
                    "Confirm",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    con.Open();

                    string query = "DELETE FROM Accountss WHERE AccountID=@Id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Id", int.Parse(txtAccountID.Text));

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("data accepted!");
                    }
                    else
                    {
                        MessageBox.Show("no data found!");
                    }
                }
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

        private void bclear_Click(object sender, EventArgs e)
        {
            txtAccountID.Clear();
            txtAccountName.Clear();
            txtdeposit.Clear();
            txtDatacreate.Clear();

            txtAccountName.Focus();
        
    }

        private void btotalcount_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM Accountss";

                SqlCommand cmd = new SqlCommand(query, con);

                int total = (int)cmd.ExecuteScalar();

                MessageBox.Show("Total count: " + total);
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

        private void Totalcount_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM Accountss";

                SqlCommand cmd = new SqlCommand(query, con);

                int total = (int)cmd.ExecuteScalar();

                Totalcount.Text = total.ToString();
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

    }
}


