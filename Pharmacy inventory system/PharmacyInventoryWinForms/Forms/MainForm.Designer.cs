// Designer code (partial class) separating UI from logic
using System.Windows.Forms;

namespace PharmacyInventoryWinForms.Forms
{
    public partial class MainForm : Form
    {
        private TextBox txtName;
        private TextBox txtCategory;
        private TextBox txtPrice;
        private TextBox txtQuantity;
        private TextBox txtSearch;
        private TextBox txtMedicineID;
        private TextBox txtSaleQty;
        private Button btnAddMedicine;
        private Button btnSearch;
        private Button btnUpdateStock;
        private Button btnRecordSale;
        private Button btnViewAll;
        private DataGridView dgvMedicines;
        private Label lblName;
        private Label lblCategory;
        private Label lblPrice;
        private Label lblQuantity;
        private Label lblSearch;
        private Label lblMedicineID;
        private Label lblSaleQty;

        private void InitializeComponent()
        {
            this.txtName = new TextBox();
            this.txtCategory = new TextBox();
            this.txtPrice = new TextBox();
            this.txtQuantity = new TextBox();
            this.txtSearch = new TextBox();
            this.txtMedicineID = new TextBox();
            this.txtSaleQty = new TextBox();
            this.btnAddMedicine = new Button();
            this.btnSearch = new Button();
            this.btnUpdateStock = new Button();
            this.btnRecordSale = new Button();
            this.btnViewAll = new Button();
            this.dgvMedicines = new DataGridView();
            this.lblName = new Label();
            this.lblCategory = new Label();
            this.lblPrice = new Label();
            this.lblQuantity = new Label();
            this.lblSearch = new Label();
            this.lblMedicineID = new Label();
            this.lblSaleQty = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).BeginInit();
            this.SuspendLayout();
            // 
            // Labels
            // 
            this.lblName.Text = "Name";
            this.lblName.Left = 20; this.lblName.Top = 20; this.lblName.AutoSize = true;
            this.lblCategory.Text = "Category";
            this.lblCategory.Left = 20; this.lblCategory.Top = 60; this.lblCategory.AutoSize = true;
            this.lblPrice.Text = "Price";
            this.lblPrice.Left = 20; this.lblPrice.Top = 100; this.lblPrice.AutoSize = true;
            this.lblQuantity.Text = "Quantity";
            this.lblQuantity.Left = 20; this.lblQuantity.Top = 140; this.lblQuantity.AutoSize = true;
            this.lblSearch.Text = "Search (name/category)";
            this.lblSearch.Left = 20; this.lblSearch.Top = 220; this.lblSearch.AutoSize = true;
            this.lblMedicineID.Text = "MedicineID";
            this.lblMedicineID.Left = 20; this.lblMedicineID.Top = 180; this.lblMedicineID.AutoSize = true;
            this.lblSaleQty.Text = "Sale Qty";
            this.lblSaleQty.Left = 20; this.lblSaleQty.Top = 260; this.lblSaleQty.AutoSize = true;
            // 
            // Textboxes
            // 
            this.txtName.Left = 140; this.txtName.Top = 16; this.txtName.Width = 200;
            this.txtCategory.Left = 140; this.txtCategory.Top = 56; this.txtCategory.Width = 200;
            this.txtPrice.Left = 140; this.txtPrice.Top = 96; this.txtPrice.Width = 200;
            this.txtQuantity.Left = 140; this.txtQuantity.Top = 136; this.txtQuantity.Width = 200;
            this.txtMedicineID.Left = 140; this.txtMedicineID.Top = 176; this.txtMedicineID.Width = 200; this.txtMedicineID.ReadOnly = true;
            this.txtSearch.Left = 220; this.txtSearch.Top = 216; this.txtSearch.Width = 200;
            this.txtSaleQty.Left = 140; this.txtSaleQty.Top = 256; this.txtSaleQty.Width = 200;
            // 
            // Buttons
            // 
            this.btnAddMedicine.Text = "Add Medicine";
            this.btnAddMedicine.Left = 360; this.btnAddMedicine.Top = 16; this.btnAddMedicine.Width = 140;
            this.btnAddMedicine.Click += new System.EventHandler(this.btnAddMedicine_Click);

            this.btnUpdateStock.Text = "Update Stock";
            this.btnUpdateStock.Left = 360; this.btnUpdateStock.Top = 56; this.btnUpdateStock.Width = 140;
            this.btnUpdateStock.Click += new System.EventHandler(this.btnUpdateStock_Click);

            this.btnRecordSale.Text = "Record Sale";
            this.btnRecordSale.Left = 360; this.btnRecordSale.Top = 96; this.btnRecordSale.Width = 140;
            this.btnRecordSale.Click += new System.EventHandler(this.btnRecordSale_Click);

            this.btnSearch.Text = "Search";
            this.btnSearch.Left = 430; this.btnSearch.Top = 214; this.btnSearch.Width = 70;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnViewAll.Text = "View All";
            this.btnViewAll.Left = 510; this.btnViewAll.Top = 214; this.btnViewAll.Width = 80;
            this.btnViewAll.Click += new System.EventHandler(this.btnViewAll_Click);
            // 
            // DataGridView
            // 
            this.dgvMedicines.Left = 20; this.dgvMedicines.Top = 300; this.dgvMedicines.Width = 570; this.dgvMedicines.Height = 250;
            this.dgvMedicines.ReadOnly = true;
            this.dgvMedicines.AllowUserToAddRows = false;
            this.dgvMedicines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicines.MultiSelect = false;
            this.dgvMedicines.SelectionChanged += new System.EventHandler(this.dgvMedicines_SelectionChanged);
            // 
            // MainForm
            // 
            this.Text = "Pharmacy Inventory & Sales";
            this.Width = 620; this.Height = 620;
            this.Controls.AddRange(new Control[] {
                this.lblName,this.lblCategory,this.lblPrice,this.lblQuantity,this.lblMedicineID,this.lblSearch,this.lblSaleQty,
                this.txtName,this.txtCategory,this.txtPrice,this.txtQuantity,this.txtMedicineID,this.txtSearch,this.txtSaleQty,
                this.btnAddMedicine,this.btnUpdateStock,this.btnRecordSale,this.btnSearch,this.btnViewAll,
                this.dgvMedicines
            });
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
