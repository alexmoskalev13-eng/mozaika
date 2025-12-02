using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace mozaika
{
    public partial class CalculationVisualizationForm : Form
    {
        private CalculationData _data;
        private int _finalResult;

        public CalculationVisualizationForm(CalculationData data)
        {
            InitializeComponent();
            _data = data;
            this.DoubleBuffered = true;
        }

        private async void CalculationVisualizationForm_Load(object sender, EventArgs e)
        {
            await AnimateCalculationProcess();
        }

        private async Task AnimateCalculationProcess()
        {
            // Шаг 1: Показываем исходные данные
            lblStep1.Text = "ШАГ 1: Исходные данные";
            await AnimateStep(panelStep1, 500);

            lblRawMaterial.Text = $"Сырье: {_data.RawMaterialAmount} ед.";
            lblProductParams.Text = $"Параметры: {_data.ProductParam1} × {_data.ProductParam2}";
            lblCoefficient.Text = $"Коэффициент: {_data.ProductTypeCoefficient}";
            lblLoss.Text = $"Потери: {_data.MaterialLossPercent}%";

            await Task.Delay(1000);

            // Шаг 2: Расчет материала на единицу
            lblStep2.Text = "ШАГ 2: Расчет материала на единицу продукции";
            await AnimateStep(panelStep2, 500);

            double materialPerUnit = _data.ProductParam1 * _data.ProductParam2 * _data.ProductTypeCoefficient;
            lblMaterialPerUnit.Text = $"{_data.ProductParam1} × {_data.ProductParam2} × {_data.ProductTypeCoefficient} = {materialPerUnit:F2} ед.";

            // Анимация прогресса
            await AnimateProgressBar(progressMaterial, 1000);

            await Task.Delay(800);

            // Шаг 3: Учет потерь
            lblStep3.Text = "ШАГ 3: Учет потерь материала";
            await AnimateStep(panelStep3, 500);

            double lossFactor = 1.0 + (_data.MaterialLossPercent / 100.0);
            double effectiveMaterialPerUnit = materialPerUnit * lossFactor;
            lblLossCalculation.Text = $"1.0 + ({_data.MaterialLossPercent} / 100) = {lossFactor:F2}";
            lblEffectiveMaterial.Text = $"{materialPerUnit:F2} × {lossFactor:F2} = {effectiveMaterialPerUnit:F2} ед.";

            // Визуализация потерь
            await AnimateLossVisualization(_data.MaterialLossPercent);

            await Task.Delay(800);

            // Шаг 4: Финальный расчет
            lblStep4.Text = "ШАГ 4: Расчет количества продукции";
            await AnimateStep(panelStep4, 500);

            double rawProductQuantity = _data.RawMaterialAmount / effectiveMaterialPerUnit;
            _finalResult = (int)Math.Floor(rawProductQuantity);

            lblFinalCalculation.Text = $"{_data.RawMaterialAmount} / {effectiveMaterialPerUnit:F2} = {rawProductQuantity:F2} ед.";
            lblRounding.Text = $"Округление: {rawProductQuantity:F2} → {_finalResult} ед.";

            // Финальная анимация
            await AnimateFinalResult();

            btnOK.Enabled = true;
            btnOK.BackColor = Color.SteelBlue;
        }

        private async Task AnimateStep(Panel panel, int duration)
        {
            panel.Visible = true;
            for (int i = 0; i <= 100; i += 10)
            {
                panel.Width = (int)(panel.Parent.Width * (i / 100.0));
                await Task.Delay(duration / 10);
            }
        }

        private async Task AnimateProgressBar(ProgressBar progressBar, int duration)
        {
            for (int i = 0; i <= 100; i += 5)
            {
                progressBar.Value = i;
                await Task.Delay(duration / 20);
            }
        }

        private async Task AnimateLossVisualization(double lossPercent)
        {
            panelLossVisualization.Visible = true;

            // Анимация потерь
            int lossWidth = (int)(panelLossVisualization.Width * (lossPercent / 100.0));
            int materialWidth = panelLossVisualization.Width - lossWidth;

            panelMaterial.Width = 0;
            panelLoss.Width = 0;

            // Анимация материала
            for (int i = 0; i <= materialWidth; i += 5)
            {
                panelMaterial.Width = i;
                await Task.Delay(20);
            }

            // Анимация потерь
            for (int i = 0; i <= lossWidth; i += 5)
            {
                panelLoss.Width = i;
                await Task.Delay(20);
            }
        }

        private async Task AnimateFinalResult()
        {
            lblFinalResult.Visible = true;

            // Анимация появления результата
            for (int size = 20; size <= 32; size++)
            {
                lblFinalResult.Font = new Font("Comic Sans MS", size, FontStyle.Bold);
                await Task.Delay(30);
            }

            lblFinalResult.Text = $"ИТОГО: {_finalResult} единиц продукции";

            // Мигание результата
            for (int i = 0; i < 3; i++)
            {
                lblFinalResult.ForeColor = Color.DarkGreen;
                await Task.Delay(300);
                lblFinalResult.ForeColor = Color.SteelBlue;
                await Task.Delay(300);
            }

            lblFinalResult.ForeColor = Color.DarkGreen;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        public int GetResult()
        {
            return _finalResult;
        }

        // Перетаскивание формы
        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

        private void panelHeader_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void panelHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void panelHeader_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    public class CalculationData
    {
        public int ProductTypeId { get; set; }
        public int MaterialTypeId { get; set; }
        public int RawMaterialAmount { get; set; }
        public double ProductParam1 { get; set; }
        public double ProductParam2 { get; set; }
        public double ProductTypeCoefficient { get; set; }
        public double MaterialLossPercent { get; set; }
    }
}