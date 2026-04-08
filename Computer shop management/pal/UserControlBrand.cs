using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Computer_shop_management.pal
{
    public partial class UserControlBrand : UserControl
    {
        private string connectionString = "Data Source=SIVAKUMAR\\SQLEXPRESS;Initial Catalog=nikaa;Integrated Security=True";

        public UserControlBrand()
        {
            InitializeComponent();
            LoadBrands();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
                    }

        private void tpAddBrand_Click(object sender, EventArgs e)
        {

        }

        private async void LoadBrands()
        {
            try
            {
                DataTable dt = await Task.Run(() =>
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "SELECT Bran_Name, Bran_Status FROM Bran ORDER BY Bran_Name";
                        SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                        DataTable data = new DataTable();
                        adapter.Fill(data);
                        return data;
                    }
                });

                dgvBrand.Invoke(new Action(() =>
                {
                    dgvBrand.DataSource = dt;
                    dgvBrand.Refresh();
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading brands: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string brandName = txtBrandname1.Text.Trim();
            string status = cmbStatus1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(brandName) || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please fill all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await Task.Run(() =>
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "INSERT INTO Bran (Bran_Name, Bran_Status) VALUES (@BranName, @BranStatus)";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@BranName", brandName);
                            cmd.Parameters.AddWithValue("@BranStatus", status);
                            cmd.ExecuteNonQuery();
                        }
                    }
                });

                MessageBox.Show("Brand added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadBrands();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtBrandname1.Clear();
            cmbStatus1.SelectedIndex = -1;
        }

        private async void btnChange_Click(object sender, EventArgs e)
        {
            string brandName = txtbrandname2.Text.Trim();
            string status = cmbstatus2.Text.Trim();

            if (string.IsNullOrEmpty(brandName) || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                int rowsAffected = await Task.Run(() =>
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "UPDATE Bran SET Bran_Status = @status WHERE Bran_Name = @name";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@name", brandName);
                            cmd.Parameters.AddWithValue("@status", status);
                            return cmd.ExecuteNonQuery();
                        }
                    }
                });

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Brand updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBrands();
                }
                else
                {
                    MessageBox.Show("No brand found with this name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating brand: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRemove_Click(object sender, EventArgs e)
        {
            string brandName = txtbrandname2.Text.Trim();

            if (string.IsNullOrEmpty(brandName))
            {
                MessageBox.Show("Please enter a brand name.");
                return;
            }

            try
            {
                int rowsAffected = await Task.Run(() =>
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM Bran WHERE Bran_Name = @name";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@name", brandName);
                            return cmd.ExecuteNonQuery();
                        }
                    }
                });

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Brand removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBrands();
                }
                else
                {
                    MessageBox.Show("No brand found with this name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing brand: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
           

      
            private void txtSarchBrandName_TextChanged(object sender, EventArgs e)
            {
                string brandName = txtSarchBrandName.Text.Trim();

                if (string.IsNullOrWhiteSpace(brandName))
                {
                    LoadBrands(); // 🔄 Reset to full data when search is cleared
                    return;
                }

                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();

                        // 🔹 Search for brands in the existing database
                        string query = "SELECT Bran_Name, Bran_Status FROM Bran WHERE Bran_Name LIKE @brandName ORDER BY Bran_Name";
                        SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                        adapter.SelectCommand.Parameters.AddWithValue("@brandName", "%" + brandName + "%");

                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvBrand.DataSource = dt; // 🔥 Show search results in UI

                        // 🔹 Store search results in a separate table (optional)
                        string insertQuery = "INSERT INTO SearchHistory (Search_Term, Search_Time) VALUES (@brandName, GETDATE())";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@brandName", brandName);
                            cmd.ExecuteNonQuery(); // 🔥 Store search term in DB
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error searching brands: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        

    }


       
    }



