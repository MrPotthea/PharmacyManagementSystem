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
    public partial class Selling : Form
    {
        // Timer for updating time display - using Windows.Forms.Timer
        private System.Windows.Forms.Timer timeUpdateTimer;

        public Selling()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadSampleData();
            SetupDateTimeDisplay();
        }

        private void Selling_Load(object sender, EventArgs e)
        {
            // Additional load logic if needed
        }

        private void SetupDateTimeDisplay()
        {
            // Initialize and configure the timer for updating time
            timeUpdateTimer = new System.Windows.Forms.Timer();
            timeUpdateTimer.Interval = 1000; // 1 second interval for live seconds display
            timeUpdateTimer.Tick += Timer_Tick;
            timeUpdateTimer.Start();

            // Initial time display
            UpdateDateTimeLabel();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Update the time label every second (live hh:mm:ss AM/PM)
            UpdateDateTimeLabel();
        }

        private void UpdateDateTimeLabel()
        {
            // Get Cambodia, Phnom Penh time zone
            TimeZoneInfo cambodiaTimeZone;
            try
            {
                // Try to get the Asia/Phnom_Penh time zone
                cambodiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Phnom_Penh");
            }
            catch
            {
                try
                {
                    // Fallback for Windows systems
                    cambodiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                }
                catch
                {
                    // Ultimate fallback - UTC+7
                    cambodiaTimeZone = TimeZoneInfo.CreateCustomTimeZone("Indochina Time", TimeSpan.FromHours(7), "ICT", "ICT");
                }
            }

            // Get current time in Cambodia, Phnom Penh
            DateTime cambodiaNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, cambodiaTimeZone);

            // Format time with hours, minutes, and SECONDS - 12-hour format with AM/PM
            string timeString = cambodiaNow.ToString("h:mm:ss tt"); // 2:35:22 PM format

            // Combine: Display Cambodia, Phnom Penh with time
            label_time.Text = $"Cambodia, Phnom Penh {timeString}";

            // Make the label visible and style it
            label_time.Visible = true;
            label_time.ForeColor = Color.FromArgb(52, 73, 94);
            label_time.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        // Method to temporarily show a message in the time label
        private void ShowTemporaryMessage(string message, int durationMs = 3000)
        {
            // Save current text and color
            string originalText = label_time.Text;
            Color originalColor = label_time.ForeColor;

            // Show message
            label_time.Text = message;
            label_time.ForeColor = Color.FromArgb(52, 73, 94);

            // Create a timer to restore the original time
            System.Windows.Forms.Timer messageTimer = new System.Windows.Forms.Timer();
            messageTimer.Interval = durationMs;
            messageTimer.Tick += (s, e) =>
            {
                // Restore original time display with live seconds
                UpdateDateTimeLabel();
                label_time.ForeColor = originalColor;

                // Stop and dispose the timer
                messageTimer.Stop();
                messageTimer.Dispose();
            };
            messageTimer.Start();
        }

        private void SetupDataGridView()
        {
            // Configure DataGridView properties
            dataGridView_sale.AllowUserToAddRows = false;
            dataGridView_sale.AllowUserToDeleteRows = true;
            dataGridView_sale.ReadOnly = false;
            dataGridView_sale.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView_sale.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView_sale.MultiSelect = false;
            dataGridView_sale.RowHeadersVisible = false;
            dataGridView_sale.BackgroundColor = Color.White;
            dataGridView_sale.BorderStyle = BorderStyle.None;
            dataGridView_sale.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView_sale.GridColor = Color.FromArgb(230, 230, 230);
            dataGridView_sale.Font = new Font("Segoe UI", 10F);
            dataGridView_sale.RowTemplate.Height = 35;

            // Clear any existing columns
            dataGridView_sale.Columns.Clear();

            // Add ONLY the 7 columns as requested:
            // 1. Select, 2. Item Id, 3. Drug Name, 4. Quantity, 5. Price, 6. Total Amount, 7. Units
            // NO ACTION COLUMN

            // 1. Select column (CheckBox)
            DataGridViewCheckBoxColumn selectColumn = new DataGridViewCheckBoxColumn();
            selectColumn.HeaderText = "Select";
            selectColumn.Name = "Select";
            selectColumn.Width = 60;
            selectColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            selectColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView_sale.Columns.Add(selectColumn);

            // 2. Item Id column
            DataGridViewTextBoxColumn itemIdColumn = new DataGridViewTextBoxColumn();
            itemIdColumn.HeaderText = "Item Id";
            itemIdColumn.Name = "ItemId";
            itemIdColumn.Width = 70;
            itemIdColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView_sale.Columns.Add(itemIdColumn);

            // 3. Drug Name column
            DataGridViewTextBoxColumn drugNameColumn = new DataGridViewTextBoxColumn();
            drugNameColumn.HeaderText = "Drug Name";
            drugNameColumn.Name = "DrugName";
            drugNameColumn.Width = 180;
            drugNameColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView_sale.Columns.Add(drugNameColumn);

            // 4. Quantity column
            DataGridViewTextBoxColumn quantityColumn = new DataGridViewTextBoxColumn();
            quantityColumn.HeaderText = "Quantity";
            quantityColumn.Name = "Quantity";
            quantityColumn.Width = 80;
            quantityColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            quantityColumn.DefaultCellStyle.Format = "N0";
            dataGridView_sale.Columns.Add(quantityColumn);

            // 5. Price column
            DataGridViewTextBoxColumn priceColumn = new DataGridViewTextBoxColumn();
            priceColumn.HeaderText = "Price";
            priceColumn.Name = "Price";
            priceColumn.Width = 90;
            priceColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            priceColumn.DefaultCellStyle.Format = "C2";
            priceColumn.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("en-US");
            dataGridView_sale.Columns.Add(priceColumn);

            // 6. Total Amount column
            DataGridViewTextBoxColumn totalColumn = new DataGridViewTextBoxColumn();
            totalColumn.HeaderText = "Total Amount";
            totalColumn.Name = "TotalAmount";
            totalColumn.Width = 120;
            totalColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            totalColumn.DefaultCellStyle.Format = "C2";
            totalColumn.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("en-US");
            totalColumn.ReadOnly = true; // Auto-calculated, not editable
            dataGridView_sale.Columns.Add(totalColumn);

            // 7. Units column
            DataGridViewTextBoxColumn unitsColumn = new DataGridViewTextBoxColumn();
            unitsColumn.HeaderText = "Units";
            unitsColumn.Name = "Units";
            unitsColumn.Width = 80;
            unitsColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView_sale.Columns.Add(unitsColumn);

            // NO ACTION COLUMN - exactly as requested

            // Set column header style
            dataGridView_sale.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dataGridView_sale.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView_sale.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView_sale.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView_sale.ColumnHeadersHeight = 40;

            // Attach events for auto-calculation
            dataGridView_sale.CellValueChanged += DataGridView_sale_CellValueChanged;
            dataGridView_sale.CellEndEdit += DataGridView_sale_CellEndEdit;
        }

        private void LoadSampleData()
        {
            // Add sample data for testing - exactly 7 columns
            // Select, Item Id, Drug Name, Quantity, Price, Total Amount, Units
            dataGridView_sale.Rows.Add(false, "5", "Amoxil", 20, 90.00m, 1800.00m, "mqs");
            dataGridView_sale.Rows.Add(false, "6", "Fansida", 2, 8.00m, 16.00m, "qms");
            dataGridView_sale.Rows.Add(false, "7", "Paracetamol", 50, 2.50m, 125.00m, "tabs");
            dataGridView_sale.Rows.Add(false, "8", "Quinine", 100, 4.00m, 400.00m, "ml");
            dataGridView_sale.Rows.Add(false, "9", "Amoxicillin", 30, 5.00m, 150.00m, "caps");

            // Update grand total after loading data
            UpdateGrandTotal();
        }

        private void DataGridView_sale_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Auto-calculate Total Amount when Quantity or Price changes
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_sale.Rows[e.RowIndex];

                // Check if Quantity or Price column changed
                if (e.ColumnIndex == dataGridView_sale.Columns["Quantity"].Index ||
                    e.ColumnIndex == dataGridView_sale.Columns["Price"].Index)
                {
                    if (row.Cells["Quantity"].Value != null && row.Cells["Price"].Value != null)
                    {
                        try
                        {
                            decimal quantity = Convert.ToDecimal(row.Cells["Quantity"].Value);
                            decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                            decimal total = quantity * price;

                            row.Cells["TotalAmount"].Value = total;

                            // Update grand total
                            UpdateGrandTotal();
                        }
                        catch (Exception ex)
                        {
                            // Handle conversion error
                            Console.WriteLine($"Error calculating total: {ex.Message}");
                        }
                    }
                }
            }
        }

        private void DataGridView_sale_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Format values after editing
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_sale.Rows[e.RowIndex];

                // Format Price column
                if (e.ColumnIndex == dataGridView_sale.Columns["Price"].Index)
                {
                    if (row.Cells["Price"].Value != null)
                    {
                        if (decimal.TryParse(row.Cells["Price"].Value.ToString(), out decimal price))
                        {
                            row.Cells["Price"].Value = price;
                        }
                        else
                        {
                            row.Cells["Price"].Value = 0;
                        }
                    }
                }

                // Format Quantity column - ensure it's not negative
                if (e.ColumnIndex == dataGridView_sale.Columns["Quantity"].Index)
                {
                    if (row.Cells["Quantity"].Value != null)
                    {
                        if (int.TryParse(row.Cells["Quantity"].Value.ToString(), out int quantity))
                        {
                            if (quantity < 0)
                            {
                                row.Cells["Quantity"].Value = 0;
                                MessageBox.Show("Quantity cannot be negative. Set to 0.", "Invalid Input",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        else
                        {
                            row.Cells["Quantity"].Value = 0;
                        }
                    }
                }
            }
        }

        private void UpdateGrandTotal()
        {
            decimal grandTotal = 0;
            foreach (DataGridViewRow row in dataGridView_sale.Rows)
            {
                if (row.Cells["TotalAmount"].Value != null && row.Cells["TotalAmount"].Value != DBNull.Value)
                {
                    if (decimal.TryParse(row.Cells["TotalAmount"].Value.ToString(), out decimal total))
                    {
                        grandTotal += total;
                    }
                }
            }

            // You can display the grand total in a label or status strip
            // For example, if you have a label named lblGrandTotal:
            // lblGrandTotal.Text = grandTotal.ToString("C2");

            // Raise an event for grand total updates
            OnGrandTotalUpdated(grandTotal);
        }

        // Event for grand total updates
        public event EventHandler<decimal> GrandTotalUpdated;
        protected virtual void OnGrandTotalUpdated(decimal grandTotal)
        {
            GrandTotalUpdated?.Invoke(this, grandTotal);
        }

        // Public methods to interact with the DataGridView

        public void AddSaleItem(int itemId, string drugName, int quantity, decimal price, string units)
        {
            decimal total = quantity * price;
            dataGridView_sale.Rows.Add(false, itemId, drugName, quantity, price, total, units);
            UpdateGrandTotal();

            // Show notification in time label
            ShowTemporaryMessage($"✓ Added: {drugName} ({quantity} {units})", 3000);
        }

        public void RemoveSelectedItems()
        {
            int removedCount = 0;
            for (int i = dataGridView_sale.Rows.Count - 1; i >= 0; i--)
            {
                DataGridViewRow row = dataGridView_sale.Rows[i];
                if (!row.IsNewRow && row.Cells["Select"].Value != null)
                {
                    if (Convert.ToBoolean(row.Cells["Select"].Value) == true)
                    {
                        dataGridView_sale.Rows.RemoveAt(i);
                        removedCount++;
                    }
                }
            }
            UpdateGrandTotal();

            if (removedCount > 0)
            {
                // Show notification in time label
                ShowTemporaryMessage($"✓ Removed {removedCount} item(s)", 3000);
            }
        }

        public DataTable GetSalesData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ItemId", typeof(int));
            dt.Columns.Add("DrugName", typeof(string));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("Price", typeof(decimal));
            dt.Columns.Add("TotalAmount", typeof(decimal));
            dt.Columns.Add("Units", typeof(string));

            foreach (DataGridViewRow row in dataGridView_sale.Rows)
            {
                if (!row.IsNewRow)
                {
                    // Only add rows that have valid data
                    if (row.Cells["ItemId"].Value != null && row.Cells["DrugName"].Value != null)
                    {
                        DataRow dr = dt.NewRow();
                        dr["ItemId"] = Convert.ToInt32(row.Cells["ItemId"].Value);
                        dr["DrugName"] = row.Cells["DrugName"].Value?.ToString();
                        dr["Quantity"] = Convert.ToInt32(row.Cells["Quantity"].Value ?? 0);
                        dr["Price"] = Convert.ToDecimal(row.Cells["Price"].Value ?? 0);
                        dr["TotalAmount"] = Convert.ToDecimal(row.Cells["TotalAmount"].Value ?? 0);
                        dr["Units"] = row.Cells["Units"].Value?.ToString();
                        dt.Rows.Add(dr);
                    }
                }
            }
            return dt;
        }

        public void ClearAllItems()
        {
            dataGridView_sale.Rows.Clear();
            UpdateGrandTotal();

            // Show notification in time label
            ShowTemporaryMessage("✓ All items cleared", 3000);
        }

        // Get selected items count
        public int GetSelectedItemsCount()
        {
            int count = 0;
            foreach (DataGridViewRow row in dataGridView_sale.Rows)
            {
                if (!row.IsNewRow && row.Cells["Select"].Value != null)
                {
                    if (Convert.ToBoolean(row.Cells["Select"].Value) == true)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        // Select/Deselect all items
        public void SelectAllItems(bool selectAll)
        {
            foreach (DataGridViewRow row in dataGridView_sale.Rows)
            {
                if (!row.IsNewRow)
                {
                    row.Cells["Select"].Value = selectAll;
                }
            }

            // Show notification in time label
            string action = selectAll ? "✓ All items selected" : "✓ All items deselected";
            ShowTemporaryMessage(action, 2000);
        }

        private void dataGridView_sale_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell content click - required by the designer
            // You can add additional logic here if needed
            // For example, toggle select checkbox when cell is clicked
            if (e.RowIndex >= 0 && e.ColumnIndex == dataGridView_sale.Columns["Select"].Index)
            {
                // Checkbox will toggle automatically, but you can add logic here
                dataGridView_sale.EndEdit();

                // Optional: Show selected count
                int selectedCount = GetSelectedItemsCount();
                if (selectedCount > 0)
                {
                    ShowTemporaryMessage($"{selectedCount} item(s) selected", 2000);
                }
                else
                {
                    ShowTemporaryMessage("No items selected", 2000);
                }
            }
        }

        private void label_time_Click(object sender, EventArgs e)
        {
            // Get Cambodia, Phnom Penh time zone
            TimeZoneInfo cambodiaTimeZone;
            try
            {
                cambodiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Phnom_Penh");
            }
            catch
            {
                try
                {
                    cambodiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                }
                catch
                {
                    cambodiaTimeZone = TimeZoneInfo.CreateCustomTimeZone("Indochina Time", TimeSpan.FromHours(7), "ICT", "ICT");
                }
            }

            // Get current time in Cambodia, Phnom Penh
            DateTime cambodiaNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, cambodiaTimeZone);

            // Format with milliseconds for precision
            string fullDateTime = cambodiaNow.ToString("dddd, MMMM dd, yyyy");
            string fullTimeWithSeconds = cambodiaNow.ToString("h:mm:ss tt");
            string fullTimeWithMs = cambodiaNow.ToString("h:mm:ss.fff tt");

            MessageBox.Show(
                $"🇰🇭 Cambodia, Phnom Penh Time\n\n" +
                $"Date: {fullDateTime}\n" +
                $"Time: {fullTimeWithSeconds}\n" +
                $"With milliseconds: {fullTimeWithMs}\n\n" +
                $"Time Zone: Indochina Time (UTC+7)",
                "Cambodia - Phnom Penh Current Time",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Override Dispose to clean up timer
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (timeUpdateTimer != null)
                {
                    timeUpdateTimer.Stop();
                    timeUpdateTimer.Dispose();
                }
            }
            base.Dispose(disposing);
        }
    }
}