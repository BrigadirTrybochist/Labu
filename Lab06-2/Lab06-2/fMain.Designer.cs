using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab06_2
{
    partial class fMain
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
            tbTownsInfo = new TextBox();
            btnAddTown = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // tbTownsInfo
            // 
            tbTownsInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbTownsInfo.Location = new Point(12, 12);
            tbTownsInfo.Multiline = true;
            tbTownsInfo.Name = "tbTownsInfo";
            tbTownsInfo.ReadOnly = true;
            tbTownsInfo.ScrollBars = ScrollBars.Vertical;
            tbTownsInfo.Size = new Size(610, 426);
            tbTownsInfo.TabIndex = 0;
            // 
            // btnAddTown
            // 
            btnAddTown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddTown.Location = new Point(638, 12);
            btnAddTown.Name = "btnAddTown";
            btnAddTown.Size = new Size(150, 36);
            btnAddTown.TabIndex = 1;
            btnAddTown.Text = "Додати місто";
            btnAddTown.UseVisualStyleBackColor = true;
            btnAddTown.Click += btnAddTown_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Location = new Point(638, 58);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 36);
            btnSave.TabIndex = 2;
            btnSave.Text = "Зберегти у файл";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoad.Location = new Point(638, 104);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(150, 36);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Завантажити з файлу";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(638, 402);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 36);
            btnClose.TabIndex = 4;
            btnClose.Text = "Закрити";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // fMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClose);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(btnAddTown);
            Controls.Add(tbTownsInfo);
            Name = "fMain";
            Text = "Міста — Лабораторна робота №6";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbTownsInfo;
        private Button btnAddTown;
        private Button btnSave;
        private Button btnLoad;
        private Button btnClose;
    }
}