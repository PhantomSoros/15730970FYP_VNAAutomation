using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace VNA_Automation
{
    public partial class SelectFolderWindow : Window
    {
        public string SelectedFolder { get; private set; }

        public SelectFolderWindow()
        {
            InitializeComponent();
            LoadDrives();
        }

        private void LoadDrives()
        {
            foreach (var drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady)
                {
                    var driveItem = new TreeViewItem { Header = drive.Name, Tag = drive.RootDirectory.FullName };
                    driveItem.Expanded += DriveItem_Expanded;
                    ComputerNode.Items.Add(driveItem);
                }
            }
        }

        private void DriveItem_Expanded(object sender, RoutedEventArgs e)
        {
            var driveItem = sender as TreeViewItem;
            if (driveItem != null && driveItem.Items.Count == 0)
            {
                try
                {
                    var directoryInfo = new DirectoryInfo(driveItem.Tag.ToString());
                    foreach (var directory in directoryInfo.GetDirectories())
                    {
                        var folderItem = new TreeViewItem { Header = directory.Name, Tag = directory.FullName };
                        folderItem.Expanded += DriveItem_Expanded; // Allow further expansion
                        driveItem.Items.Add(folderItem);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading directories: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ComputerNode_Expanded(object sender, RoutedEventArgs e)
        {
            // Optional: Logic to handle when the ComputerNode is expanded
        }

        private void FolderTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (FolderTreeView.SelectedItem is TreeViewItem selectedItem)
            {
                SelectedFolder = selectedItem.Tag?.ToString(); // Use null-conditional operator
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(SelectedFolder))
            {
                DialogResult = true; // Close the dialog with OK result
                Close();
            }
            else
            {
                MessageBox.Show("Please select a folder.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}