using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A1_Task1._4
{
    public partial class Form1 : Form
    {
        private int clickCount = 0;

        private Button btnClickMe;
        private Label lblCount;
        private Button btnReset;

        public Form1()
        {
            InitializeComponent();
            CounterApp();
        }

        private void CounterApp()
        {
            // Form properties
            this.Text = "Click Counter App";
            this.Size = new System.Drawing.Size(300, 200);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Label
            lblCount = new Label();
            lblCount.Text = "Clicks: 0";
            lblCount.Font = new System.Drawing.Font("Arial", 14);
            lblCount.Location = new System.Drawing.Point(110, 30);
            lblCount.AutoSize = true;
            this.Controls.Add(lblCount);

            // Click Me Button
            btnClickMe = new Button();
            btnClickMe.Text = "Click Me!";
            btnClickMe.Size = new System.Drawing.Size(100, 40);
            btnClickMe.Location = new System.Drawing.Point(100, 70);
            btnClickMe.Click += BtnClickMe_Click;
            this.Controls.Add(btnClickMe);

            // Reset Button
            btnReset = new Button();
            btnReset.Text = "Reset";
            btnReset.Size = new System.Drawing.Size(100, 40);
            btnReset.Location = new System.Drawing.Point(100, 120);
            btnReset.Click += BtnReset_Click;
            this.Controls.Add(btnReset);
        }

        private void BtnClickMe_Click(object sender, EventArgs e)
        {
            clickCount++;
            lblCount.Text = $"Clicks: {clickCount}";
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            clickCount = 0;
            lblCount.Text = "Clicks: 0";
        }
    }
}
