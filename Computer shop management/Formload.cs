using Computer_shop_management.pal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Computer_shop_management
{
    public partial class Formload : Form
    {
        public Formload()
        {
            InitializeComponent();

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            // Configure Timer for smooth animation
            timer1.Interval = 30; // Controls speed (lower = faster)
            timer1.Enabled = true;
            timer1.Start();
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < progressBar1.Maximum)
            {
                progressBar1.Value += 5; // Smooth increment
                label2.Text = $"Loading... {progressBar1.Value}%"; // Update label
            }
            else
            {
                timer1.Stop();
                this.Hide(); // Hide Formload

                // Show Login Form
                FormLogin loginForm = new FormLogin();
                loginForm.ShowDialog(); // Keep only one form active
                this.Close(); // Close Formload after showing FormLogin
            }

        }

        private void Formload_Load(object sender, EventArgs e)
        {

        }
    }
}
