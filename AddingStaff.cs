using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class AddingStaff : Form
    {
        public AddingStaff()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AddingStaff_Load(object sender, EventArgs e)
        {
            LoadSampleData();
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            // Set column properties after data is loaded
            if (dataGrid_staff_add.Columns.Count > 0)
            {
                // Set column headers
                dataGrid_staff_add.Columns["PFNO"].HeaderText = "PFNO";
                dataGrid_staff_add.Columns["FIRSTNAME"].HeaderText = "FIRST NAME";
                dataGrid_staff_add.Columns["LASTNAME"].HeaderText = "LAST NAME";
                dataGrid_staff_add.Columns["DATEOFBIRTH"].HeaderText = "DATE OF BIRTH";
                dataGrid_staff_add.Columns["GENDER"].HeaderText = "GENDER";
                dataGrid_staff_add.Columns["NATIONALID"].HeaderText = "NATIONAL ID";
                dataGrid_staff_add.Columns["PHONE"].HeaderText = "PHONE";
                dataGrid_staff_add.Columns["EMAIL"].HeaderText = "EMAIL";
                dataGrid_staff_add.Columns["COUNTY"].HeaderText = "COUNTY";
                dataGrid_staff_add.Columns["LOCATION"].HeaderText = "LOCATION";
                dataGrid_staff_add.Columns["DATEOFEMPLOYMENT"].HeaderText = "DATE OF EMPLOYMENT";
                dataGrid_staff_add.Columns["CATEGORY"].HeaderText = "CATEGORY";
                dataGrid_staff_add.Columns["PHOTO"].HeaderText = "PHOTO";

                // Set DataGridView properties
                dataGrid_staff_add.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dataGrid_staff_add.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGrid_staff_add.MultiSelect = false;
                dataGrid_staff_add.ReadOnly = true;
                dataGrid_staff_add.AllowUserToAddRows = false;
                dataGrid_staff_add.AllowUserToDeleteRows = false;
                dataGrid_staff_add.RowHeadersVisible = false;

                // Set specific column widths
                dataGrid_staff_add.Columns["PFNO"].Width = 60;
                dataGrid_staff_add.Columns["FIRSTNAME"].Width = 100;
                dataGrid_staff_add.Columns["LASTNAME"].Width = 100;
                dataGrid_staff_add.Columns["DATEOFBIRTH"].Width = 120;
                dataGrid_staff_add.Columns["GENDER"].Width = 80;
                dataGrid_staff_add.Columns["NATIONALID"].Width = 100;
                dataGrid_staff_add.Columns["PHONE"].Width = 120;
                dataGrid_staff_add.Columns["EMAIL"].Width = 150;
                dataGrid_staff_add.Columns["COUNTY"].Width = 100;
                dataGrid_staff_add.Columns["LOCATION"].Width = 100;
                dataGrid_staff_add.Columns["DATEOFEMPLOYMENT"].Width = 130;
                dataGrid_staff_add.Columns["CATEGORY"].Width = 100;
                dataGrid_staff_add.Columns["PHOTO"].Width = 80;

                // Format date columns
                dataGrid_staff_add.Columns["DATEOFBIRTH"].DefaultCellStyle.Format = "MM/dd/yyyy HH:mm";
                dataGrid_staff_add.Columns["DATEOFEMPLOYMENT"].DefaultCellStyle.Format = "MM/dd/yyyy HH:mm";
            }
        }

        private void LoadSampleData()
        {
            // Create a DataTable to hold the data
            DataTable staffTable = new DataTable();

            // Add columns to DataTable
            staffTable.Columns.Add("PFNO", typeof(string));
            staffTable.Columns.Add("FIRSTNAME", typeof(string));
            staffTable.Columns.Add("LASTNAME", typeof(string));
            staffTable.Columns.Add("DATEOFBIRTH", typeof(DateTime));
            staffTable.Columns.Add("GENDER", typeof(string));
            staffTable.Columns.Add("NATIONALID", typeof(string));
            staffTable.Columns.Add("PHONE", typeof(string));
            staffTable.Columns.Add("EMAIL", typeof(string));
            staffTable.Columns.Add("COUNTY", typeof(string));
            staffTable.Columns.Add("LOCATION", typeof(string));
            staffTable.Columns.Add("DATEOFEMPLOYMENT", typeof(DateTime));
            staffTable.Columns.Add("CATEGORY", typeof(string));
            staffTable.Columns.Add("PHOTO", typeof(string));

            // Add the sample data from your image
            staffTable.Rows.Add(
                "", // PFNO (empty in your data)
                "Ken",
                "Jose",
                DateTime.Parse("12/27/1982 12:00"),
                "", // GENDER (missing in your data)
                "287866",
                "0725 470 477",
                "kerjose@gmail.com",
                "Kenya",
                "Nairobi",
                DateTime.Parse("7/15/2015 12:00"),
                "Manager",
                "" // PHOTO (empty)
            );

            staffTable.Rows.Add(
                "", // PFNO (empty in your data)
                "Sammy",
                "Ongaya",
                DateTime.Parse("12/28/1998 12:00"),
                "", // GENDER (missing in your data)
                "28285641",
                "0725470477",
                "sam@gmail.com",
                "kakamega",
                "uranbi",
                DateTime.Parse("7/1/2015 12:00"),
                "Manager",
                "" // PHOTO (empty)
            );

            // Bind the DataTable to the DataGridView
            dataGrid_staff_add.DataSource = staffTable;
        }

        private void dataGrid_staff_add_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell content click if needed
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Get the clicked cell value
                var cellValue = dataGrid_staff_add.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                MessageBox.Show($"You clicked: {cellValue}");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}