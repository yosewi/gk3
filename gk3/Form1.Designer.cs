namespace gk3
{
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
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            miFile = new ToolStripMenuItem();
            miOpen = new ToolStripMenuItem();
            miGenerate = new ToolStripMenuItem();
            miSave = new ToolStripMenuItem();
            miSeparator1 = new ToolStripSeparator();
            miExit = new ToolStripMenuItem();
            miEdit = new ToolStripMenuItem();
            miReset = new ToolStripMenuItem();
            miHelp = new ToolStripMenuItem();
            ofdOpen = new OpenFileDialog();
            sfdSave = new SaveFileDialog();
            pnlImage = new Panel();
            pbImage = new PictureBox();
            grpMode = new GroupBox();
            rbWholeImage = new RadioButton();
            rbBrush = new RadioButton();
            lblRadiusCaption = new Label();
            tbBrushRadius = new TrackBar();
            lblRadius = new Label();
            btnApply = new Button();
            btnReset = new Button();
            grpFilters = new GroupBox();
            rbNone = new RadioButton();
            rbNegation = new RadioButton();
            rbBrightness = new RadioButton();
            rbGamma = new RadioButton();
            rbContrast = new RadioButton();
            rbCustom = new RadioButton();
            lblParam = new Label();
            nudParam = new NumericUpDown();
            lblPresets = new Label();
            cbPresets = new ComboBox();
            curveEditor = new gk3.UI.CurveEditor();
            histR = new gk3.UI.HistogramView();
            histG = new gk3.UI.HistogramView();
            histB = new gk3.UI.HistogramView();
            menuStrip1.SuspendLayout();
            pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbImage).BeginInit();
            grpMode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbBrushRadius).BeginInit();
            grpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudParam).BeginInit();
            SuspendLayout();
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { miFile, miEdit, miGenerate, miHelp });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1204, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            //
            // miFile
            //
            miFile.DropDownItems.AddRange(new ToolStripItem[] { miOpen, miSave, miSeparator1, miExit });
            miFile.Name = "miFile";
            miFile.Size = new Size(37, 20);
            miFile.Text = "File";
            //
            // miOpen
            //
            miOpen.Name = "miOpen";
            miOpen.ShortcutKeys = Keys.Control | Keys.O;
            miOpen.Size = new Size(190, 22);
            miOpen.Text = "Otwórz...";
            miOpen.Click += miOpen_Click;
            //
            // miGenerate
            //
            miGenerate.Name = "miGenerate";
            miGenerate.Size = new Size(102, 20);
            miGenerate.Text = "Wygeneruj obraz";
            miGenerate.Click += miGenerate_Click;
            //
            // miSave
            //
            miSave.Name = "miSave";
            miSave.ShortcutKeys = Keys.Control | Keys.S;
            miSave.Size = new Size(190, 22);
            miSave.Text = "Zapisz jako...";
            miSave.Click += miSave_Click;
            //
            // miSeparator1
            //
            miSeparator1.Name = "miSeparator1";
            miSeparator1.Size = new Size(187, 6);
            //
            // miExit
            //
            miExit.Name = "miExit";
            miExit.Size = new Size(190, 22);
            miExit.Text = "Wyjście";
            miExit.Click += miExit_Click;
            //
            // miEdit
            //
            miEdit.DropDownItems.AddRange(new ToolStripItem[] { miReset });
            miEdit.Name = "miEdit";
            miEdit.Size = new Size(39, 20);
            miEdit.Text = "Edit";
            //
            // miReset
            //
            miReset.Name = "miReset";
            miReset.Size = new Size(180, 22);
            miReset.Text = "Przywróć oryginał";
            miReset.Click += ResetImage;
            //
            // miHelp
            //
            miHelp.Name = "miHelp";
            miHelp.Size = new Size(110, 20);
            miHelp.Text = "Dokumentacja (F1)";
            miHelp.Click += miHelp_Click;
            //
            // ofdOpen
            //
            ofdOpen.Filter = "Obrazy|*.png;*.jpg;*.jpeg;*.bmp|Wszystkie|*.*";
            //
            // sfdSave
            //
            sfdSave.Filter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp";
            //
            // pnlImage
            //
            pnlImage.AutoScroll = true;
            pnlImage.BorderStyle = BorderStyle.FixedSingle;
            pnlImage.Controls.Add(pbImage);
            pnlImage.Location = new Point(10, 35);
            pnlImage.Name = "pnlImage";
            pnlImage.Size = new Size(520, 640);
            pnlImage.TabIndex = 1;
            //
            // pbImage
            //
            pbImage.Location = new Point(0, 0);
            pbImage.Name = "pbImage";
            pbImage.Size = new Size(100, 100);
            pbImage.SizeMode = PictureBoxSizeMode.AutoSize;
            pbImage.TabIndex = 0;
            pbImage.TabStop = false;
            //
            // grpMode
            //
            grpMode.Controls.Add(rbWholeImage);
            grpMode.Controls.Add(rbBrush);
            grpMode.Controls.Add(lblRadiusCaption);
            grpMode.Controls.Add(tbBrushRadius);
            grpMode.Controls.Add(lblRadius);
            grpMode.Location = new Point(545, 35);
            grpMode.Name = "grpMode";
            grpMode.Size = new Size(270, 130);
            grpMode.TabIndex = 2;
            grpMode.TabStop = false;
            grpMode.Text = "Tryb";
            //
            // rbWholeImage
            //
            rbWholeImage.AutoSize = true;
            rbWholeImage.Checked = true;
            rbWholeImage.Location = new Point(12, 22);
            rbWholeImage.Name = "rbWholeImage";
            rbWholeImage.Size = new Size(83, 19);
            rbWholeImage.TabIndex = 0;
            rbWholeImage.TabStop = true;
            rbWholeImage.Text = "Cały obraz";
            rbWholeImage.UseVisualStyleBackColor = true;
            //
            // rbBrush
            //
            rbBrush.AutoSize = true;
            rbBrush.Location = new Point(12, 47);
            rbBrush.Name = "rbBrush";
            rbBrush.Size = new Size(100, 19);
            rbBrush.TabIndex = 1;
            rbBrush.Text = "Pędzel kołowy";
            rbBrush.UseVisualStyleBackColor = true;
            //
            // lblRadiusCaption
            //
            lblRadiusCaption.AutoSize = true;
            lblRadiusCaption.Location = new Point(12, 82);
            lblRadiusCaption.Name = "lblRadiusCaption";
            lblRadiusCaption.Size = new Size(54, 15);
            lblRadiusCaption.TabIndex = 2;
            lblRadiusCaption.Text = "Promień:";
            //
            // tbBrushRadius
            //
            tbBrushRadius.Location = new Point(70, 75);
            tbBrushRadius.Maximum = 200;
            tbBrushRadius.Minimum = 5;
            tbBrushRadius.Name = "tbBrushRadius";
            tbBrushRadius.Size = new Size(150, 45);
            tbBrushRadius.TabIndex = 3;
            tbBrushRadius.TickFrequency = 10;
            tbBrushRadius.Value = 50;
            //
            // lblRadius
            //
            lblRadius.AutoSize = true;
            lblRadius.Location = new Point(226, 82);
            lblRadius.Name = "lblRadius";
            lblRadius.Size = new Size(19, 15);
            lblRadius.TabIndex = 4;
            lblRadius.Text = "50";
            //
            // btnApply
            //
            btnApply.Location = new Point(545, 175);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(130, 30);
            btnApply.TabIndex = 3;
            btnApply.Text = "Zastosuj";
            btnApply.UseVisualStyleBackColor = true;
            //
            // btnReset
            //
            btnReset.Location = new Point(685, 175);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(130, 30);
            btnReset.TabIndex = 4;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += ResetImage;
            //
            // grpFilters
            //
            grpFilters.Controls.Add(rbNone);
            grpFilters.Controls.Add(rbNegation);
            grpFilters.Controls.Add(rbBrightness);
            grpFilters.Controls.Add(rbGamma);
            grpFilters.Controls.Add(rbContrast);
            grpFilters.Controls.Add(rbCustom);
            grpFilters.Controls.Add(lblParam);
            grpFilters.Controls.Add(nudParam);
            grpFilters.Controls.Add(lblPresets);
            grpFilters.Controls.Add(cbPresets);
            grpFilters.Location = new Point(545, 215);
            grpFilters.Name = "grpFilters";
            grpFilters.Size = new Size(270, 230);
            grpFilters.TabIndex = 5;
            grpFilters.TabStop = false;
            grpFilters.Text = "Filtry";
            //
            // rbNone
            //
            rbNone.AutoSize = true;
            rbNone.Checked = true;
            rbNone.Location = new Point(12, 22);
            rbNone.Name = "rbNone";
            rbNone.Size = new Size(83, 19);
            rbNone.TabIndex = 0;
            rbNone.TabStop = true;
            rbNone.Text = "Brak filtra";
            rbNone.UseVisualStyleBackColor = true;
            //
            // rbNegation
            //
            rbNegation.AutoSize = true;
            rbNegation.Location = new Point(12, 45);
            rbNegation.Name = "rbNegation";
            rbNegation.Size = new Size(70, 19);
            rbNegation.TabIndex = 1;
            rbNegation.Text = "Negacja";
            rbNegation.UseVisualStyleBackColor = true;
            //
            // rbBrightness
            //
            rbBrightness.AutoSize = true;
            rbBrightness.Location = new Point(12, 68);
            rbBrightness.Name = "rbBrightness";
            rbBrightness.Size = new Size(112, 19);
            rbBrightness.TabIndex = 2;
            rbBrightness.Text = "Zmiana jasności";
            rbBrightness.UseVisualStyleBackColor = true;
            //
            // rbGamma
            //
            rbGamma.AutoSize = true;
            rbGamma.Location = new Point(12, 91);
            rbGamma.Name = "rbGamma";
            rbGamma.Size = new Size(110, 19);
            rbGamma.TabIndex = 3;
            rbGamma.Text = "Korekcja gamma";
            rbGamma.UseVisualStyleBackColor = true;
            //
            // rbContrast
            //
            rbContrast.AutoSize = true;
            rbContrast.Location = new Point(12, 114);
            rbContrast.Name = "rbContrast";
            rbContrast.Size = new Size(70, 19);
            rbContrast.TabIndex = 4;
            rbContrast.Text = "Kontrast";
            rbContrast.UseVisualStyleBackColor = true;
            //
            // rbCustom
            //
            rbCustom.AutoSize = true;
            rbCustom.Location = new Point(12, 137);
            rbCustom.Name = "rbCustom";
            rbCustom.Size = new Size(156, 19);
            rbCustom.TabIndex = 5;
            rbCustom.Text = "Własna funkcja";
            rbCustom.UseVisualStyleBackColor = true;
            //
            // lblParam
            //
            lblParam.AutoSize = true;
            lblParam.Location = new Point(12, 170);
            lblParam.Name = "lblParam";
            lblParam.Size = new Size(62, 15);
            lblParam.TabIndex = 6;
            lblParam.Text = "Parametr:";
            //
            // nudParam
            //
            nudParam.DecimalPlaces = 2;
            nudParam.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudParam.Location = new Point(110, 167);
            nudParam.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            nudParam.Minimum = new decimal(new int[] { 255, 0, 0, int.MinValue });
            nudParam.Name = "nudParam";
            nudParam.Size = new Size(145, 23);
            nudParam.TabIndex = 7;
            nudParam.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblPresets
            //
            lblPresets.AutoSize = true;
            lblPresets.Location = new Point(12, 200);
            lblPresets.Name = "lblPresets";
            lblPresets.Size = new Size(88, 15);
            lblPresets.TabIndex = 8;
            lblPresets.Text = "Gotowe krzywe:";
            //
            // cbPresets
            //
            cbPresets.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPresets.FormattingEnabled = true;
            cbPresets.Location = new Point(110, 197);
            cbPresets.Name = "cbPresets";
            cbPresets.Size = new Size(145, 23);
            cbPresets.TabIndex = 9;
            //
            // curveEditor
            //
            curveEditor.BackColor = Color.White;
            curveEditor.Location = new Point(545, 455);
            curveEditor.Name = "curveEditor";
            curveEditor.Size = new Size(270, 270);
            curveEditor.TabIndex = 6;
            //
            // histR
            //
            histR.BackColor = Color.White;
            histR.BarColor = Color.Red;
            histR.ChannelName = "R:";
            histR.Location = new Point(830, 35);
            histR.Name = "histR";
            histR.Size = new Size(360, 225);
            histR.TabIndex = 7;
            //
            // histG
            //
            histG.BackColor = Color.White;
            histG.BarColor = Color.Green;
            histG.ChannelName = "G:";
            histG.Location = new Point(830, 268);
            histG.Name = "histG";
            histG.Size = new Size(360, 225);
            histG.TabIndex = 8;
            //
            // histB
            //
            histB.BackColor = Color.White;
            histB.BarColor = Color.Blue;
            histB.ChannelName = "B:";
            histB.Location = new Point(830, 501);
            histB.Name = "histB";
            histB.Size = new Size(360, 225);
            histB.TabIndex = 9;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 740);
            Controls.Add(pnlImage);
            Controls.Add(grpMode);
            Controls.Add(btnApply);
            Controls.Add(btnReset);
            Controls.Add(grpFilters);
            Controls.Add(curveEditor);
            Controls.Add(histR);
            Controls.Add(histG);
            Controls.Add(histB);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GK – Zadanie 5";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlImage.ResumeLayout(false);
            pnlImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbImage).EndInit();
            grpMode.ResumeLayout(false);
            grpMode.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbBrushRadius).EndInit();
            grpFilters.ResumeLayout(false);
            grpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudParam).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem miFile;
        private ToolStripMenuItem miOpen;
        private ToolStripMenuItem miGenerate;
        private ToolStripMenuItem miSave;
        private ToolStripSeparator miSeparator1;
        private ToolStripMenuItem miExit;
        private ToolStripMenuItem miEdit;
        private ToolStripMenuItem miReset;
        private ToolStripMenuItem miHelp;
        private OpenFileDialog ofdOpen;
        private SaveFileDialog sfdSave;
        private Panel pnlImage;
        private PictureBox pbImage;
        private GroupBox grpMode;
        private RadioButton rbWholeImage;
        private RadioButton rbBrush;
        private Label lblRadiusCaption;
        private TrackBar tbBrushRadius;
        private Label lblRadius;
        private Button btnApply;
        private Button btnReset;
        private GroupBox grpFilters;
        private RadioButton rbNone;
        private RadioButton rbNegation;
        private RadioButton rbBrightness;
        private RadioButton rbGamma;
        private RadioButton rbContrast;
        private RadioButton rbCustom;
        private Label lblParam;
        private NumericUpDown nudParam;
        private Label lblPresets;
        private ComboBox cbPresets;
        private gk3.UI.CurveEditor curveEditor;
        private gk3.UI.HistogramView histR;
        private gk3.UI.HistogramView histG;
        private gk3.UI.HistogramView histB;
    }
}
