namespace Lab06_2
{
    partial class fTown
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fTown));
            groupBox1 = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            tbYearIncome = new TextBox();
            label4 = new Label();
            label3 = new Label();
            tbRegion = new TextBox();
            label2 = new Label();
            label1 = new Label();
            tbName = new TextBox();
            tbSquare = new TextBox();
            tbPopulation = new TextBox();
            tbCountry = new TextBox();
            groupBox2 = new GroupBox();
            btnCancel = new Button();
            btnOk = new Button();
            chbHasAirport = new CheckBox();
            chbHasPort = new CheckBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(tbYearIncome);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(tbRegion);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(tbName);
            groupBox1.Controls.Add(tbSquare);
            groupBox1.Controls.Add(tbPopulation);
            groupBox1.Controls.Add(tbCountry);
            groupBox1.Location = new Point(50, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(191, 377);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "\"Загальні дані\"";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 239);
            label6.Name = "label6";
            label6.Size = new Size(86, 15);
            label6.TabIndex = 12;
            label6.Text = "Площа, кв. км";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 195);
            label5.Name = "label5";
            label5.Size = new Size(100, 15);
            label5.TabIndex = 11;
            label5.Text = "Річний дохід, грн";
            // 
            // tbYearIncome
            // 
            tbYearIncome.Location = new Point(0, 213);
            tbYearIncome.Name = "tbYearIncome";
            tbYearIncome.Size = new Size(100, 23);
            tbYearIncome.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 151);
            label4.Name = "label4";
            label4.Size = new Size(120, 15);
            label4.TabIndex = 10;
            label4.Text = "Кількість мешканців";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 107);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 9;
            label3.Text = "Регіон";
            // 
            // tbRegion
            // 
            tbRegion.Location = new Point(0, 125);
            tbRegion.Name = "tbRegion";
            tbRegion.Size = new Size(100, 23);
            tbRegion.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 63);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 8;
            label2.Text = "Країна";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 7;
            label1.Text = "Назва міста";
            // 
            // tbName
            // 
            tbName.Location = new Point(0, 37);
            tbName.Name = "tbName";
            tbName.Size = new Size(100, 23);
            tbName.TabIndex = 6;
            // 
            // tbSquare
            // 
            tbSquare.Location = new Point(0, 257);
            tbSquare.Name = "tbSquare";
            tbSquare.Size = new Size(100, 23);
            tbSquare.TabIndex = 5;
            // 
            // tbPopulation
            // 
            tbPopulation.Location = new Point(0, 169);
            tbPopulation.Name = "tbPopulation";
            tbPopulation.Size = new Size(100, 23);
            tbPopulation.TabIndex = 4;
            // 
            // tbCountry
            // 
            tbCountry.Location = new Point(0, 81);
            tbCountry.Name = "tbCountry";
            tbCountry.Size = new Size(100, 23);
            tbCountry.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnCancel);
            groupBox2.Controls.Add(btnOk);
            groupBox2.Controls.Add(chbHasAirport);
            groupBox2.Controls.Add(chbHasPort);
            groupBox2.Location = new Point(247, 36);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(191, 377);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "\"Транспорт\"";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(6, 348);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(6, 319);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 2;
            btnOk.Text = "Ok";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // chbHasAirport
            // 
            chbHasAirport.AutoSize = true;
            chbHasAirport.Location = new Point(6, 81);
            chbHasAirport.Name = "chbHasAirport";
            chbHasAirport.Size = new Size(147, 19);
            chbHasAirport.TabIndex = 1;
            chbHasAirport.Text = "\"Місто має аеропорт\"";
            chbHasAirport.UseVisualStyleBackColor = true;
            // 
            // chbHasPort
            // 
            chbHasPort.AutoSize = true;
            chbHasPort.Location = new Point(6, 37);
            chbHasPort.Name = "chbHasPort";
            chbHasPort.Size = new Size(121, 19);
            chbHasPort.TabIndex = 0;
            chbHasPort.Text = "\"Місто має порт\"";
            chbHasPort.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(-1, -6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(805, 457);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // fTown
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(pictureBox1);
            MaximizeBox = false;
            Name = "fTown";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Дані про нове місто";
            Load += fTown_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox tbName;
        private TextBox tbSquare;
        private TextBox tbPopulation;
        private TextBox tbRegion;
        private TextBox tbYearIncome;
        private TextBox tbCountry;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private CheckBox chbHasPort;
        private CheckBox chbHasAirport;
        private Button btnCancel;
        private Button btnOk;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private PictureBox pictureBox1;
    }
}