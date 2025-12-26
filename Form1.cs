namespace MLClassification;

using Microsoft.ML;
using Microsoft.ML.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;

public partial class Form1 : Form
{
    private readonly MLContext mlContext = new MLContext(seed: 1);
    private ITransformer? model;
    private IDataView? data;
    private DataOperationsCatalog.TrainTestData? split;
    private PredictionEngine<ModelInput, ModelOutput>? predEngine;
    private string? lastCsvPath;
    private Button? hoveredButton;

    public Form1()
    {
        InitializeComponent();
        SetupModernUI();
    }

    private void SetupModernUI()
    {
        // Setup button hover effects
        var buttons = new[] { btnLoadCsv, btnTrain, btnEvaluate, btnSaveModel, btnLoadModel, btnPredict };
        foreach (var btn in buttons)
        {
            btn.Paint += Button_Paint;
            btn.MouseEnter += Button_MouseEnter;
            btn.MouseLeave += Button_MouseLeave;
            btn.MouseDown += Button_MouseDown;
            btn.MouseUp += Button_MouseUp;
        }

        // Setup header panel gradient
        headerPanel.Paint += HeaderPanel_Paint;
        
        // Ensure header panel is visible and properly sized
        headerPanel.Visible = true;
        headerPanel.BringToFront();

        // Setup group box custom painting
        grpPredict.Paint += GroupBox_Paint;
        grpMetrics.Paint += GroupBox_Paint;

        // Setup status label
        lblStatus.Paint += StatusLabel_Paint;
        lblPredicted.Paint += PredictedLabel_Paint;
    }

    private void Button_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button btn) return;

        var rect = new Rectangle(0, 0, btn.Width, btn.Height);
        var isHovered = hoveredButton == btn && btn.Enabled;
        var isPressed = btn.Enabled && btn.ClientRectangle.Contains(btn.PointToClient(MousePosition)) && 
                       Control.MouseButtons == MouseButtons.Left;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        using var path = new GraphicsPath();
        path.AddRoundedRectangle(rect, 8);

        // Create gradient brush
        Color startColor = btn.Enabled ? btn.BackColor : Color.FromArgb(btn.BackColor.R / 2, btn.BackColor.G / 2, btn.BackColor.B / 2);
        Color endColor = startColor;
        
        if (btn.Enabled)
        {
            endColor = isHovered ? 
                Color.FromArgb(Math.Min(255, startColor.R + 15), Math.Min(255, startColor.G + 15), Math.Min(255, startColor.B + 15)) : 
                startColor;
            if (isPressed) 
                endColor = Color.FromArgb(Math.Max(0, startColor.R - 20), Math.Max(0, startColor.G - 20), Math.Max(0, startColor.B - 20));
        }

        using var brush = new LinearGradientBrush(rect, startColor, endColor, 90f);
        e.Graphics.FillPath(brush, path);

        // Draw text with proper centering
        var textRect = new RectangleF(rect.X, rect.Y, rect.Width, rect.Height);
        var sf = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter
        };
        
        var textColor = btn.Enabled ? btn.ForeColor : Color.FromArgb(128, btn.ForeColor);
        using var textBrush = new SolidBrush(textColor);
        e.Graphics.DrawString(btn.Text, btn.Font, textBrush, textRect, sf);

        // Draw subtle border
        var borderAlpha = btn.Enabled ? 60 : 30;
        using var pen = new Pen(Color.FromArgb(borderAlpha, Color.White), 1);
        e.Graphics.DrawPath(pen, path);
    }

    private void Button_MouseEnter(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            hoveredButton = btn;
            btn.Invalidate();
        }
    }

    private void Button_MouseLeave(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            hoveredButton = null;
            btn.Invalidate();
        }
    }

    private void Button_MouseDown(object? sender, MouseEventArgs e)
    {
        if (sender is Button btn) btn.Invalidate();
    }

    private void Button_MouseUp(object? sender, MouseEventArgs e)
    {
        if (sender is Button btn) btn.Invalidate();
    }

    private void HeaderPanel_Paint(object? sender, PaintEventArgs e)
    {
        var rect = headerPanel.ClientRectangle;
        using var brush = new LinearGradientBrush(
            rect,
            Color.FromArgb(13, 17, 23),
            Color.FromArgb(22, 27, 34),
            0f);
        e.Graphics.FillRectangle(brush, rect);

        // Draw subtle bottom border
        using var pen = new Pen(Color.FromArgb(33, 38, 45), 1);
        e.Graphics.DrawLine(pen, 0, rect.Height - 1, rect.Width, rect.Height - 1);
    }

    private void GroupBox_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not GroupBox gb) return;

        var rect = gb.ClientRectangle;
        var textSize = TextRenderer.MeasureText(gb.Text, gb.Font);
        var textRect = new Rectangle(rect.X + 8, rect.Y, textSize.Width + 8, textSize.Height);

        // Fill background
        using var bgBrush = new SolidBrush(gb.BackColor);
        e.Graphics.FillRectangle(bgBrush, rect);

        // Draw border with rounded corners effect
        using var borderPen = new Pen(Color.FromArgb(33, 38, 45), 1);
        var borderRect = new Rectangle(rect.X, rect.Y + textSize.Height / 2, rect.Width - 1, rect.Height - textSize.Height / 2 - 1);
        e.Graphics.DrawRectangle(borderPen, borderRect);

        // Draw text background
        e.Graphics.FillRectangle(bgBrush, textRect);

        // Draw text
        TextRenderer.DrawText(e.Graphics, gb.Text, gb.Font, textRect, gb.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }

    private void StatusLabel_Paint(object? sender, PaintEventArgs e)
    {
        var rect = lblStatus.ClientRectangle;
        using var brush = new SolidBrush(lblStatus.BackColor);
        e.Graphics.FillRectangle(brush, rect);

        // Draw top border
        using var pen = new Pen(Color.FromArgb(33, 38, 45), 1);
        e.Graphics.DrawLine(pen, 0, 0, rect.Width, 0);
    }

    private void PredictedLabel_Paint(object? sender, PaintEventArgs e)
    {
        var rect = lblPredicted.ClientRectangle;
        using var brush = new SolidBrush(lblPredicted.BackColor);
        e.Graphics.FillRectangle(brush, rect);

        // Draw top border
        using var pen = new Pen(Color.FromArgb(33, 38, 45), 1);
        e.Graphics.DrawLine(pen, 0, 0, rect.Width, 0);
    }

    private void btnLoadCsv_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "CSV Dosyası (*.csv)|*.csv|Tüm Dosyalar (*.*)|*.*",
            Title = "CSV Yükle"
        };
        if (ofd.ShowDialog() == DialogResult.OK)
        {
            lastCsvPath = ofd.FileName;
            try
            {
                data = mlContext.Data.LoadFromTextFile<ModelInput>(lastCsvPath, hasHeader: true, separatorChar: ',');
                var allRows = mlContext.Data.CreateEnumerable<ModelInput>(data, reuseRowObject: false).ToList();
                var filtered = allRows.Where(r => !string.IsNullOrWhiteSpace(r.Label)).ToList();
                data = mlContext.Data.LoadFromEnumerable(filtered);
                split = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);
                var preview = filtered.Take(50).ToList();
                gridPreview.DataSource = preview;
                lblStatus.Text = $"✅ Veri yüklendi: {Path.GetFileName(lastCsvPath)} ({preview.Count} satır örneği gösteriliyor)";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ CSV yükleme hatası: {ex.Message}";
            }
        }
    }

    private IEstimator<ITransformer> BuildPipeline()
    {
        var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label")
            .Append(mlContext.Transforms.Concatenate("Features",
                nameof(ModelInput.F1), nameof(ModelInput.F2), nameof(ModelInput.F3), nameof(ModelInput.F4)))
            .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy())
            .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));
        return pipeline;
    }

    private async void btnTrain_Click(object? sender, EventArgs e)
    {
        if (split == null)
        {
            lblStatus.Text = "⚠️ Önce CSV dosyası yükleyin";
            return;
        }
        try
        {
            btnTrain.Enabled = false;
            btnEvaluate.Enabled = false;
            btnLoadCsv.Enabled = false;
            UseWaitCursor = true;
            lblStatus.Text = "🔄 Model eğitimi başlatılıyor...";
            var pipeline = BuildPipeline();
            model = await Task.Run(() => pipeline.Fit(split.Value.TrainSet));
            predEngine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
            lblStatus.Text = "✅ Model başarıyla eğitildi!";
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"❌ Eğitim hatası: {ex.Message}";
        }
        finally
        {
            btnTrain.Enabled = true;
            btnEvaluate.Enabled = true;
            btnLoadCsv.Enabled = true;
            UseWaitCursor = false;
        }
    }

    private async void btnEvaluate_Click(object? sender, EventArgs e)
    {
        if (model == null || split == null)
        {
            lblStatus.Text = "⚠️ Önce modeli eğitin";
            return;
        }
        try
        {
            btnEvaluate.Enabled = false;
            UseWaitCursor = true;
            lblStatus.Text = "📊 Model değerlendirmesi yapılıyor...";
            var metrics = await Task.Run(() =>
            {
                var predictions = model.Transform(split.Value.TestSet);
                return mlContext.MulticlassClassification.Evaluate(predictions, labelColumnName: "Label");
            });
            lblStatus.Text = $"✅ Değerlendirme tamamlandı | Mikro: {metrics.MicroAccuracy:P2} | Makro: {metrics.MacroAccuracy:P2}";
            lblMetrics.Text = $"Mikro Doğruluk: {metrics.MicroAccuracy:P2}\nMakro Doğruluk: {metrics.MacroAccuracy:P2}";
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"❌ Değerlendirme hatası: {ex.Message}";
        }
        finally
        {
            btnEvaluate.Enabled = true;
            UseWaitCursor = false;
        }
    }

    private void btnSaveModel_Click(object? sender, EventArgs e)
    {
        if (model == null || split == null)
        {
            lblStatus.Text = "⚠️ Önce modeli eğitin";
            return;
        }
        using var sfd = new SaveFileDialog
        {
            Filter = "ML Model (*.zip)|*.zip",
            Title = "Model Kaydet",
            FileName = "model.zip"
        };
        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                mlContext.Model.Save(model, split.Value.TrainSet.Schema, sfd.FileName);
                lblStatus.Text = $"💾 Model kaydedildi: {Path.GetFileName(sfd.FileName)}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ Kaydetme hatası: {ex.Message}";
            }
        }
    }

    private void btnLoadModel_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "ML Model (*.zip)|*.zip",
            Title = "Model Yükle"
        };
        if (ofd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                model = mlContext.Model.Load(ofd.FileName, out var schema);
                predEngine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
                lblStatus.Text = $"📂 Model yüklendi: {Path.GetFileName(ofd.FileName)}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ Model yükleme hatası: {ex.Message}";
            }
        }
    }

    private void btnPredict_Click(object? sender, EventArgs e)
    {
        if (predEngine == null)
        {
            lblStatus.Text = "⚠️ Önce modeli eğitin veya yükleyin";
            MessageBox.Show("Lütfen önce bir model eğitin veya yükleyin!", "Model Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            var input = new ModelInput
            {
                F1 = (float)numF1.Value,
                F2 = (float)numF2.Value,
                F3 = (float)numF3.Value,
                F4 = (float)numF4.Value,
                Label = string.Empty
            };
            
            var output = predEngine.Predict(input);
            
            // Tahmin sonucunu göster
            var predictedLabel = output.PredictedLabel ?? "Bilinmiyor";
            var resultText = $"🎯 Tahmin Sonucu: {predictedLabel}";
            
            lblPredicted.Text = resultText;
            lblStatus.Text = $"✅ Tahmin tamamlandı: {predictedLabel}";
            
            // Score bilgisi varsa göster
            if (output.Score != null && output.Score.Length > 0)
            {
                var maxScore = output.Score.Max();
                var maxIndex = Array.IndexOf(output.Score, maxScore);
                lblStatus.Text += $" (Güven: {maxScore:P2})";
                resultText += $"\n\nGüven Skoru: {maxScore:P2}";
            }
            
            // lblPredicted'i görünür yap ve güncelle
            lblPredicted.Visible = true;
            lblPredicted.BringToFront();
            lblPredicted.Refresh();
            this.Refresh();
            
            // MessageBox ile sonucu göster
            MessageBox.Show(
                $"Tahmin Sonucu: {predictedLabel}\n\n" +
                $"Girdi Değerleri:\n" +
                $"F1: {numF1.Value}\n" +
                $"F2: {numF2.Value}\n" +
                $"F3: {numF3.Value}\n" +
                $"F4: {numF4.Value}",
                "🎯 Tahmin Sonucu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"❌ Tahmin hatası: {ex.Message}";
            lblPredicted.Text = "❌ Tahmin yapılamadı";
            MessageBox.Show($"Tahmin sırasında bir hata oluştu:\n\n{ex.Message}\n\nDetay: {ex.StackTrace}", 
                "Tahmin Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

public class ModelInput
{
    [LoadColumn(0)]
    public float F1 { get; set; }

    [LoadColumn(1)]
    public float F2 { get; set; }

    [LoadColumn(2)]
    public float F3 { get; set; }

    [LoadColumn(3)]
    public float F4 { get; set; }

    [LoadColumn(4)]
    public string Label { get; set; } = "";
}

public class ModelOutput
{
    public string PredictedLabel { get; set; } = "";
    public float[]? Score { get; set; }
}

public static class GraphicsPathExtensions
{
    public static GraphicsPath AddRoundedRectangle(this GraphicsPath path, Rectangle rect, int radius)
    {
        int diameter = radius * 2;
        var arcRect = new Rectangle(rect.Location, new Size(diameter, diameter));

        // Top-left arc
        path.AddArc(arcRect, 180, 90);

        // Top-right arc
        arcRect.X = rect.Right - diameter;
        path.AddArc(arcRect, 270, 90);

        // Bottom-right arc
        arcRect.Y = rect.Bottom - diameter;
        path.AddArc(arcRect, 0, 90);

        // Bottom-left arc
        arcRect.X = rect.Left;
        path.AddArc(arcRect, 90, 90);

        path.CloseFigure();
        return path;
    }
}
