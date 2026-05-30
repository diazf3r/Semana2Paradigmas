namespace Semana2Paradigmas.vista
{
    partial class agregar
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
            dgv = new DataGridView();
            button2 = new Button();
            button1 = new Button();
            nStock = new NumericUpDown();
            nPrecio = new NumericUpDown();
            txtNombre = new TextBox();
            txtCodigo = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            textBox1 = new TextBox();
            label6 = new Label();
            button7 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nPrecio).BeginInit();
            SuspendLayout();
            // 
            // dgv
            // 
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(466, 71);
            dgv.Name = "dgv";
            dgv.RowHeadersWidth = 51;
            dgv.Size = new Size(667, 284);
            dgv.TabIndex = 24;
            // 
            // button2
            // 
            button2.Location = new Point(156, 346);
            button2.Name = "button2";
            button2.Size = new Size(121, 56);
            button2.TabIndex = 23;
            button2.Text = "Cancelar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(29, 346);
            button1.Name = "button1";
            button1.Size = new Size(121, 56);
            button1.TabIndex = 22;
            button1.Text = "Agregar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // nStock
            // 
            nStock.DecimalPlaces = 2;
            nStock.Location = new Point(93, 287);
            nStock.Name = "nStock";
            nStock.Size = new Size(103, 27);
            nStock.TabIndex = 21;
            nStock.TextAlign = HorizontalAlignment.Right;
            nStock.ThousandsSeparator = true;
            // 
            // nPrecio
            // 
            nPrecio.DecimalPlaces = 2;
            nPrecio.Location = new Point(93, 224);
            nPrecio.Name = "nPrecio";
            nPrecio.Size = new Size(103, 27);
            nPrecio.TabIndex = 20;
            nPrecio.TextAlign = HorizontalAlignment.Right;
            nPrecio.ThousandsSeparator = true;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(93, 158);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(296, 27);
            txtNombre.TabIndex = 19;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(93, 99);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(103, 27);
            txtCodigo.TabIndex = 18;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F);
            label5.Location = new Point(29, 99);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 17;
            label5.Text = "Código";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.Location = new Point(29, 159);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 16;
            label4.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(29, 225);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 15;
            label3.Text = "Precio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(29, 290);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 14;
            label2.Text = "Stock";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(29, 27);
            label1.Name = "label1";
            label1.Size = new Size(110, 32);
            label1.TabIndex = 13;
            label1.Text = "Producto";
            // 
            // button4
            // 
            button4.Location = new Point(29, 439);
            button4.Name = "button4";
            button4.Size = new Size(121, 56);
            button4.TabIndex = 22;
            button4.Text = "producto mas caro";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(156, 439);
            button5.Name = "button5";
            button5.Size = new Size(121, 56);
            button5.TabIndex = 22;
            button5.Text = "Producto mas barato";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(466, 361);
            button6.Name = "button6";
            button6.Size = new Size(121, 56);
            button6.TabIndex = 23;
            button6.Text = "Ordenar por precio";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(466, 33);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(296, 27);
            textBox1.TabIndex = 19;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F);
            label6.Location = new Point(396, 40);
            label6.Name = "label6";
            label6.Size = new Size(64, 20);
            label6.TabIndex = 16;
            label6.Text = "Nombre";
            // 
            // button7
            // 
            button7.Location = new Point(288, 439);
            button7.Name = "button7";
            button7.Size = new Size(121, 56);
            button7.TabIndex = 23;
            button7.Text = "Promedio Precios";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // agregar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1145, 561);
            Controls.Add(dgv);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button2);
            Controls.Add(button4);
            Controls.Add(button1);
            Controls.Add(nStock);
            Controls.Add(nPrecio);
            Controls.Add(textBox1);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "agregar";
            Text = "agregar";
            Load += agregar_Load;
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)nStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nPrecio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgv;
        private Button button2;
        private Button button1;
        private NumericUpDown nStock;
        private NumericUpDown nPrecio;
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button button4;
        private Button button5;
        private Button button6;
        private TextBox textBox1;
        private Label label6;
        private Button button7;
    }
}