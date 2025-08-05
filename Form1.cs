using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Project_Create_1
{
    public partial class Form1 : Form
    {
        private TextBox txtProjectName; // Declaration
        private Button btnCreateFolder;
        private Label label1;
        private FolderBrowserDialog folderBrowserDialog1;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            txtProjectName = new TextBox();
            btnCreateFolder = new Button();
            label1 = new Label();
            folderBrowserDialog1 = new FolderBrowserDialog();
            SuspendLayout();
            // 
            // txtProjectName
            // 
            this.txtProjectName = new System.Windows.Forms.TextBox(); // Initialization
            this.txtProjectName.Location = new System.Drawing.Point(35, 95);
            this.txtProjectName.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtProjectName.Name = "txtProjectName";
            this.txtProjectName.Size = new System.Drawing.Size(717, 31);
            this.txtProjectName.TabIndex = 0;
            this.txtProjectName.TextChanged += new System.EventHandler(this.txtProjectName_TextChanged);
            // 
            // btnCreateFolder
            // 
            btnCreateFolder.Location = new Point(780, 95);
            btnCreateFolder.Margin = new Padding(5, 6, 5, 6);
            btnCreateFolder.Name = "btnCreateFolder";
            btnCreateFolder.Size = new Size(187, 31);
            btnCreateFolder.TabIndex = 1;
            btnCreateFolder.Text = "Create";
            btnCreateFolder.UseVisualStyleBackColor = true;
            btnCreateFolder.Click += btnCreateFolder_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 47);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(238, 32);
            label1.TabIndex = 2;
            label1.Text = "Input Project Name";
            // 
            // folderBrowserDialog1
            // 
            folderBrowserDialog1.Description = "Select a folder to create the project";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1013, 168);
            Controls.Add(label1);
            Controls.Add(btnCreateFolder);
            Controls.Add(txtProjectName);
            Margin = new Padding(5, 6, 5, 6);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnCreateFolder_Click(object sender, EventArgs e)
        {
            CreateFolder();
        }

        private void CreateFolder()
        {
            string projectName = txtProjectName.Text.Trim();

            if (string.IsNullOrWhiteSpace(projectName))
            {
                MessageBox.Show("Please enter a project name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var dialogResult = folderBrowserDialog1.ShowDialog();

            if (dialogResult == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog1.SelectedPath))
            {
                try
                {
                    string projectDirectory = Path.Combine(folderBrowserDialog1.SelectedPath, projectName);
                    Directory.CreateDirectory(projectDirectory);

                    string[] subfolders = { "PR", "AE", "3D", "Doc", "Assets", "Review", "Output" };
                    foreach (var folder in subfolders)
                    {
                        Directory.CreateDirectory(Path.Combine(projectDirectory, folder));
                    }

                    MessageBox.Show("Folder structure created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtProjectName_TextChanged(object sender, EventArgs e)
        {
            string projectName = txtProjectName.Text.Trim();

            if (string.IsNullOrWhiteSpace(projectName))
            {
                // Display an error message if the project name is empty
                MessageBox.Show("Project name cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                // Project name is valid, you can perform further actions if needed
                // For example, enable a button or trigger some other functionality
                btnCreateFolder.Enabled = true;
            }
        }
    }
}