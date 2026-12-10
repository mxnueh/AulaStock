namespace AulaStock
{
    partial class AddMaterial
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
            label1 = new Label();
            label2 = new Label();
            this.nameBox = new TextBox();
            Nombre = new Label();
            label3 = new Label();
            categoryMaterial = new ComboBox();
            brandBox = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            minimumExistence = new ComboBox();
            maximumExistence = new ComboBox();
            label6 = new Label();
            button1 = new Button();
            label7 = new Label();
            barcodeBox = new TextBox();
            descriptionLabel = new Label();
            descriptionBox = new TextBox();
            label8 = new Label();
            quantityLabel = new Label();
            quantityBox = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)quantityBox).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Sans Unicode", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 24);
            label1.Name = "label1";
            label1.Size = new Size(467, 34);
            label1.TabIndex = 5;
            label1.Text = "AGREGAR UN NUEVO MATERIAL";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 89);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 6;
            // 
            // nameBox
            // 
            this.nameBox.Location = new Point(27, 112);
            this.nameBox.Name = "nameBox";
            this.nameBox.PlaceholderText = "  Ingrese el nombre del material";
            this.nameBox.MaxLength = 50;
            this.nameBox.Size = new Size(467, 27);
            this.nameBox.TabIndex = 7;
            // 
            // Nombre
            // 
            Nombre.AutoSize = true;
            Nombre.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Nombre.ForeColor = SystemColors.ControlText;
            Nombre.Location = new Point(28, 89);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(58, 17);
            Nombre.TabIndex = 8;
            Nombre.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(28, 154);
            label3.Name = "label3";
            label3.Size = new Size(67, 17);
            label3.TabIndex = 9;
            label3.Text = "Categoria";
            // 
            // categoryMaterial
            // 
            categoryMaterial.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryMaterial.FlatStyle = FlatStyle.System;
            categoryMaterial.FormattingEnabled = true;
            categoryMaterial.Location = new Point(27, 174);
            categoryMaterial.Name = "categoryMaterial";
            categoryMaterial.Size = new Size(467, 28);
            categoryMaterial.TabIndex = 13;
            // 
            // brandBox
            // 
            brandBox.DropDownStyle = ComboBoxStyle.DropDownList;
            brandBox.FlatStyle = FlatStyle.System;
            brandBox.FormattingEnabled = true;
            brandBox.Location = new Point(27, 234);
            brandBox.Name = "brandBox";
            brandBox.Size = new Size(467, 28);
            brandBox.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlText;
            label4.Location = new Point(28, 214);
            label4.Name = "label4";
            label4.Size = new Size(45, 17);
            label4.TabIndex = 14;
            label4.Text = "Marca";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlText;
            label5.Location = new Point(28, 274);
            label5.Name = "label5";
            label5.Size = new Size(120, 17);
            label5.TabIndex = 16;
            label5.Text = "Minima existencia";
            // 
            // minimumExistence
            // 
            minimumExistence.DropDownStyle = ComboBoxStyle.DropDownList;
            minimumExistence.FormattingEnabled = true;
            minimumExistence.Items.AddRange(new object[] { "5", "10", "15", "20", "25", "30" });
            minimumExistence.Location = new Point(28, 294);
            minimumExistence.Name = "minimumExistence";
            minimumExistence.Size = new Size(223, 28);
            minimumExistence.TabIndex = 17;
            // 
            // maximumExistence
            // 
            maximumExistence.DropDownStyle = ComboBoxStyle.DropDownList;
            maximumExistence.FormattingEnabled = true;
            maximumExistence.Items.AddRange(new object[] { "5", "10", "15", "20", "25", "30" });
            maximumExistence.Location = new Point(269, 294);
            maximumExistence.Name = "maximumExistence";
            maximumExistence.Size = new Size(225, 28);
            maximumExistence.TabIndex = 19;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlText;
            label6.Location = new Point(269, 274);
            label6.Name = "label6";
            label6.Size = new Size(120, 17);
            label6.TabIndex = 18;
            label6.Text = "Maxima existencia";
            // 
            // button1
            // 
            button1.BackColor = Color.DarkGreen;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.HighlightText;
            button1.Location = new Point(27, 552);
            button1.Name = "button1";
            button1.Size = new Size(467, 46);
            button1.TabIndex = 20;
            button1.Text = "Agregar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlText;
            label7.Location = new Point(30, 342);
            label7.Name = "label7";
            label7.Size = new Size(107, 17);
            label7.TabIndex = 23;
            label7.Text = "Codigo de Barra";
            // 
            // barcodeBox
            // 
            barcodeBox.Location = new Point(27, 365);
            barcodeBox.MaxLength = 12;
            barcodeBox.Name = "barcodeBox";
            barcodeBox.PlaceholderText = "  Ingrese el codigo de barra (e.g 123456789012)";
            barcodeBox.Size = new Size(467, 27);
            barcodeBox.TabIndex = 22;
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            descriptionLabel.Location = new Point(28, 462);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(78, 17);
            descriptionLabel.TabIndex = 24;
            descriptionLabel.Text = "Descripcion";
            // 
            // descriptionBox
            // 
            descriptionBox.Location = new Point(27, 482);
            descriptionBox.MaxLength = 100;
            descriptionBox.Multiline = true;
            descriptionBox.Name = "descriptionBox";
            descriptionBox.PlaceholderText = "  Ingrese una descripcion del material";
            descriptionBox.Size = new Size(467, 60);
            descriptionBox.TabIndex = 25;
            // 
            // quantityLabel
            // 
            quantityLabel.AutoSize = true;
            quantityLabel.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            quantityLabel.Location = new Point(28, 402);
            quantityLabel.Name = "quantityLabel";
            quantityLabel.Size = new Size(63, 17);
            quantityLabel.TabIndex = 26;
            quantityLabel.Text = "Cantidad";
            // 
            // quantityBox
            // 
            quantityBox.Location = new Point(27, 422);
            quantityBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            quantityBox.Name = "quantityBox";
            quantityBox.Size = new Size(467, 27);
            quantityBox.TabIndex = 24;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(54, 342);
            label8.Name = "label8";
            label8.Size = new Size(0, 20);
            label8.TabIndex = 21;
            // 
            // AddMaterial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(526, 618);
            Controls.Add(quantityLabel);
            Controls.Add(quantityBox);
            Controls.Add(label7);
            Controls.Add(barcodeBox);
            Controls.Add(descriptionLabel);
            Controls.Add(descriptionBox);
            Controls.Add(label8);
            Controls.Add(button1);
            Controls.Add(maximumExistence);
            Controls.Add(label6);
            Controls.Add(minimumExistence);
            Controls.Add(label5);
            Controls.Add(brandBox);
            Controls.Add(label4);
            Controls.Add(categoryMaterial);
            Controls.Add(label3);
            Controls.Add(Nombre);
            Controls.Add(this.nameBox);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddMaterial";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "AulaStock — Nuevo material";
            ((System.ComponentModel.ISupportInitialize)quantityBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox nameBox;
        private Label Nombre;
        private Label label3;
        private ComboBox categoryMaterial;
        private ComboBox brandBox;
        private Label label4;
        private Label label5;
        private ComboBox minimumExistence;
        private ComboBox maximumExistence;
        private Label label6;
        private Button button1;
        private Label label7;
        private TextBox barcodeBox;
        private Label descriptionLabel;
        private TextBox descriptionBox;
        private Label label8;
        private Label quantityLabel;
        private NumericUpDown quantityBox;
    }
}