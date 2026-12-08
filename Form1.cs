using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        private Label lblName;
        private TextBox txtName;
        private Button btnAdd;
        private Button btnRemove;
        private ListBox lstQueue;
        private Label lblStatus;

        public Form1()
        {
            InitializeComponent();
            CreateInterface();
        }

        // Fixes the missing Form1_Load error
        private void Form1_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "Status: Ready";
            txtName.Focus();
        }

        private void CreateInterface()
        {
            // Form settings
            this.Name = "frmQueue";
            this.Text = "Student Queue Management System";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(500, 450);

            // Student Name label
            lblName = new Label();
            lblName.Name = "lblName";
            lblName.Text = "Student Name:";
            lblName.Location = new Point(30, 25);
            lblName.AutoSize = true;

            // Student Name textbox
            txtName = new TextBox();
            txtName.Name = "txtName";
            txtName.Location = new Point(30, 50);
            txtName.Size = new Size(420, 30);
            txtName.TabIndex = 0;
            txtName.Anchor = AnchorStyles.Top
                | AnchorStyles.Left | AnchorStyles.Right;

            // Add Student button
            btnAdd = new Button();
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Add Student";
            btnAdd.Location = new Point(30, 95);
            btnAdd.Size = new Size(150, 35);
            btnAdd.TabIndex = 1;

            // Remove Selected button
            btnRemove = new Button();
            btnRemove.Name = "btnRemove";
            btnRemove.Text = "Remove Selected";
            btnRemove.Location = new Point(200, 95);
            btnRemove.Size = new Size(150, 35);
            btnRemove.TabIndex = 2;

            // Student queue list
            lstQueue = new ListBox();
            lstQueue.Name = "lstQueue";
            lstQueue.Location = new Point(30, 150);
            lstQueue.Size = new Size(420, 180);
            lstQueue.TabIndex = 3;
            lstQueue.Anchor = AnchorStyles.Top
                | AnchorStyles.Bottom
                | AnchorStyles.Left
                | AnchorStyles.Right;

            // Status label
            lblStatus = new Label();
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Status: Ready";
            lblStatus.Location = new Point(30, 350);
            lblStatus.Size = new Size(420, 30);
            lblStatus.AutoSize = false;
            lblStatus.Anchor = AnchorStyles.Bottom
                | AnchorStyles.Left | AnchorStyles.Right;

            // Connect button events
            btnAdd.Click += btnAdd_Click;
            btnRemove.Click += btnRemove_Click;

            // Add controls to the form
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnRemove);
            this.Controls.Add(lstQueue);
            this.Controls.Add(lblStatus);
        }

        // ADD STUDENT
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string studentName = txtName.Text.Trim();

            // Reject blank input
            if (studentName == "")
            {
                MessageBox.Show(
                    "Please enter a student name.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                lblStatus.Text = "Status: Please enter a name.";
                txtName.Focus();

                return;
            }

            // Add student to the list
            lstQueue.Items.Add(studentName);

            // Clear input after successful addition
            txtName.Clear();

            // Update status
            lblStatus.Text = "Status: Student added successfully.";

            txtName.Focus();
        }

        // REMOVE SELECTED STUDENT
        private void btnRemove_Click(object sender, EventArgs e)
        {
            // Check if a student is selected
            if (lstQueue.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a student to remove.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                lblStatus.Text = "Status: No student selected.";

                return;
            }

            // Ask for confirmation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove the selected student?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Remove only when the user clicks Yes
            if (result == DialogResult.Yes)
            {
                lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);

                lblStatus.Text =
                    "Status: Student removed successfully.";
            }
            else
            {
                // Keep the student in the list
                lblStatus.Text = "Status: Removal cancelled.";
            }
        }
    }
}