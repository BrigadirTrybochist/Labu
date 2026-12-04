namespace lab06_1
{
    partial class fMain : Form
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

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fMain));
            tbx1min = new TextBox();
            tbx1max = new TextBox();
            tbdx1 = new TextBox();
            tbx2min = new TextBox();
            tbx2max = new TextBox();
            tbdx2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            gv = new DataGridView();
            btnCalc = new Button();
            btnSave = new Button();
            btnExit = new Button();
            btnLoad = new Button();
            btnClear = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)gv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // tbx1min
            // 
            tbx1min.Location = new Point(12, 75);
            tbx1min.Name = "tbx1min";
            tbx1min.Size = new Size(100, 23);
            tbx1min.TabIndex = 0;
            // 
            // tbx1max
            // 
            tbx1max.Location = new Point(118, 75);
            tbx1max.Name = "tbx1max";
            tbx1max.Size = new Size(100, 23);
            tbx1max.TabIndex = 1;
            // 
            // tbdx1
            // 
            tbdx1.Location = new Point(224, 75);
            tbdx1.Name = "tbdx1";
            tbdx1.Size = new Size(100, 23);
            tbdx1.TabIndex = 2;
            // 
            // tbx2min
            // 
            tbx2min.Location = new Point(12, 149);
            tbx2min.Name = "tbx2min";
            tbx2min.Size = new Size(100, 23);
            tbx2min.TabIndex = 3;
            // 
            // tbx2max
            // 
            tbx2max.Location = new Point(118, 149);
            tbx2max.Name = "tbx2max";
            tbx2max.Size = new Size(100, 23);
            tbx2max.TabIndex = 4;
            // 
            // tbdx2
            // 
            tbdx2.Location = new Point(224, 149);
            tbdx2.Name = "tbdx2";
            tbdx2.Size = new Size(100, 23);
            tbdx2.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 52);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 6;
            label1.Text = "X1min";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(118, 52);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 7;
            label2.Text = "X1max";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(224, 52);
            label3.Name = "label3";
            label3.Size = new Size(27, 15);
            label3.TabIndex = 8;
            label3.Text = "dX1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 126);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 9;
            label4.Text = "X2min";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(118, 126);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 10;
            label5.Text = "X2max";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(224, 126);
            label6.Name = "label6";
            label6.Size = new Size(27, 15);
            label6.TabIndex = 11;
            label6.Text = "dX2";
            // 
            // gv
            // 
            gv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gv.Location = new Point(12, 190);
            gv.Name = "gv";
            gv.Size = new Size(470, 240);
            gv.TabIndex = 12;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(500, 190);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(160, 34);
            btnCalc.TabIndex = 13;
            btnCalc.Text = "Розрахувати";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(500, 274);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 34);
            btnSave.TabIndex = 15;
            btnSave.Text = "Зберегти у файл";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(500, 396);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(160, 34);
            btnExit.TabIndex = 17;
            btnExit.Text = "Вийти";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(500, 316);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(160, 34);
            btnLoad.TabIndex = 16;
            btnLoad.Text = "Завантажити з файлу";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(500, 232);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(160, 34);
            btnClear.TabIndex = 14;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(330, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(343, 447);
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(1, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(481, 447);
            pictureBox2.TabIndex = 19;
            pictureBox2.TabStop = false;
            // 
            // fMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(675, 450);
            Controls.Add(btnExit);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnCalc);
            Controls.Add(gv);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tbdx2);
            Controls.Add(tbx2max);
            Controls.Add(tbx2min);
            Controls.Add(tbdx1);
            Controls.Add(tbx1max);
            Controls.Add(tbx1min);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "fMain";
            Text = "Лабораторна робота №6_1";
            ((System.ComponentModel.ISupportInitialize)gv).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox tbx1min;
        private TextBox tbx1max;
        private TextBox tbdx1;
        private TextBox tbx2min;
        private TextBox tbx2max;
        private TextBox tbdx2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private DataGridView gv;
        private Button btnCalc;
        private Button btnSave;
        private Button btnExit;
        private Button btnLoad;
        private Button btnClear;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}