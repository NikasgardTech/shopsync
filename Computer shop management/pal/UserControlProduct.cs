using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Computer_shop_management.pal
{
    public partial class UserControlProduct : UserControl
    {
        private string connectionString = "Data Source=SIVAKUMAR\\SQLEXPRESS;Initial Catalog=nikaa;Integrated Security=True";





        public UserControlProduct()
        {
            InitializeComponent();
            LoadProducts();
            LoadBrands();
            LoadCategories();






        }

        // Method to Bind Category Dropdown



        private string selectedImagePath = string.Empty;
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName; // Store the path
                picPhoto.Image = System.Drawing.Image.FromFile(selectedImagePath);
            }
        }
        private void LoadCategories()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT DISTINCT Category_Name FROM Categories";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        comboBox1.Items.Clear();
                        while (reader.Read())
                        {
                            comboBox1.Items.Add(reader["Category_Name"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading categories: " + ex.Message);
                }
            }
        }

            private void LoadBrands()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT DISTINCT Brand_Name FROM Brands";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        cmbbrand.Items.Clear();
                        while (reader.Read())
                        {
                            cmbbrand.Items.Add(reader["Brand_Name"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading brands: " + ex.Message);
                }
            }
        }
        

        private void LoadProducts(string filter = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM Products WHERE Product_Name LIKE @Filter";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@Filter", "%" + filter + "%");
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvProduct.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading products: " + ex.Message);
                }
            }

        }
        
        private void txtSearchProductName_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearchProductName.Text.Trim();
            LoadProducts(searchText);
        }
        private void LoadProductDetails(int productId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE ProductName = @ProductName";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductName", ProductName);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        txtproductName2.Text = reader["ProductName"].ToString();
                        numRate1.Text = reader["Rate"].ToString();
                        numQuantity1.Text = reader["Quantity"].ToString();
                        cmbbrand.Text = reader["Brand"].ToString();
                        comboBox1.Text = reader["Category"].ToString();
                        cmbStatus.SelectedItem = reader["Status"].ToString();
                    }

                    connection.Close();
                }
            }
        }


        private void btnchange_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE Products SET Product_Rate = @Product_Rate, Product_Quantity = @Product_Quantity, " +
                               "Product_Brand = @Product_Brand, Product_Category = @Product_Category, Product_Status = @Product_Status " +
                               "WHERE Product_Name = @Product_Name";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Product_Name", txtproductName2.Text.Trim());
                    command.Parameters.AddWithValue("@Product_Rate", (int)numRate1.Value); // Fixed INT issue
                    command.Parameters.AddWithValue("@Product_Quantity", (int)numQuantity1.Value);
                    command.Parameters.AddWithValue("@Product_Brand", string.IsNullOrWhiteSpace(cmbbrand.Text) ? "" : comboBox2.Text.Trim());
                    command.Parameters.AddWithValue("@Product_Category", string.IsNullOrWhiteSpace(comboBox3.Text) ? "" : comboBox3.Text.Trim());
                    command.Parameters.AddWithValue("@Product_Status", cmbStatus.SelectedItem != null ? cmbStatus.SelectedItem.ToString() : "Unavailable");

                    try
                    {
                        connection.Open();

                        // Check if product exists before updating
                        string checkQuery = "SELECT COUNT(*) FROM Products WHERE Product_Name = @Product_Name";
                        using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                        {
                            checkCommand.Parameters.AddWithValue("@Product_Name", txtproductName2.Text.Trim());
                            int productCount = (int)checkCommand.ExecuteScalar();

                            if (productCount == 0)
                            {
                                MessageBox.Show("Product not found in the database.");
                                return;
                            }
                        }

                        int rowsAffected = command.ExecuteNonQuery();
                        MessageBox.Show(rowsAffected > 0 ? "Product details updated successfully." : "No changes made.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                    finally
                    {
                        if (connection.State == ConnectionState.Open)
                            connection.Close();
                    }
                }
            }

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this product?", "Confirmation", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();

                        // Check if product exists before deleting
                        string checkQuery = "SELECT COUNT(*) FROM Products WHERE Product_Name = @Product_Name";
                        using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                        {
                            checkCommand.Parameters.Add("@Product_Name", SqlDbType.VarChar, 150).Value = txtproductName2.Text.Trim();
                            int productCount = (int)checkCommand.ExecuteScalar();

                            if (productCount == 0)
                            {
                                MessageBox.Show("Product not found in the database.");
                                return;
                            }
                        }

                        // Proceed with deletion
                        string query = "DELETE FROM Products WHERE Product_Name = @Product_Name";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.Add("@Product_Name", SqlDbType.VarChar, 150).Value = txtproductName2.Text.Trim();
                            int rowsAffected = command.ExecuteNonQuery();

                            MessageBox.Show(rowsAffected > 0 ? "Product removed successfully." : "Error removing product.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                    finally
                    {
                        if (connection.State == ConnectionState.Open)
                            connection.Close();
                    }
                }
            }
        }

        private void tpManageProduct_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE Product_Name = @Product_Name";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Product_Name", txtproductName2.Text.Trim());
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        txtproductName2.Text = reader["Product_Name"].ToString();
                        numRate1.Text = reader["Product_Rate"].ToString();
                        numQuantity1.Text = reader["Product_Quantity"].ToString();
                        cmbbrand.Text = reader["Product_Brand"].ToString();
                        comboBox1.Text = reader["Product_Category"].ToString();
                        cmbStatus.SelectedItem = reader["Product_Status"].ToString();
                    }

                    connection.Close();
                }
            }
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductname1.Text) || cmbbrand.SelectedItem == null || comboBox1.SelectedItem == null || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Check if product already exists
                    string checkQuery = "SELECT Product_Quantity FROM Products WHERE Product_Name = @Product_Name";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Product_Name", txtProductname1.Text.Trim());
                        object result = checkCommand.ExecuteScalar();

                        if (result != null) // Product exists, update quantity
                        {
                            int existingQuantity = Convert.ToInt32(result);
                            int newQuantity = existingQuantity + (int)numQuantity.Value;

                            string updateQuery = "UPDATE Products SET Product_Quantity = @NewQuantity WHERE Product_Name = @Product_Name";
                            using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                            {
                                updateCommand.Parameters.AddWithValue("@NewQuantity", newQuantity);
                                updateCommand.Parameters.AddWithValue("@Product_Name", txtProductname1.Text.Trim());

                                updateCommand.ExecuteNonQuery();
                            }

                            MessageBox.Show("Product quantity updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else // Product does not exist, insert new record
                        {
                            string query = "INSERT INTO Products (Product_Name, Product_Rate, Product_Quantity, Product_Brand, Product_Category, Product_Status, Product_Image) " +
                                           "VALUES (@Product_Name, @Product_Rate, @Product_Quantity, @Product_Brand, @Product_Category, @Product_Status, @Product_Image)";
                            using (SqlCommand command = new SqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@Product_Name", txtProductname1.Text.Trim());
                                command.Parameters.AddWithValue("@Product_Rate", numRate.Value);
                                command.Parameters.AddWithValue("@Product_Quantity", (int)numQuantity.Value);
                                command.Parameters.AddWithValue("@Product_Brand", cmbbrand.SelectedItem.ToString());
                                command.Parameters.AddWithValue("@Product_Category", comboBox1.SelectedItem.ToString());
                                command.Parameters.AddWithValue("@Product_Status", cmbStatus.SelectedItem.ToString());

                                byte[] image = null;
                                if (!string.IsNullOrEmpty(selectedImagePath) && File.Exists(selectedImagePath))
                                    image = File.ReadAllBytes(selectedImagePath);

                                command.Parameters.Add("@Product_Image", SqlDbType.VarBinary).Value = image ?? (object)DBNull.Value;

                                command.ExecuteNonQuery();
                            }

                            MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    LoadProducts(); // Refresh product list
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tpAddProduct_Click(object sender, EventArgs e)
        {

        }
    }

            
        
       
       
       
    }
    

    // Method to Load Categories into ComboBox
    





    
       
           



        

       

        



    



























