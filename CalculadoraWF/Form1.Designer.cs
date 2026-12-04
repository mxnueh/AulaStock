namespace CalculadoraWF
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
            button1 = new Button();
            label1 = new Label();
            dataTable = new DataGridView();
            label2 = new Label();
            categoryFilter = new ComboBox();
            brandFilter = new ComboBox();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataTable).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.DarkGreen;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(24, 92);
            button1.Name = "button1";
            button1.Size = new Size(216, 45);
            button1.TabIndex = 0;
            button1.Text = "Agregar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Sans Unicode", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(156, 26);
            label1.Name = "label1";
            label1.Size = new Size(868, 34);
            label1.TabIndex = 4;
            label1.Text = "ORGANIZA EL INVENTARIO DE TUS MATERIALES ESCOLARES";
            label1.Click += label1_Click;
            // 
            // dataTable
            // 
            dataTable.AllowUserToAddRows = false;
            dataTable.AllowUserToDeleteRows = false;
            dataTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataTable.BackgroundColor = SystemColors.ButtonHighlight;
            dataTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataTable.Location = new Point(24, 159);
            dataTable.Name = "dataTable";
            dataTable.RowHeadersWidth = 51;
            dataTable.Size = new Size(1387, 245);
            dataTable.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(300, 105);
            label2.Name = "label2";
            label2.Size = new Size(59, 19);
            label2.TabIndex = 6;
            label2.Text = "Filtros";
            label2.Click += label2_Click;
            // 
            // categoryFilter
            // 
            categoryFilter.FormattingEnabled = true;
            categoryFilter.Location = new Point(368, 100);
            categoryFilter.Name = "categoryFilter";
            categoryFilter.Size = new Size(209, 28);
            categoryFilter.TabIndex = 7;
            // 
            // brandFilter
            // 
            brandFilter.FormattingEnabled = true;
            brandFilter.Location = new Point(585, 100);
            brandFilter.Name = "brandFilter";
            brandFilter.Size = new Size(209, 28);
            brandFilter.TabIndex = 8;
            // 
            // button2
            // 
            button2.Location = new Point(831, 99);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 9;
            button2.Text = "Limpiar";
            button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1435, 430);
            Controls.Add(button2);
            Controls.Add(brandFilter);
            Controls.Add(categoryFilter);
            Controls.Add(label2);
            Controls.Add(dataTable);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private DataGridView dataTable;
        private Label label2;
        private ComboBox categoryFilter;
        private ComboBox brandFilter;
        private Button button2;
    }
}
