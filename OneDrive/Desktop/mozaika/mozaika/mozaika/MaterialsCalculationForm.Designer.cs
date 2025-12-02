namespace mozaika
{
    partial class MaterialsCalculationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaterialsCalculationForm));
            this.flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.labelTotalCost = new System.Windows.Forms.Label();
            this.labelMaterialsCount = new System.Windows.Forms.Label();
            this.panelFilters = new System.Windows.Forms.Panel();
            this.chkShowOnlyDeficit = new System.Windows.Forms.CheckBox();
            this.labelFilter = new System.Windows.Forms.Label();
            this.panelControls.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelSummary.SuspendLayout();
            this.panelFilters.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel
            // 
            this.flowLayoutPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel.AutoScroll = true;
            this.flowLayoutPanel.BackColor = System.Drawing.SystemColors.Control;
            this.flowLayoutPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel.Location = new System.Drawing.Point(12, 140);
            this.flowLayoutPanel.Name = "flowLayoutPanel";
            this.flowLayoutPanel.Size = new System.Drawing.Size(610, 350);
            this.flowLayoutPanel.TabIndex = 0;
            // 
            // panelControls
            // 
            this.panelControls.Controls.Add(this.btnExport);
            this.panelControls.Controls.Add(this.btnRefresh);
            this.panelControls.Controls.Add(this.btnClose);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControls.Location = new System.Drawing.Point(0, 500);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(634, 45);
            this.panelControls.TabIndex = 1;
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.BackColor = System.Drawing.Color.SteelBlue;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(334, 8);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(90, 30);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "Экспорт";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(430, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 30);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.IndianRed;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(526, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 30);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panelHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelHeader.Controls.Add(this.labelSubtitle);
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Location = new System.Drawing.Point(12, 12);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(610, 60);
            this.panelHeader.TabIndex = 2;
            // 
            // labelSubtitle
            // 
            this.labelSubtitle.AutoSize = true;
            this.labelSubtitle.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Italic);
            this.labelSubtitle.Location = new System.Drawing.Point(15, 35);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(458, 17);
            this.labelSubtitle.TabIndex = 1;
            this.labelSubtitle.Text = "Расчет стоимости минимальной партии с учетом упаковки и остатков на складе";
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitle.Location = new System.Drawing.Point(15, 10);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(325, 23);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Учет материалов - Расчет партий";
            // 
            // panelSummary
            // 
            this.panelSummary.BackColor = System.Drawing.Color.LightYellow;
            this.panelSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSummary.Controls.Add(this.labelTotalCost);
            this.panelSummary.Controls.Add(this.labelMaterialsCount);
            this.panelSummary.Location = new System.Drawing.Point(12, 78);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(400, 56);
            this.panelSummary.TabIndex = 3;
            // 
            // labelTotalCost
            // 
            this.labelTotalCost.AutoSize = true;
            this.labelTotalCost.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTotalCost.Location = new System.Drawing.Point(10, 30);
            this.labelTotalCost.Name = "labelTotalCost";
            this.labelTotalCost.Size = new System.Drawing.Size(180, 17);
            this.labelTotalCost.TabIndex = 1;
            this.labelTotalCost.Text = "Общая стоимость закупки: 0 р";
            // 
            // labelMaterialsCount
            // 
            this.labelMaterialsCount.AutoSize = true;
            this.labelMaterialsCount.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelMaterialsCount.Location = new System.Drawing.Point(10, 10);
            this.labelMaterialsCount.Name = "labelMaterialsCount";
            this.labelMaterialsCount.Size = new System.Drawing.Size(132, 16);
            this.labelMaterialsCount.TabIndex = 0;
            this.labelMaterialsCount.Text = "Материалов в списке: 0";
            // 
            // panelFilters
            // 
            this.panelFilters.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFilters.Controls.Add(this.chkShowOnlyDeficit);
            this.panelFilters.Controls.Add(this.labelFilter);
            this.panelFilters.Location = new System.Drawing.Point(418, 78);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Size = new System.Drawing.Size(204, 56);
            this.panelFilters.TabIndex = 4;
            // 
            // chkShowOnlyDeficit
            // 
            this.chkShowOnlyDeficit.AutoSize = true;
            this.chkShowOnlyDeficit.Font = new System.Drawing.Font("Comic Sans MS", 8F);
            this.chkShowOnlyDeficit.Location = new System.Drawing.Point(10, 30);
            this.chkShowOnlyDeficit.Name = "chkShowOnlyDeficit";
            this.chkShowOnlyDeficit.Size = new System.Drawing.Size(185, 19);
            this.chkShowOnlyDeficit.TabIndex = 1;
            this.chkShowOnlyDeficit.Text = "Только с дефицитом запасов";
            this.chkShowOnlyDeficit.UseVisualStyleBackColor = true;
            this.chkShowOnlyDeficit.CheckedChanged += new System.EventHandler(this.chkShowOnlyDeficit_CheckedChanged);
            // 
            // labelFilter
            // 
            this.labelFilter.AutoSize = true;
            this.labelFilter.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold);
            this.labelFilter.Location = new System.Drawing.Point(10, 10);
            this.labelFilter.Name = "labelFilter";
            this.labelFilter.Size = new System.Drawing.Size(97, 16);
            this.labelFilter.TabIndex = 0;
            this.labelFilter.Text = "Фильтрация:";
            // 
            // MaterialsCalculationForm
            // 
            this.ClientSize = new System.Drawing.Size(634, 545);
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.flowLayoutPanel);
            this.Controls.Add(this.panelControls);
            this.Font = new System.Drawing.Font("Comic Sans MS", 8F);
            //this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(650, 580);
            this.Name = "MaterialsCalculationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Расчет минимальной партии материалов";
            this.panelControls.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.panelFilters.ResumeLayout(false);
            this.panelFilters.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label labelMaterialsCount;
        private System.Windows.Forms.Label labelTotalCost;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.CheckBox chkShowOnlyDeficit;
        private System.Windows.Forms.Label labelFilter;
    }
}