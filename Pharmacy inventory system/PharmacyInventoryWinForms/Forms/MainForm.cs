using System;
using System.Data;
using System.Windows.Forms;
using PharmacyInventoryWinForms.Data;
using PharmacyInventoryWinForms.Models;

namespace PharmacyInventoryWinForms.Forms
{
    public partial class MainForm : Form
    {
        private readonly PharmacyRepository _repo = new PharmacyRepository();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadAllMedicines();
        }

        private void LoadAllMedicines()
        {
            try
            {
                dgvMedicines.DataSource = _repo.GetAllMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load medicines. {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtPrice.Text, out var price))
                {
                    MessageBox.Show("Price must be a valid number."); return;
                }
                if (!int.TryParse(txtQuantity.Text, out var qty) || qty < 0)
                {
                    MessageBox.Show("Quantity must be a non-negative integer."); return;
                }

                var m = new Medicine
                {
                    Name = txtName.Text.Trim(),
                    Category = txtCategory.Text.Trim(),
                    Price = price,
                    Quantity = qty
                };

                if (string.IsNullOrWhiteSpace(m.Name) || string.IsNullOrWhiteSpace(m.Category))
                {
                    MessageBox.Show("Name and Category are required."); return;
                }

                _repo.AddMedicine(m);
                MessageBox.Show("Medicine added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearEntryFields();
                LoadAllMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add medicine. {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                dgvMedicines.DataSource = _repo.SearchMedicines(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed. {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadAllMedicines();
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMedicineID.Text, out var id))
                {
                    MessageBox.Show("Select a medicine or enter a valid MedicineID."); return;
                }
                if (!int.TryParse(txtQuantity.Text, out var qty) || qty < 0)
                {
                    MessageBox.Show("Quantity must be a non-negative integer."); return;
                }
                _repo.UpdateStock(id, qty);
                MessageBox.Show("Stock updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update stock. {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRecordSale_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMedicineID.Text, out var id))
                {
                    MessageBox.Show("Select a medicine or enter a valid MedicineID."); return;
                }
                if (!int.TryParse(txtSaleQty.Text, out var saleQty) || saleQty <= 0)
                {
                    MessageBox.Show("Sale quantity must be a positive integer."); return;
                }
                _repo.RecordSale(id, saleQty);
                MessageBox.Show("Sale recorded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to record sale. {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMedicines_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow != null && dgvMedicines.CurrentRow.DataBoundItem is DataRowView drv)
            {
                txtMedicineID.Text = drv["MedicineID"].ToString();
                txtName.Text = drv["Name"].ToString();
                txtCategory.Text = drv["Category"].ToString();
                txtPrice.Text = drv["Price"].ToString();
                txtQuantity.Text = drv["Quantity"].ToString();
            }
        }

        private void ClearEntryFields()
        {
            txtName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }
    }
}
