using System.Windows.Forms;

namespace mozaika
{
    partial class CalculationVisualizationForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Button btnClose;
        private Panel panelSteps;
        private Panel panelStep1;
        private Label lblStep1;
        private Label lblRawMaterial;
        private Label lblProductParams;
        private Label lblCoefficient;
        private Label lblLoss;
        private Panel panelStep2;
        private Label lblStep2;
        private Label lblMaterialPerUnit;
        private ProgressBar progressMaterial;
        private Panel panelStep3;
        private Label lblStep3;
        private Label lblLossCalculation;
        private Label lblEffectiveMaterial;
        private Panel panelLossVisualization;
        private Panel panelMaterial;
        private Panel panelLoss;
        private Label label5;
        private Label label6;
        private Panel panelStep4;
        private Label lblStep4;
        private Label lblFinalCalculation;
        private Label lblRounding;
        private Label lblFinalResult;
        private Button btnOK;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelSteps = new System.Windows.Forms.Panel();
            this.panelStep4 = new System.Windows.Forms.Panel();
            this.lblFinalResult = new System.Windows.Forms.Label();
            this.lblRounding = new System.Windows.Forms.Label();
            this.lblFinalCalculation = new System.Windows.Forms.Label();
            this.lblStep4 = new System.Windows.Forms.Label();
            this.panelStep3 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panelLossVisualization = new System.Windows.Forms.Panel();
            this.panelLoss = new System.Windows.Forms.Panel();
            this.panelMaterial = new System.Windows.Forms.Panel();
            this.lblEffectiveMaterial = new System.Windows.Forms.Label();
            this.lblLossCalculation = new System.Windows.Forms.Label();
            this.lblStep3 = new System.Windows.Forms.Label();
            this.panelStep2 = new System.Windows.Forms.Panel();
            this.progressMaterial = new System.Windows.Forms.ProgressBar();
            this.lblMaterialPerUnit = new System.Windows.Forms.Label();
            this.lblStep2 = new System.Windows.Forms.Label();
            this.panelStep1 = new System.Windows.Forms.Panel();
            this.lblLoss = new System.Windows.Forms.Label();
            this.lblCoefficient = new System.Windows.Forms.Label();
            this.lblProductParams = new System.Windows.Forms.Label();
            this.lblRawMaterial = new System.Windows.Forms.Label();
            this.lblStep1 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelSteps.SuspendLayout();
            this.panelStep4.SuspendLayout();
            this.panelStep3.SuspendLayout();
            this.panelLossVisualization.SuspendLayout();
            this.panelStep2.SuspendLayout();
            this.panelStep1.SuspendLayout();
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
            this.panelHeader.Size = new System.Drawing.Size(700, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(650, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(50, 50);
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
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(277, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Визуализация расчета";
            // 
            // panelSteps
            // 
            this.panelSteps.AutoScroll = true;
            this.panelSteps.BackColor = System.Drawing.Color.White;
            this.panelSteps.Controls.Add(this.panelStep4);
            this.panelSteps.Controls.Add(this.panelStep3);
            this.panelSteps.Controls.Add(this.panelStep2);
            this.panelSteps.Controls.Add(this.panelStep1);
            this.panelSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSteps.Location = new System.Drawing.Point(0, 50);
            this.panelSteps.Name = "panelSteps";
            this.panelSteps.Padding = new System.Windows.Forms.Padding(20);
            this.panelSteps.Size = new System.Drawing.Size(700, 644);
            this.panelSteps.TabIndex = 1;
            // 
            // panelStep4
            // 
            this.panelStep4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelStep4.Controls.Add(this.btnOK);
            this.panelStep4.Controls.Add(this.lblFinalResult);
            this.panelStep4.Controls.Add(this.lblRounding);
            this.panelStep4.Controls.Add(this.lblFinalCalculation);
            this.panelStep4.Controls.Add(this.lblStep4);
            this.panelStep4.Location = new System.Drawing.Point(23, 480);
            this.panelStep4.Name = "panelStep4";
            this.panelStep4.Size = new System.Drawing.Size(654, 150);
            this.panelStep4.TabIndex = 3;
            this.panelStep4.Visible = false;
            // 
            // lblFinalResult
            // 
            this.lblFinalResult.AutoSize = true;
            this.lblFinalResult.Font = new System.Drawing.Font("Comic Sans MS", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFinalResult.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblFinalResult.Location = new System.Drawing.Point(20, 100);
            this.lblFinalResult.Name = "lblFinalResult";
            this.lblFinalResult.Size = new System.Drawing.Size(0, 38);
            this.lblFinalResult.TabIndex = 3;
            this.lblFinalResult.Visible = false;
            // 
            // lblRounding
            // 
            this.lblRounding.AutoSize = true;
            this.lblRounding.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRounding.Location = new System.Drawing.Point(20, 65);
            this.lblRounding.Name = "lblRounding";
            this.lblRounding.Size = new System.Drawing.Size(0, 24);
            this.lblRounding.TabIndex = 2;
            // 
            // lblFinalCalculation
            // 
            this.lblFinalCalculation.AutoSize = true;
            this.lblFinalCalculation.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFinalCalculation.Location = new System.Drawing.Point(20, 35);
            this.lblFinalCalculation.Name = "lblFinalCalculation";
            this.lblFinalCalculation.Size = new System.Drawing.Size(0, 24);
            this.lblFinalCalculation.TabIndex = 1;
            // 
            // lblStep4
            // 
            this.lblStep4.AutoSize = true;
            this.lblStep4.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStep4.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblStep4.Location = new System.Drawing.Point(20, 0);
            this.lblStep4.Name = "lblStep4";
            this.lblStep4.Size = new System.Drawing.Size(0, 29);
            this.lblStep4.TabIndex = 0;
            // 
            // panelStep3
            // 
            this.panelStep3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelStep3.Controls.Add(this.label6);
            this.panelStep3.Controls.Add(this.label5);
            this.panelStep3.Controls.Add(this.panelLossVisualization);
            this.panelStep3.Controls.Add(this.lblEffectiveMaterial);
            this.panelStep3.Controls.Add(this.lblLossCalculation);
            this.panelStep3.Controls.Add(this.lblStep3);
            this.panelStep3.Location = new System.Drawing.Point(23, 320);
            this.panelStep3.Name = "panelStep3";
            this.panelStep3.Size = new System.Drawing.Size(654, 150);
            this.panelStep3.TabIndex = 2;
            this.panelStep3.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(450, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(61, 19);
            this.label6.TabIndex = 5;
            this.label6.Text = "Потери";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.ForeColor = System.Drawing.Color.DarkGreen;
            this.label5.Location = new System.Drawing.Point(150, 100);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 19);
            this.label5.TabIndex = 4;
            this.label5.Text = "Материал";
            // 
            // panelLossVisualization
            // 
            this.panelLossVisualization.Controls.Add(this.panelLoss);
            this.panelLossVisualization.Controls.Add(this.panelMaterial);
            this.panelLossVisualization.Location = new System.Drawing.Point(150, 70);
            this.panelLossVisualization.Name = "panelLossVisualization";
            this.panelLossVisualization.Size = new System.Drawing.Size(300, 20);
            this.panelLossVisualization.TabIndex = 3;
            this.panelLossVisualization.Visible = false;
            // 
            // panelLoss
            // 
            this.panelLoss.BackColor = System.Drawing.Color.LightCoral;
            this.panelLoss.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelLoss.Location = new System.Drawing.Point(300, 0);
            this.panelLoss.Name = "panelLoss";
            this.panelLoss.Size = new System.Drawing.Size(0, 20);
            this.panelLoss.TabIndex = 1;
            // 
            // panelMaterial
            // 
            this.panelMaterial.BackColor = System.Drawing.Color.LightGreen;
            this.panelMaterial.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMaterial.Location = new System.Drawing.Point(0, 0);
            this.panelMaterial.Name = "panelMaterial";
            this.panelMaterial.Size = new System.Drawing.Size(0, 20);
            this.panelMaterial.TabIndex = 0;
            // 
            // lblEffectiveMaterial
            // 
            this.lblEffectiveMaterial.AutoSize = true;
            this.lblEffectiveMaterial.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblEffectiveMaterial.Location = new System.Drawing.Point(20, 65);
            this.lblEffectiveMaterial.Name = "lblEffectiveMaterial";
            this.lblEffectiveMaterial.Size = new System.Drawing.Size(0, 24);
            this.lblEffectiveMaterial.TabIndex = 2;
            // 
            // lblLossCalculation
            // 
            this.lblLossCalculation.AutoSize = true;
            this.lblLossCalculation.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLossCalculation.Location = new System.Drawing.Point(20, 35);
            this.lblLossCalculation.Name = "lblLossCalculation";
            this.lblLossCalculation.Size = new System.Drawing.Size(0, 24);
            this.lblLossCalculation.TabIndex = 1;
            // 
            // lblStep3
            // 
            this.lblStep3.AutoSize = true;
            this.lblStep3.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStep3.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblStep3.Location = new System.Drawing.Point(20, 0);
            this.lblStep3.Name = "lblStep3";
            this.lblStep3.Size = new System.Drawing.Size(0, 29);
            this.lblStep3.TabIndex = 0;
            // 
            // panelStep2
            // 
            this.panelStep2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelStep2.Controls.Add(this.progressMaterial);
            this.panelStep2.Controls.Add(this.lblMaterialPerUnit);
            this.panelStep2.Controls.Add(this.lblStep2);
            this.panelStep2.Location = new System.Drawing.Point(23, 160);
            this.panelStep2.Name = "panelStep2";
            this.panelStep2.Size = new System.Drawing.Size(654, 150);
            this.panelStep2.TabIndex = 1;
            this.panelStep2.Visible = false;
            // 
            // progressMaterial
            // 
            this.progressMaterial.Location = new System.Drawing.Point(20, 90);
            this.progressMaterial.Name = "progressMaterial";
            this.progressMaterial.Size = new System.Drawing.Size(614, 30);
            this.progressMaterial.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressMaterial.TabIndex = 2;
            // 
            // lblMaterialPerUnit
            // 
            this.lblMaterialPerUnit.AutoSize = true;
            this.lblMaterialPerUnit.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMaterialPerUnit.Location = new System.Drawing.Point(20, 35);
            this.lblMaterialPerUnit.Name = "lblMaterialPerUnit";
            this.lblMaterialPerUnit.Size = new System.Drawing.Size(0, 24);
            this.lblMaterialPerUnit.TabIndex = 1;
            // 
            // lblStep2
            // 
            this.lblStep2.AutoSize = true;
            this.lblStep2.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStep2.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblStep2.Location = new System.Drawing.Point(20, 0);
            this.lblStep2.Name = "lblStep2";
            this.lblStep2.Size = new System.Drawing.Size(0, 29);
            this.lblStep2.TabIndex = 0;
            // 
            // panelStep1
            // 
            this.panelStep1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelStep1.Controls.Add(this.lblLoss);
            this.panelStep1.Controls.Add(this.lblCoefficient);
            this.panelStep1.Controls.Add(this.lblProductParams);
            this.panelStep1.Controls.Add(this.lblRawMaterial);
            this.panelStep1.Controls.Add(this.lblStep1);
            this.panelStep1.Location = new System.Drawing.Point(23, 23);
            this.panelStep1.Name = "panelStep1";
            this.panelStep1.Size = new System.Drawing.Size(654, 130);
            this.panelStep1.TabIndex = 0;
            this.panelStep1.Visible = false;
            // 
            // lblLoss
            // 
            this.lblLoss.AutoSize = true;
            this.lblLoss.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLoss.Location = new System.Drawing.Point(20, 95);
            this.lblLoss.Name = "lblLoss";
            this.lblLoss.Size = new System.Drawing.Size(0, 24);
            this.lblLoss.TabIndex = 4;
            // 
            // lblCoefficient
            // 
            this.lblCoefficient.AutoSize = true;
            this.lblCoefficient.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCoefficient.Location = new System.Drawing.Point(20, 65);
            this.lblCoefficient.Name = "lblCoefficient";
            this.lblCoefficient.Size = new System.Drawing.Size(0, 24);
            this.lblCoefficient.TabIndex = 3;
            // 
            // lblProductParams
            // 
            this.lblProductParams.AutoSize = true;
            this.lblProductParams.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblProductParams.Location = new System.Drawing.Point(20, 35);
            this.lblProductParams.Name = "lblProductParams";
            this.lblProductParams.Size = new System.Drawing.Size(0, 24);
            this.lblProductParams.TabIndex = 2;
            // 
            // lblRawMaterial
            // 
            this.lblRawMaterial.AutoSize = true;
            this.lblRawMaterial.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRawMaterial.Location = new System.Drawing.Point(20, 35);
            this.lblRawMaterial.Name = "lblRawMaterial";
            this.lblRawMaterial.Size = new System.Drawing.Size(0, 24);
            this.lblRawMaterial.TabIndex = 1;
            // 
            // lblStep1
            // 
            this.lblStep1.AutoSize = true;
            this.lblStep1.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStep1.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblStep1.Location = new System.Drawing.Point(20, 0);
            this.lblStep1.Name = "lblStep1";
            this.lblStep1.Size = new System.Drawing.Size(0, 29);
            this.lblStep1.TabIndex = 0;
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.BackColor = System.Drawing.Color.LightGray;
            this.btnOK.Enabled = false;
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(531, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(120, 40);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // CalculationVisualizationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(700, 694);
            this.Controls.Add(this.panelSteps);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CalculationVisualizationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Визуализация расчета";
            this.Load += new System.EventHandler(this.CalculationVisualizationForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelSteps.ResumeLayout(false);
            this.panelStep4.ResumeLayout(false);
            this.panelStep4.PerformLayout();
            this.panelStep3.ResumeLayout(false);
            this.panelStep3.PerformLayout();
            this.panelLossVisualization.ResumeLayout(false);
            this.panelStep2.ResumeLayout(false);
            this.panelStep2.PerformLayout();
            this.panelStep1.ResumeLayout(false);
            this.panelStep1.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}