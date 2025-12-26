namespace MLClassification;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private System.Windows.Forms.Button btnLoadCsv;
    private System.Windows.Forms.Button btnTrain;
    private System.Windows.Forms.Button btnEvaluate;
    private System.Windows.Forms.Button btnSaveModel;
    private System.Windows.Forms.Button btnLoadModel;
    private System.Windows.Forms.Button btnPredict;
    private System.Windows.Forms.DataGridView gridPreview;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblPredicted;
    private System.Windows.Forms.NumericUpDown numF1;
    private System.Windows.Forms.NumericUpDown numF2;
    private System.Windows.Forms.NumericUpDown numF3;
    private System.Windows.Forms.NumericUpDown numF4;
    private System.Windows.Forms.Label lblF1;
    private System.Windows.Forms.Label lblF2;
    private System.Windows.Forms.Label lblF3;
    private System.Windows.Forms.Label lblF4;
    private System.Windows.Forms.Panel headerPanel;
    private System.Windows.Forms.Label labelTitle;
    private System.Windows.Forms.FlowLayoutPanel flowActions;
    private System.Windows.Forms.Panel topPanel;
    private System.Windows.Forms.Panel bottomPanel;
    private System.Windows.Forms.GroupBox grpPredict;
    private System.Windows.Forms.TableLayoutPanel layoutPredict;
    private System.Windows.Forms.GroupBox grpMetrics;
    private System.Windows.Forms.Label lblMetrics;

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.btnLoadCsv = new System.Windows.Forms.Button();
        this.btnTrain = new System.Windows.Forms.Button();
        this.btnEvaluate = new System.Windows.Forms.Button();
        this.btnSaveModel = new System.Windows.Forms.Button();
        this.btnLoadModel = new System.Windows.Forms.Button();
        this.btnPredict = new System.Windows.Forms.Button();
        this.gridPreview = new System.Windows.Forms.DataGridView();
        this.lblStatus = new System.Windows.Forms.Label();
        this.lblPredicted = new System.Windows.Forms.Label();
        this.numF1 = new System.Windows.Forms.NumericUpDown();
        this.numF2 = new System.Windows.Forms.NumericUpDown();
        this.numF3 = new System.Windows.Forms.NumericUpDown();
        this.numF4 = new System.Windows.Forms.NumericUpDown();
        this.lblF1 = new System.Windows.Forms.Label();
        this.lblF2 = new System.Windows.Forms.Label();
        this.lblF3 = new System.Windows.Forms.Label();
        this.lblF4 = new System.Windows.Forms.Label();
        this.headerPanel = new System.Windows.Forms.Panel();
        this.labelTitle = new System.Windows.Forms.Label();
        this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
        this.topPanel = new System.Windows.Forms.Panel();
        this.grpPredict = new System.Windows.Forms.GroupBox();
        this.layoutPredict = new System.Windows.Forms.TableLayoutPanel();
        this.grpMetrics = new System.Windows.Forms.GroupBox();
        this.lblMetrics = new System.Windows.Forms.Label();
        this.bottomPanel = new System.Windows.Forms.Panel();
        ((System.ComponentModel.ISupportInitialize)(this.gridPreview)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numF1)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numF2)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numF3)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numF4)).BeginInit();
        this.headerPanel.SuspendLayout();
        this.flowActions.SuspendLayout();
        this.topPanel.SuspendLayout();
        this.grpPredict.SuspendLayout();
        this.layoutPredict.SuspendLayout();
        this.grpMetrics.SuspendLayout();
        this.bottomPanel.SuspendLayout();
        this.SuspendLayout();
        
        // Form1
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
        this.ClientSize = new System.Drawing.Size(1600, 900);
        this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.MinimumSize = new System.Drawing.Size(1400, 800);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "ML Classification Studio - Professional Edition";
        
        // headerPanel
        this.headerPanel.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
        this.headerPanel.Controls.Add(this.labelTitle);
        this.headerPanel.Controls.Add(this.flowActions);
        this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.headerPanel.Height = 90;
        this.headerPanel.Name = "headerPanel";
        this.headerPanel.Padding = new System.Windows.Forms.Padding(0);
        
        // labelTitle
        this.labelTitle.AutoSize = false;
        this.labelTitle.BackColor = System.Drawing.Color.Transparent;
        this.labelTitle.Dock = System.Windows.Forms.DockStyle.Left;
        this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.labelTitle.ForeColor = System.Drawing.Color.White;
        this.labelTitle.Location = new System.Drawing.Point(0, 0);
        this.labelTitle.Name = "labelTitle";
        this.labelTitle.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
        this.labelTitle.Size = new System.Drawing.Size(400, 90);
        this.labelTitle.TabIndex = 0;
        this.labelTitle.Text = "🤖 ML Classification Studio";
        this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        
        // flowActions
        this.flowActions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.flowActions.AutoSize = true;
        this.flowActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.flowActions.BackColor = System.Drawing.Color.Transparent;
        this.flowActions.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        this.flowActions.Location = new System.Drawing.Point(0, 0);
        this.flowActions.Margin = new System.Windows.Forms.Padding(0);
        this.flowActions.Name = "flowActions";
        this.flowActions.Padding = new System.Windows.Forms.Padding(0, 23, 20, 23);
        this.flowActions.WrapContents = false;
        
        // btnLoadCsv
        this.btnLoadCsv.BackColor = System.Drawing.Color.FromArgb(88, 101, 242);
        this.btnLoadCsv.FlatAppearance.BorderSize = 0;
        this.btnLoadCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLoadCsv.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnLoadCsv.ForeColor = System.Drawing.Color.White;
        this.btnLoadCsv.Location = new System.Drawing.Point(0, 0);
        this.btnLoadCsv.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnLoadCsv.Name = "btnLoadCsv";
        this.btnLoadCsv.Size = new System.Drawing.Size(130, 44);
        this.btnLoadCsv.TabIndex = 0;
        this.btnLoadCsv.Text = "📁 CSV";
        this.btnLoadCsv.UseVisualStyleBackColor = false;
        this.btnLoadCsv.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnLoadCsv.Click += new System.EventHandler(this.btnLoadCsv_Click);
        
        // btnTrain
        this.btnTrain.BackColor = System.Drawing.Color.FromArgb(34, 197, 94);
        this.btnTrain.FlatAppearance.BorderSize = 0;
        this.btnTrain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTrain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnTrain.ForeColor = System.Drawing.Color.White;
        this.btnTrain.Location = new System.Drawing.Point(138, 0);
        this.btnTrain.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnTrain.Name = "btnTrain";
        this.btnTrain.Size = new System.Drawing.Size(110, 44);
        this.btnTrain.TabIndex = 1;
        this.btnTrain.Text = "🎯 Eğit";
        this.btnTrain.UseVisualStyleBackColor = false;
        this.btnTrain.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
        
        // btnEvaluate
        this.btnEvaluate.BackColor = System.Drawing.Color.FromArgb(251, 146, 60);
        this.btnEvaluate.FlatAppearance.BorderSize = 0;
        this.btnEvaluate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEvaluate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnEvaluate.ForeColor = System.Drawing.Color.White;
        this.btnEvaluate.Location = new System.Drawing.Point(256, 0);
        this.btnEvaluate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnEvaluate.Name = "btnEvaluate";
        this.btnEvaluate.Size = new System.Drawing.Size(130, 44);
        this.btnEvaluate.TabIndex = 2;
        this.btnEvaluate.Text = "📊 Değerlendir";
        this.btnEvaluate.UseVisualStyleBackColor = false;
        this.btnEvaluate.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);
        
        // btnSaveModel
        this.btnSaveModel.BackColor = System.Drawing.Color.FromArgb(168, 85, 247);
        this.btnSaveModel.FlatAppearance.BorderSize = 0;
        this.btnSaveModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSaveModel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSaveModel.ForeColor = System.Drawing.Color.White;
        this.btnSaveModel.Location = new System.Drawing.Point(394, 0);
        this.btnSaveModel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnSaveModel.Name = "btnSaveModel";
        this.btnSaveModel.Size = new System.Drawing.Size(140, 44);
        this.btnSaveModel.TabIndex = 3;
        this.btnSaveModel.Text = "💾 Kaydet";
        this.btnSaveModel.UseVisualStyleBackColor = false;
        this.btnSaveModel.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSaveModel.Click += new System.EventHandler(this.btnSaveModel_Click);
        
        // btnLoadModel
        this.btnLoadModel.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
        this.btnLoadModel.FlatAppearance.BorderSize = 0;
        this.btnLoadModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLoadModel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnLoadModel.ForeColor = System.Drawing.Color.White;
        this.btnLoadModel.Location = new System.Drawing.Point(542, 0);
        this.btnLoadModel.Margin = new System.Windows.Forms.Padding(0);
        this.btnLoadModel.Name = "btnLoadModel";
        this.btnLoadModel.Size = new System.Drawing.Size(140, 44);
        this.btnLoadModel.TabIndex = 4;
        this.btnLoadModel.Text = "📂 Yükle";
        this.btnLoadModel.UseVisualStyleBackColor = false;
        this.btnLoadModel.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnLoadModel.Click += new System.EventHandler(this.btnLoadModel_Click);
        
        this.flowActions.Controls.Add(this.btnLoadCsv);
        this.flowActions.Controls.Add(this.btnTrain);
        this.flowActions.Controls.Add(this.btnEvaluate);
        this.flowActions.Controls.Add(this.btnSaveModel);
        this.flowActions.Controls.Add(this.btnLoadModel);
        
        // topPanel
        this.topPanel.BackColor = System.Drawing.Color.FromArgb(22, 27, 34);
        this.topPanel.Controls.Add(this.grpPredict);
        this.topPanel.Controls.Add(this.grpMetrics);
        this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.topPanel.Height = 280;
        this.topPanel.Name = "topPanel";
        this.topPanel.Padding = new System.Windows.Forms.Padding(20);
        
        // grpPredict
        this.grpPredict.BackColor = System.Drawing.Color.FromArgb(22, 27, 34);
        this.grpPredict.Controls.Add(this.layoutPredict);
        this.grpPredict.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpPredict.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpPredict.ForeColor = System.Drawing.Color.FromArgb(240, 246, 252);
        this.grpPredict.Location = new System.Drawing.Point(20, 20);
        this.grpPredict.Margin = new System.Windows.Forms.Padding(0, 0, 20, 0);
        this.grpPredict.Name = "grpPredict";
        this.grpPredict.Padding = new System.Windows.Forms.Padding(24, 36, 24, 24);
        this.grpPredict.Size = new System.Drawing.Size(1240, 240);
        this.grpPredict.TabIndex = 0;
        this.grpPredict.TabStop = false;
        this.grpPredict.Text = "🔮 Tahmin Yap";
        
        // layoutPredict
        this.layoutPredict.ColumnCount = 5;
        this.layoutPredict.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12F));
        this.layoutPredict.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
        this.layoutPredict.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12F));
        this.layoutPredict.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
        this.layoutPredict.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
        this.layoutPredict.Controls.Add(this.lblF1, 0, 0);
        this.layoutPredict.Controls.Add(this.numF1, 1, 0);
        this.layoutPredict.Controls.Add(this.lblF2, 2, 0);
        this.layoutPredict.Controls.Add(this.numF2, 3, 0);
        this.layoutPredict.Controls.Add(this.lblF3, 0, 1);
        this.layoutPredict.Controls.Add(this.numF3, 1, 1);
        this.layoutPredict.Controls.Add(this.lblF4, 2, 1);
        this.layoutPredict.Controls.Add(this.numF4, 3, 1);
        this.layoutPredict.Controls.Add(this.btnPredict, 4, 0);
        this.layoutPredict.Dock = System.Windows.Forms.DockStyle.Fill;
        this.layoutPredict.Location = new System.Drawing.Point(24, 36);
        this.layoutPredict.Name = "layoutPredict";
        this.layoutPredict.Padding = new System.Windows.Forms.Padding(12);
        this.layoutPredict.RowCount = 2;
        this.layoutPredict.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.layoutPredict.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.layoutPredict.Size = new System.Drawing.Size(1192, 180);
        this.layoutPredict.TabIndex = 0;
        
        // lblF1
        this.lblF1.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblF1.AutoSize = true;
        this.lblF1.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblF1.ForeColor = System.Drawing.Color.FromArgb(201, 209, 217);
        this.lblF1.Location = new System.Drawing.Point(15, 39);
        this.lblF1.Name = "lblF1";
        this.lblF1.Size = new System.Drawing.Size(26, 19);
        this.lblF1.TabIndex = 0;
        this.lblF1.Text = "F1";
        
        // numF1
        this.numF1.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numF1.BackColor = System.Drawing.Color.FromArgb(33, 38, 45);
        this.numF1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.numF1.DecimalPlaces = 2;
        this.numF1.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.numF1.ForeColor = System.Drawing.Color.FromArgb(240, 246, 252);
        this.numF1.Location = new System.Drawing.Point(161, 35);
        this.numF1.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numF1.Name = "numF1";
        this.numF1.Size = new System.Drawing.Size(200, 26);
        this.numF1.TabIndex = 1;
        
        // lblF2
        this.lblF2.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblF2.AutoSize = true;
        this.lblF2.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblF2.ForeColor = System.Drawing.Color.FromArgb(201, 209, 217);
        this.lblF2.Location = new System.Drawing.Point(379, 39);
        this.lblF2.Name = "lblF2";
        this.lblF2.Size = new System.Drawing.Size(26, 19);
        this.lblF2.TabIndex = 2;
        this.lblF2.Text = "F2";
        
        // numF2
        this.numF2.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numF2.BackColor = System.Drawing.Color.FromArgb(33, 38, 45);
        this.numF2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.numF2.DecimalPlaces = 2;
        this.numF2.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.numF2.ForeColor = System.Drawing.Color.FromArgb(240, 246, 252);
        this.numF2.Location = new System.Drawing.Point(525, 35);
        this.numF2.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numF2.Name = "numF2";
        this.numF2.Size = new System.Drawing.Size(200, 26);
        this.numF2.TabIndex = 3;
        
        // lblF3
        this.lblF3.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblF3.AutoSize = true;
        this.lblF3.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblF3.ForeColor = System.Drawing.Color.FromArgb(201, 209, 217);
        this.lblF3.Location = new System.Drawing.Point(15, 127);
        this.lblF3.Name = "lblF3";
        this.lblF3.Size = new System.Drawing.Size(26, 19);
        this.lblF3.TabIndex = 4;
        this.lblF3.Text = "F3";
        
        // numF3
        this.numF3.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numF3.BackColor = System.Drawing.Color.FromArgb(33, 38, 45);
        this.numF3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.numF3.DecimalPlaces = 2;
        this.numF3.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.numF3.ForeColor = System.Drawing.Color.FromArgb(240, 246, 252);
        this.numF3.Location = new System.Drawing.Point(161, 123);
        this.numF3.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numF3.Name = "numF3";
        this.numF3.Size = new System.Drawing.Size(200, 26);
        this.numF3.TabIndex = 5;
        
        // lblF4
        this.lblF4.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblF4.AutoSize = true;
        this.lblF4.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblF4.ForeColor = System.Drawing.Color.FromArgb(201, 209, 217);
        this.lblF4.Location = new System.Drawing.Point(379, 127);
        this.lblF4.Name = "lblF4";
        this.lblF4.Size = new System.Drawing.Size(26, 19);
        this.lblF4.TabIndex = 6;
        this.lblF4.Text = "F4";
        
        // numF4
        this.numF4.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numF4.BackColor = System.Drawing.Color.FromArgb(33, 38, 45);
        this.numF4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.numF4.DecimalPlaces = 2;
        this.numF4.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.numF4.ForeColor = System.Drawing.Color.FromArgb(240, 246, 252);
        this.numF4.Location = new System.Drawing.Point(525, 123);
        this.numF4.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numF4.Name = "numF4";
        this.numF4.Size = new System.Drawing.Size(200, 26);
        this.numF4.TabIndex = 7;
        
        // btnPredict
        this.btnPredict.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.btnPredict.BackColor = System.Drawing.Color.FromArgb(236, 72, 153);
        this.btnPredict.FlatAppearance.BorderSize = 0;
        this.btnPredict.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnPredict.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnPredict.ForeColor = System.Drawing.Color.White;
        this.btnPredict.Location = new System.Drawing.Point(850, 34);
        this.btnPredict.Name = "btnPredict";
        this.layoutPredict.SetRowSpan(this.btnPredict, 2);
        this.btnPredict.Size = new System.Drawing.Size(220, 120);
        this.btnPredict.TabIndex = 8;
        this.btnPredict.Text = "🚀 Tahmin Yap";
        this.btnPredict.UseVisualStyleBackColor = false;
        this.btnPredict.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnPredict.Click += new System.EventHandler(this.btnPredict_Click);
        
        // grpMetrics
        this.grpMetrics.BackColor = System.Drawing.Color.FromArgb(22, 27, 34);
        this.grpMetrics.Controls.Add(this.lblMetrics);
        this.grpMetrics.Dock = System.Windows.Forms.DockStyle.Right;
        this.grpMetrics.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpMetrics.ForeColor = System.Drawing.Color.FromArgb(240, 246, 252);
        this.grpMetrics.Location = new System.Drawing.Point(1280, 20);
        this.grpMetrics.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
        this.grpMetrics.Name = "grpMetrics";
        this.grpMetrics.Padding = new System.Windows.Forms.Padding(20, 36, 20, 20);
        this.grpMetrics.Size = new System.Drawing.Size(300, 240);
        this.grpMetrics.TabIndex = 1;
        this.grpMetrics.TabStop = false;
        this.grpMetrics.Text = "📈 Model Metrikleri";
        
        // lblMetrics
        this.lblMetrics.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMetrics.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblMetrics.ForeColor = System.Drawing.Color.FromArgb(201, 209, 217);
        this.lblMetrics.Location = new System.Drawing.Point(20, 36);
        this.lblMetrics.Name = "lblMetrics";
        this.lblMetrics.Padding = new System.Windows.Forms.Padding(8);
        this.lblMetrics.Size = new System.Drawing.Size(260, 184);
        this.lblMetrics.TabIndex = 0;
        this.lblMetrics.Text = "Mikro Doğruluk: -\r\nMakro Doğruluk: -";
        
        // bottomPanel
        this.bottomPanel.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
        this.bottomPanel.Controls.Add(this.gridPreview);
        this.bottomPanel.Controls.Add(this.lblStatus);
        this.bottomPanel.Controls.Add(this.lblPredicted);
        this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.bottomPanel.Name = "bottomPanel";
        this.bottomPanel.Padding = new System.Windows.Forms.Padding(0);
        
        // gridPreview
        this.gridPreview.AllowUserToAddRows = false;
        this.gridPreview.AllowUserToDeleteRows = false;
        this.gridPreview.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(22, 27, 34);
        this.gridPreview.AlternatingRowsDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(201, 209, 217);
        this.gridPreview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.gridPreview.BackgroundColor = System.Drawing.Color.FromArgb(13, 17, 23);
        this.gridPreview.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.gridPreview.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(22, 27, 34);
        this.gridPreview.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.gridPreview.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(240, 246, 252);
        this.gridPreview.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
        this.gridPreview.ColumnHeadersHeight = 40;
        this.gridPreview.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(13, 17, 23);
        this.gridPreview.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.gridPreview.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(201, 209, 217);
        this.gridPreview.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        this.gridPreview.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(33, 38, 45);
        this.gridPreview.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
        this.gridPreview.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridPreview.EnableHeadersVisualStyles = false;
        this.gridPreview.GridColor = System.Drawing.Color.FromArgb(33, 38, 45);
        this.gridPreview.Location = new System.Drawing.Point(0, 0);
        this.gridPreview.Name = "gridPreview";
        this.gridPreview.ReadOnly = true;
        this.gridPreview.RowHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(22, 27, 34);
        this.gridPreview.RowHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(201, 209, 217);
        this.gridPreview.RowHeadersWidth = 60;
        this.gridPreview.RowTemplate.Height = 32;
        this.gridPreview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridPreview.Size = new System.Drawing.Size(1600, 508);
        this.gridPreview.TabIndex = 0;
        
        // lblPredicted
        this.lblPredicted.BackColor = System.Drawing.Color.FromArgb(22, 27, 34);
        this.lblPredicted.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblPredicted.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblPredicted.ForeColor = System.Drawing.Color.FromArgb(240, 246, 252);
        this.lblPredicted.Height = 40;
        this.lblPredicted.Location = new System.Drawing.Point(0, 508);
        this.lblPredicted.Name = "lblPredicted";
        this.lblPredicted.Padding = new System.Windows.Forms.Padding(16, 8, 0, 0);
        this.lblPredicted.Size = new System.Drawing.Size(1600, 40);
        this.lblPredicted.TabIndex = 1;
        this.lblPredicted.Text = "🎯 Tahmin: Henüz tahmin yapılmadı";
        this.lblPredicted.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblPredicted.Visible = true;
        
        // lblStatus
        this.lblStatus.BackColor = System.Drawing.Color.FromArgb(22, 27, 34);
        this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(201, 209, 217);
        this.lblStatus.Height = 36;
        this.lblStatus.Location = new System.Drawing.Point(0, 548);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Padding = new System.Windows.Forms.Padding(16, 8, 0, 0);
        this.lblStatus.Size = new System.Drawing.Size(1600, 36);
        this.lblStatus.TabIndex = 2;
        this.lblStatus.Text = "⚡ Durum: Hazır - CSV dosyası yükleyerek başlayın";
        
        // Form Controls
        this.Controls.Add(this.bottomPanel);
        this.Controls.Add(this.topPanel);
        this.Controls.Add(this.headerPanel);
        
        ((System.ComponentModel.ISupportInitialize)(this.gridPreview)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numF1)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numF2)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numF3)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numF4)).EndInit();
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.flowActions.ResumeLayout(false);
        this.topPanel.ResumeLayout(false);
        this.grpPredict.ResumeLayout(false);
        this.layoutPredict.ResumeLayout(false);
        this.layoutPredict.PerformLayout();
        this.grpMetrics.ResumeLayout(false);
        this.bottomPanel.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion
}
