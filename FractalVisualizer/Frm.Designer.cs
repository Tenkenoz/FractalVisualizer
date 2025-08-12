using System.Windows.Forms;

namespace FractalVisualizer
{
    partial class Frm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox comboFractals;
        private System.Windows.Forms.NumericUpDown numIterations;
        private System.Windows.Forms.Button btnDraw;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblFractal;
        private System.Windows.Forms.Label lblIter;
        private System.Windows.Forms.TrackBar trackRotation;
        private System.Windows.Forms.Label lblRotation;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Button btnToggleTheme;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.comboFractals = new System.Windows.Forms.ComboBox();
            this.numIterations = new System.Windows.Forms.NumericUpDown();
            this.btnDraw = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblFractal = new System.Windows.Forms.Label();
            this.lblIter = new System.Windows.Forms.Label();
            this.trackRotation = new System.Windows.Forms.TrackBar();
            this.lblRotation = new System.Windows.Forms.Label();
            this.topPanel = new System.Windows.Forms.Panel();
            this.btnToggleTheme = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIterations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackRotation)).BeginInit();
            this.topPanel.SuspendLayout();
            this.SuspendLayout();

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "Form1";
            this.Text = "🌌 Visualizador de Fractales";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(40, 44, 52);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;

            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(60, 63, 68);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Height = 70;
            this.topPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;

            // 
            // lblFractal
            // 
            this.lblFractal.AutoSize = true;
            this.lblFractal.Location = new System.Drawing.Point(20, 25);
            this.lblFractal.ForeColor = System.Drawing.Color.LightGray;
            this.lblFractal.Text = "Fractal:";

            // 
            // comboFractals
            // 
            this.comboFractals.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFractals.Location = new System.Drawing.Point(80, 22);
            this.comboFractals.Size = new System.Drawing.Size(140, 25);
            this.comboFractals.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.comboFractals.ForeColor = System.Drawing.Color.White;
            this.comboFractals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // 
            // lblIter
            // 
            this.lblIter.AutoSize = true;
            this.lblIter.Location = new System.Drawing.Point(240, 25);
            this.lblIter.ForeColor = System.Drawing.Color.LightGray;
            this.lblIter.Text = "Nivel:";

            // 
            // numIterations
            // 
            this.numIterations.Location = new System.Drawing.Point(290, 22);
            this.numIterations.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            this.numIterations.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numIterations.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.numIterations.Size = new System.Drawing.Size(60, 25);
            this.numIterations.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.numIterations.ForeColor = System.Drawing.Color.White;
            this.numIterations.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // 
            // btnDraw
            // 
            this.btnDraw.Location = new System.Drawing.Point(370, 18);
            this.btnDraw.Size = new System.Drawing.Size(90, 32);
            this.btnDraw.Text = "Dibujar";
            this.btnDraw.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnDraw.ForeColor = System.Drawing.Color.White;
            this.btnDraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDraw.FlatAppearance.BorderSize = 0;
            this.btnDraw.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDraw.Click += new System.EventHandler(this.btnDraw_Click);
            this.btnDraw.MouseEnter += new System.EventHandler(this.BtnDraw_MouseEnter);
            this.btnDraw.MouseLeave += new System.EventHandler(this.BtnDraw_MouseLeave);

            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(470, 18);
            this.btnSave.Size = new System.Drawing.Size(140, 32);
            this.btnSave.Text = "Guardar Imagen";
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 153, 76);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.MouseEnter += new System.EventHandler(this.BtnSave_MouseEnter);
            this.btnSave.MouseLeave += new System.EventHandler(this.BtnSave_MouseLeave);

            // 
            // lblRotation
            // 
            this.lblRotation.AutoSize = true;
            this.lblRotation.Location = new System.Drawing.Point(630, 25);
            this.lblRotation.ForeColor = System.Drawing.Color.LightGray;
            this.lblRotation.Text = "Rotar:";

            // 
            // trackRotation
            // 
            this.trackRotation.Location = new System.Drawing.Point(680, 15);
            this.trackRotation.Size = new System.Drawing.Size(180, 45);
            this.trackRotation.Maximum = 360;
            this.trackRotation.Minimum = 0;
            this.trackRotation.TickFrequency = 30;
            this.trackRotation.BackColor = System.Drawing.Color.FromArgb(60, 63, 68);
            this.trackRotation.ForeColor = System.Drawing.Color.LightGray;
            this.trackRotation.Scroll += new System.EventHandler(this.trackRotation_Scroll);

            // 
            // btnToggleTheme
            // 
            this.btnToggleTheme.Location = new System.Drawing.Point(880, 18);
            this.btnToggleTheme.Size = new System.Drawing.Size(120, 32);
            this.btnToggleTheme.Text = "Modo Claro";
            this.btnToggleTheme.BackColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.btnToggleTheme.ForeColor = System.Drawing.Color.White;
            this.btnToggleTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleTheme.FlatAppearance.BorderSize = 0;
            this.btnToggleTheme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleTheme.Click += new System.EventHandler(this.btnToggleTheme_Click);

            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 85);
            this.pictureBox1.Size = new System.Drawing.Size(1170, 610);
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseWheel);
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);

            // 
            // Añadir controles al topPanel
            // 
            this.topPanel.Controls.Add(this.lblFractal);
            this.topPanel.Controls.Add(this.comboFractals);
            this.topPanel.Controls.Add(this.lblIter);
            this.topPanel.Controls.Add(this.numIterations);
            this.topPanel.Controls.Add(this.btnDraw);
            this.topPanel.Controls.Add(this.btnSave);
            this.topPanel.Controls.Add(this.lblRotation);
            this.topPanel.Controls.Add(this.trackRotation);
            this.topPanel.Controls.Add(this.btnToggleTheme);

            // 
            // Añadir controles al formulario
            // 
            this.Controls.Add(this.topPanel);
            this.Controls.Add(this.pictureBox1);

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIterations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackRotation)).EndInit();
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.ResumeLayout(false);
        }

    }
}
