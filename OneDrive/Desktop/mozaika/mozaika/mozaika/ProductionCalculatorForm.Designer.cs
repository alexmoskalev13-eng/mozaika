using System.Windows.Forms;

namespace mozaika
{
    partial class ProductionCalculatorForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Button btnClose;
        private Panel panelMain;
        private GroupBox groupBoxInput;
        private ComboBox cmbProductType;
        private Label label1;
        private Label label2;
        private ComboBox cmbMaterialType;
        private Label label3;
        private TextBox txtRawMaterial;
        private Label label4;
        private TextBox txtParam1;
        private Label label5;
        private TextBox txtParam2;
        private Label label6;
        private TextBox txtProductCoefficient;
        private GroupBox groupBoxLoss;
        private TrackBar trackBarLoss;
        private TextBox txtLossPercent;
        private Label label7;
        private Label lblLossPercent;
        private Panel panelResult;
        private Label lblResult;
        private Label lblResultValue;
        private Button btnCalculate;
        private Button btnVisualize;
        private Panel panelVisualization;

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
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelVisualization = new System.Windows.Forms.Panel();
            this.btnVisualize = new System.Windows.Forms.Button();
            this.panelResult = new System.Windows.Forms.Panel();
            this.lblResultValue = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.groupBoxLoss = new System.Windows.Forms.GroupBox();
            this.lblLossPercent = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtLossPercent = new System.Windows.Forms.TextBox();
            this.trackBarLoss = new System.Windows.Forms.TrackBar();
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.txtProductCoefficient = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtParam2 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtParam1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtRawMaterial = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbMaterialType = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbProductType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelVisualization.SuspendLayout();
            this.panelResult.SuspendLayout();
            this.groupBoxLoss.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarLoss)).BeginInit();
            this.groupBoxInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.panelHeader.Controls.Add(this.btnClose);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(600, 60);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelHeader_MouseDown);
            this.panelHeader.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelHeader_MouseMove);
            this.panelHeader.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelHeader_MouseUp);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(550, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(50, 60);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "×";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(306, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Калькулятор производства";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Controls.Add(this.panelVisualization);
            this.panelMain.Controls.Add(this.panelResult);
            this.panelMain.Controls.Add(this.btnCalculate);
            this.panelMain.Controls.Add(this.groupBoxLoss);
            this.panelMain.Controls.Add(this.groupBoxInput);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 60);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(600, 640);
            this.panelMain.TabIndex = 1;
            // 
            // panelVisualization
            // 
            this.panelVisualization.Controls.Add(this.btnVisualize);
            this.panelVisualization.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelVisualization.Location = new System.Drawing.Point(20, 470);
            this.panelVisualization.Name = "panelVisualization";
            this.panelVisualization.Size = new System.Drawing.Size(560, 60);
            this.panelVisualization.TabIndex = 4;
            // 
            // btnVisualize
            // 
            this.btnVisualize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.btnVisualize.FlatAppearance.BorderSize = 0;
            this.btnVisualize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVisualize.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnVisualize.ForeColor = System.Drawing.Color.White;
            this.btnVisualize.Location = new System.Drawing.Point(0, 10);
            this.btnVisualize.Name = "btnVisualize";
            this.btnVisualize.Size = new System.Drawing.Size(560, 40);
            this.btnVisualize.TabIndex = 0;
            this.btnVisualize.Text = "📊 Показать визуализацию расчета";
            this.btnVisualize.UseVisualStyleBackColor = false;
            this.btnVisualize.Click += new System.EventHandler(this.btnVisualize_Click);
            // 
            // panelResult
            // 
            this.panelResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelResult.Controls.Add(this.lblResultValue);
            this.panelResult.Controls.Add(this.lblResult);
            this.panelResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelResult.Location = new System.Drawing.Point(20, 410);
            this.panelResult.Name = "panelResult";
            this.panelResult.Size = new System.Drawing.Size(560, 60);
            this.panelResult.TabIndex = 3;
            // 
            // lblResultValue
            // 
            this.lblResultValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResultValue.Font = new System.Drawing.Font("Comic Sans MS", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblResultValue.Location = new System.Drawing.Point(150, 0);
            this.lblResultValue.Name = "lblResultValue";
            this.lblResultValue.Size = new System.Drawing.Size(410, 60);
            this.lblResultValue.TabIndex = 1;
            this.lblResultValue.Text = "0 единиц";
            this.lblResultValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblResult
            // 
            this.lblResult.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblResult.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblResult.Location = new System.Drawing.Point(0, 0);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(150, 60);
            this.lblResult.TabIndex = 0;
            this.lblResult.Text = "Результат:";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.SteelBlue;
            this.btnCalculate.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(20, 370);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(560, 40);
            this.btnCalculate.TabIndex = 2;
            this.btnCalculate.Text = "🧮 Рассчитать";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // groupBoxLoss
            // 
            this.groupBoxLoss.Controls.Add(this.lblLossPercent);
            this.groupBoxLoss.Controls.Add(this.label7);
            this.groupBoxLoss.Controls.Add(this.txtLossPercent);
            this.groupBoxLoss.Controls.Add(this.trackBarLoss);
            this.groupBoxLoss.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxLoss.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxLoss.Location = new System.Drawing.Point(20, 240);
            this.groupBoxLoss.Name = "groupBoxLoss";
            this.groupBoxLoss.Size = new System.Drawing.Size(560, 130);
            this.groupBoxLoss.TabIndex = 1;
            this.groupBoxLoss.TabStop = false;
            this.groupBoxLoss.Text = "📉 Потери материала";
            // 
            // lblLossPercent
            // 
            this.lblLossPercent.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLossPercent.Location = new System.Drawing.Point(470, 40);
            this.lblLossPercent.Name = "lblLossPercent";
            this.lblLossPercent.Size = new System.Drawing.Size(80, 35);
            this.lblLossPercent.TabIndex = 3;
            this.lblLossPercent.Text = "0%";
            this.lblLossPercent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(20, 80);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(145, 24);
            this.label7.TabIndex = 2;
            this.label7.Text = "Процент потерь:";
            // 
            // txtLossPercent
            // 
            this.txtLossPercent.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtLossPercent.Location = new System.Drawing.Point(180, 77);
            this.txtLossPercent.Name = "txtLossPercent";
            this.txtLossPercent.Size = new System.Drawing.Size(80, 29);
            this.txtLossPercent.TabIndex = 1;
            this.txtLossPercent.Text = "0";
            this.txtLossPercent.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtLossPercent.TextChanged += new System.EventHandler(this.txtLossPercent_TextChanged);
            this.txtLossPercent.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLossPercent_KeyPress);
            // 
            // trackBarLoss
            // 
            this.trackBarLoss.Location = new System.Drawing.Point(20, 40);
            this.trackBarLoss.Maximum = 30;
            this.trackBarLoss.Name = "trackBarLoss";
            this.trackBarLoss.Size = new System.Drawing.Size(440, 69);
            this.trackBarLoss.TabIndex = 0;
            this.trackBarLoss.TickFrequency = 5;
            this.trackBarLoss.Scroll += new System.EventHandler(this.trackBarLoss_Scroll);
            // 
            // groupBoxInput
            // 
            this.groupBoxInput.Controls.Add(this.txtProductCoefficient);
            this.groupBoxInput.Controls.Add(this.label6);
            this.groupBoxInput.Controls.Add(this.txtParam2);
            this.groupBoxInput.Controls.Add(this.label5);
            this.groupBoxInput.Controls.Add(this.txtParam1);
            this.groupBoxInput.Controls.Add(this.label4);
            this.groupBoxInput.Controls.Add(this.txtRawMaterial);
            this.groupBoxInput.Controls.Add(this.label3);
            this.groupBoxInput.Controls.Add(this.cmbMaterialType);
            this.groupBoxInput.Controls.Add(this.label2);
            this.groupBoxInput.Controls.Add(this.cmbProductType);
            this.groupBoxInput.Controls.Add(this.label1);
            this.groupBoxInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxInput.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxInput.Location = new System.Drawing.Point(20, 20);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(560, 220);
            this.groupBoxInput.TabIndex = 0;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = "📦 Входные данные";
            // 
            // txtProductCoefficient
            // 
            this.txtProductCoefficient.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtProductCoefficient.Location = new System.Drawing.Point(420, 170);
            this.txtProductCoefficient.Name = "txtProductCoefficient";
            this.txtProductCoefficient.Size = new System.Drawing.Size(120, 29);
            this.txtProductCoefficient.TabIndex = 11;
            this.txtProductCoefficient.Text = "1,0";
            this.txtProductCoefficient.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtProductCoefficient.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductCoefficient_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(300, 173);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 24);
            this.label6.TabIndex = 10;
            this.label6.Text = "Коэффициент:";
            // 
            // txtParam2
            // 
            this.txtParam2.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtParam2.Location = new System.Drawing.Point(420, 135);
            this.txtParam2.Name = "txtParam2";
            this.txtParam2.Size = new System.Drawing.Size(120, 29);
            this.txtParam2.TabIndex = 9;
            this.txtParam2.Text = "1,0";
            this.txtParam2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtParam2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParam2_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(300, 138);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 24);
            this.label5.TabIndex = 8;
            this.label5.Text = "Параметр 2:";
            // 
            // txtParam1
            // 
            this.txtParam1.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtParam1.Location = new System.Drawing.Point(420, 100);
            this.txtParam1.Name = "txtParam1";
            this.txtParam1.Size = new System.Drawing.Size(120, 29);
            this.txtParam1.TabIndex = 7;
            this.txtParam1.Text = "1,0";
            this.txtParam1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtParam1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParam1_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(300, 103);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 24);
            this.label4.TabIndex = 6;
            this.label4.Text = "Параметр 1:";
            // 
            // txtRawMaterial
            // 
            this.txtRawMaterial.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtRawMaterial.Location = new System.Drawing.Point(420, 65);
            this.txtRawMaterial.Name = "txtRawMaterial";
            this.txtRawMaterial.Size = new System.Drawing.Size(120, 29);
            this.txtRawMaterial.TabIndex = 5;
            this.txtRawMaterial.Text = "1000";
            this.txtRawMaterial.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRawMaterial.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRawMaterial_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(300, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 24);
            this.label3.TabIndex = 4;
            this.label3.Text = "Сырье:";
            // 
            // cmbMaterialType
            // 
            this.cmbMaterialType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaterialType.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbMaterialType.FormattingEnabled = true;
            this.cmbMaterialType.Items.AddRange(new object[] {
            "Глина",
            "Песок",
            "Пигменты",
            "Глазурь",
            "Добавки"});
            this.cmbMaterialType.Location = new System.Drawing.Point(150, 100);
            this.cmbMaterialType.Name = "cmbMaterialType";
            this.cmbMaterialType.Size = new System.Drawing.Size(120, 32);
            this.cmbMaterialType.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(20, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Тип материала:";
            // 
            // cmbProductType
            // 
            this.cmbProductType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductType.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbProductType.FormattingEnabled = true;
            this.cmbProductType.Items.AddRange(new object[] {
            "Напольная плитка",
            "Настенная плитка",
            "Декоративная плитка",
            "Бордюры",
            "Мозаика"});
            this.cmbProductType.Location = new System.Drawing.Point(150, 65);
            this.cmbProductType.Name = "cmbProductType";
            this.cmbProductType.Size = new System.Drawing.Size(120, 32);
            this.cmbProductType.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(20, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Тип продукции:";
            // 
            // ProductionCalculatorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 700);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ProductionCalculatorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Калькулятор производства";
            this.Load += new System.EventHandler(this.ProductionCalculatorForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelVisualization.ResumeLayout(false);
            this.panelResult.ResumeLayout(false);
            this.groupBoxLoss.ResumeLayout(false);
            this.groupBoxLoss.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarLoss)).EndInit();
            this.groupBoxInput.ResumeLayout(false);
            this.groupBoxInput.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}