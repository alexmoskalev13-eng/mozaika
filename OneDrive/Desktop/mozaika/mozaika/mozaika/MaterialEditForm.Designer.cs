namespace mozaika
{
    partial class MaterialEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {



            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.grpBatchInfo = new System.Windows.Forms.GroupBox();
            this.lblBatchInfo = new System.Windows.Forms.Label();
            this.grpMaterialData = new System.Windows.Forms.GroupBox();
            this.numMinQuantity = new System.Windows.Forms.NumericUpDown();
            this.numStockQuantity = new System.Windows.Forms.NumericUpDown();
            this.numCost = new System.Windows.Forms.NumericUpDown();
            this.numQuantityPerPack = new System.Windows.Forms.NumericUpDown();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.btnAddSupplier = new System.Windows.Forms.Button();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtType = new System.Windows.Forms.TextBox();
            this.lblMinQuantity = new System.Windows.Forms.Label();
            this.lblStockQuantity = new System.Windows.Forms.Label();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblQuantityPerPack = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.grpBatchInfo.SuspendLayout();
            this.grpMaterialData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantityPerPack)).BeginInit();
            this.panelControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(584, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(301, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ДОБАВЛЕНИЕ МАТЕРИАЛА";
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.grpBatchInfo);
            this.panelMain.Controls.Add(this.grpMaterialData);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 50);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(10);
            this.panelMain.Size = new System.Drawing.Size(584, 461);
            this.panelMain.TabIndex = 1;
            // 
            // grpBatchInfo
            // 
            this.grpBatchInfo.Controls.Add(this.lblBatchInfo);
            this.grpBatchInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpBatchInfo.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.grpBatchInfo.Location = new System.Drawing.Point(10, 300);
            this.grpBatchInfo.Name = "grpBatchInfo";
            this.grpBatchInfo.Size = new System.Drawing.Size(564, 80);
            this.grpBatchInfo.TabIndex = 1;
            this.grpBatchInfo.TabStop = false;
            this.grpBatchInfo.Text = "Информация о партии";
            // 
            // lblBatchInfo
            // 
            this.lblBatchInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBatchInfo.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblBatchInfo.Location = new System.Drawing.Point(3, 19);
            this.lblBatchInfo.Name = "lblBatchInfo";
            this.lblBatchInfo.Size = new System.Drawing.Size(558, 58);
            this.lblBatchInfo.TabIndex = 0;
            this.lblBatchInfo.Text = "Расчет будет показан после заполнения данных";
            this.lblBatchInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpMaterialData
            // 
            this.grpMaterialData.Controls.Add(this.numMinQuantity);
            this.grpMaterialData.Controls.Add(this.numStockQuantity);
            this.grpMaterialData.Controls.Add(this.numCost);
            this.grpMaterialData.Controls.Add(this.numQuantityPerPack);
            this.grpMaterialData.Controls.Add(this.cmbSupplier);
            this.grpMaterialData.Controls.Add(this.btnAddSupplier);
            this.grpMaterialData.Controls.Add(this.txtUnit);
            this.grpMaterialData.Controls.Add(this.txtDescription);
            this.grpMaterialData.Controls.Add(this.txtName);
            this.grpMaterialData.Controls.Add(this.txtType);
            this.grpMaterialData.Controls.Add(this.lblMinQuantity);
            this.grpMaterialData.Controls.Add(this.lblStockQuantity);
            this.grpMaterialData.Controls.Add(this.lblCost);
            this.grpMaterialData.Controls.Add(this.lblQuantityPerPack);
            this.grpMaterialData.Controls.Add(this.lblUnit);
            this.grpMaterialData.Controls.Add(this.lblSupplier);
            this.grpMaterialData.Controls.Add(this.lblDescription);
            this.grpMaterialData.Controls.Add(this.lblName);
            this.grpMaterialData.Controls.Add(this.lblType);
            this.grpMaterialData.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpMaterialData.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.grpMaterialData.Location = new System.Drawing.Point(10, 10);
            this.grpMaterialData.Name = "grpMaterialData";
            this.grpMaterialData.Size = new System.Drawing.Size(564, 290);
            this.grpMaterialData.TabIndex = 0;
            this.grpMaterialData.TabStop = false;
            this.grpMaterialData.Text = "Данные материала";
            // 
            // numMinQuantity
            // 
            this.numMinQuantity.DecimalPlaces = 2;
            this.numMinQuantity.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.numMinQuantity.Location = new System.Drawing.Point(400, 250);
            this.numMinQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numMinQuantity.Name = "numMinQuantity";
            this.numMinQuantity.Size = new System.Drawing.Size(150, 24);
            this.numMinQuantity.TabIndex = 9;
            this.numMinQuantity.ValueChanged += new System.EventHandler(this.numValues_ValueChanged);
            // 
            // numStockQuantity
            // 
            this.numStockQuantity.DecimalPlaces = 2;
            this.numStockQuantity.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.numStockQuantity.Location = new System.Drawing.Point(400, 220);
            this.numStockQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numStockQuantity.Name = "numStockQuantity";
            this.numStockQuantity.Size = new System.Drawing.Size(150, 24);
            this.numStockQuantity.TabIndex = 8;
            this.numStockQuantity.ValueChanged += new System.EventHandler(this.numValues_ValueChanged);
            // 
            // numCost
            // 
            this.numCost.DecimalPlaces = 2;
            this.numCost.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.numCost.Location = new System.Drawing.Point(400, 190);
            this.numCost.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numCost.Name = "numCost";
            this.numCost.Size = new System.Drawing.Size(150, 24);
            this.numCost.TabIndex = 7;
            this.numCost.ValueChanged += new System.EventHandler(this.numValues_ValueChanged);
            // 
            // numQuantityPerPack
            // 
            this.numQuantityPerPack.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.numQuantityPerPack.Location = new System.Drawing.Point(400, 160);
            this.numQuantityPerPack.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numQuantityPerPack.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantityPerPack.Name = "numQuantityPerPack";
            this.numQuantityPerPack.Size = new System.Drawing.Size(150, 24);
            this.numQuantityPerPack.TabIndex = 6;
            this.numQuantityPerPack.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantityPerPack.ValueChanged += new System.EventHandler(this.numValues_ValueChanged);
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.cmbSupplier.FormattingEnabled = true;
            this.cmbSupplier.Location = new System.Drawing.Point(150, 130);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(244, 25);
            this.cmbSupplier.TabIndex = 4;
            // 
            // btnAddSupplier
            // 
            this.btnAddSupplier.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnAddSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSupplier.Font = new System.Drawing.Font("Comic Sans MS", 8F);
            this.btnAddSupplier.ForeColor = System.Drawing.Color.White;
            this.btnAddSupplier.Location = new System.Drawing.Point(400, 130);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(150, 25);
            this.btnAddSupplier.TabIndex = 5;
            this.btnAddSupplier.Text = "Добавить поставщика";
            this.btnAddSupplier.UseVisualStyleBackColor = false;
            this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);
            // 
            // txtUnit
            // 
            this.txtUnit.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.txtUnit.Location = new System.Drawing.Point(150, 160);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(150, 24);
            this.txtUnit.TabIndex = 3;
            this.txtUnit.TextChanged += new System.EventHandler(this.txtFields_TextChanged);
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.txtDescription.Location = new System.Drawing.Point(150, 100);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(400, 24);
            this.txtDescription.TabIndex = 2;
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.txtName.Location = new System.Drawing.Point(150, 70);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(400, 24);
            this.txtName.TabIndex = 1;
            // 
            // txtType
            // 
            this.txtType.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.txtType.Location = new System.Drawing.Point(150, 40);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(400, 24);
            this.txtType.TabIndex = 0;
            // 
            // lblMinQuantity
            // 
            this.lblMinQuantity.AutoSize = true;
            this.lblMinQuantity.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblMinQuantity.Location = new System.Drawing.Point(20, 252);
            this.lblMinQuantity.Name = "lblMinQuantity";
            this.lblMinQuantity.Size = new System.Drawing.Size(124, 17);
            this.lblMinQuantity.TabIndex = 8;
            this.lblMinQuantity.Text = "Минимальное кол-во:";
            // 
            // lblStockQuantity
            // 
            this.lblStockQuantity.AutoSize = true;
            this.lblStockQuantity.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblStockQuantity.Location = new System.Drawing.Point(20, 222);
            this.lblStockQuantity.Name = "lblStockQuantity";
            this.lblStockQuantity.Size = new System.Drawing.Size(124, 17);
            this.lblStockQuantity.TabIndex = 7;
            this.lblStockQuantity.Text = "Количество на складе:";
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblCost.Location = new System.Drawing.Point(20, 192);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(61, 17);
            this.lblCost.TabIndex = 6;
            this.lblCost.Text = "Стоимость:";
            // 
            // lblQuantityPerPack
            // 
            this.lblQuantityPerPack.AutoSize = true;
            this.lblQuantityPerPack.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblQuantityPerPack.Location = new System.Drawing.Point(20, 162);
            this.lblQuantityPerPack.Name = "lblQuantityPerPack";
            this.lblQuantityPerPack.Size = new System.Drawing.Size(124, 17);
            this.lblQuantityPerPack.TabIndex = 5;
            this.lblQuantityPerPack.Text = "Кол-во в упаковке:";
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblUnit.Location = new System.Drawing.Point(306, 163);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(88, 17);
            this.lblUnit.TabIndex = 4;
            this.lblUnit.Text = "Ед. измерения:";
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblSupplier.Location = new System.Drawing.Point(20, 133);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(72, 17);
            this.lblSupplier.TabIndex = 3;
            this.lblSupplier.Text = "Поставщик:";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblDescription.Location = new System.Drawing.Point(20, 103);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(69, 17);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Описание:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblName.Location = new System.Drawing.Point(20, 73);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(124, 17);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Наименование:";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblType.Location = new System.Drawing.Point(20, 43);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(37, 17);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Тип:";
            // 
            // panelControls
            // 
            this.panelControls.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelControls.Controls.Add(this.btnCancel);
            this.panelControls.Controls.Add(this.btnSave);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControls.Location = new System.Drawing.Point(0, 511);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(584, 50);
            this.panelControls.TabIndex = 2;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.IndianRed;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(474, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(368, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // MaterialEditForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(584, 561);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelControls);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(600, 600);
            this.Name = "MaterialEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Добавление материала";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MaterialEditForm_KeyDown);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.grpBatchInfo.ResumeLayout(false);
            this.grpMaterialData.ResumeLayout(false);
            this.grpMaterialData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantityPerPack)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.GroupBox grpMaterialData;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblQuantityPerPack;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label lblStockQuantity;
        private System.Windows.Forms.Label lblMinQuantity;
        private System.Windows.Forms.NumericUpDown numMinQuantity;
        private System.Windows.Forms.NumericUpDown numStockQuantity;
        private System.Windows.Forms.NumericUpDown numCost;
        private System.Windows.Forms.NumericUpDown numQuantityPerPack;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Button btnAddSupplier;
        private System.Windows.Forms.GroupBox grpBatchInfo;
        private System.Windows.Forms.Label lblBatchInfo;
    }
}