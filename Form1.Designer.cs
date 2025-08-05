using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace FolderCreationScript
{
    public partial class Form1 : Form
    {
        private TextBox txtProjectName; // Declaration

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Auto-generated code for form components
            this.SuspendLayout();
            // Add controls and settings here
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnCreateFolder_Click(object sender, EventArgs e)
        {
            string projectName = txtProjectName.Text.Trim();

            if (string.IsNullOrWhiteSpace(projectName))
            {
                MessageBox.Show("Please enter a project name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var dialog = new FolderBrowserDialog();
            DialogResult result = dialog.ShowDialog();

            if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
            {
                try
                {
                    string projectDirectory = Path.Combine(dialog.SelectedPath, projectName);
                    Directory.CreateDirectory(projectDirectory);

                    string[] mainSubfolders = { "PR", "AE", "3D", "Doc", "Review", "Output" };
                    foreach (var mainFolder in mainSubfolders)
                    {
                        Directory.CreateDirectory(Path.Combine(projectDirectory, mainFolder));
                    }

                    string assetsDirectory = Path.Combine(projectDirectory, "Assets");
                    Directory.CreateDirectory(assetsDirectory);

                    string[] assetSubfolders = { "Video", "PSD", "Ai", "Audio", "PNG" };
                    foreach (var subfolder in assetSubfolders)
                    {
                        Directory.CreateDirectory(Path.Combine(assetsDirectory, subfolder));
                    }

                    // Copy template Premiere file from Templates folder to PR subfolder
                    string templateFolderPath = Path.Combine(Application.StartupPath, "Templates");
                    string templateFilePath = Path.Combine(templateFolderPath, "Template.pproj");
                    string newProjectFilePath = Path.Combine(projectDirectory, "PR", $"{projectName}.pproj");

                    // Log paths for debugging
                    Debug.WriteLine($"Application Startup Path: {Application.StartupPath}");
                    Debug.WriteLine($"Template Folder Path: {templateFolderPath}");
                    Debug.WriteLine($"Template File Path: {templateFilePath}");
                    Debug.WriteLine($"New Project File Path: {newProjectFilePath}");

                    // Check if the template file exists before copying
                    if (File.Exists(templateFilePath))
                    {
                        File.Copy(templateFilePath, newProjectFilePath, overwrite: true);
                        MessageBox.Show("Folder structure created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Open the PR folder in File Explorer after showing the success message
                        string prFolder = Path.Combine(projectDirectory, "PR");
                        Process.Start("explorer.exe", prFolder);
                    }
                    else
                    {
                        MessageBox.Show("Template file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
