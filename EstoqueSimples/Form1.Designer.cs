namespace EstoqueSimples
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
            lblNome = new Label();
            txtNome = new TextBox();
            lblQtd = new Label();
            numericUpDown1 = new NumericUpDown();
            btnAdcionar = new Button();
            dgvEstoque = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEstoque).BeginInit();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(40, 35);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(185, 30);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome do Produto:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(40, 77);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(175, 35);
            txtNome.TabIndex = 1;
            // 
            // lblQtd
            // 
            lblQtd.AutoSize = true;
            lblQtd.ForeColor = SystemColors.ControlText;
            lblQtd.Location = new Point(40, 142);
            lblQtd.Name = "lblQtd";
            lblQtd.Size = new Size(127, 30);
            lblQtd.TabIndex = 2;
            lblQtd.Text = "Quantidade:";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(40, 187);
            numericUpDown1.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(185, 35);
            numericUpDown1.TabIndex = 3;
            // 
            // btnAdcionar
            // 
            btnAdcionar.Location = new Point(43, 268);
            btnAdcionar.Name = "btnAdcionar";
            btnAdcionar.Size = new Size(256, 40);
            btnAdcionar.TabIndex = 4;
            btnAdcionar.Text = "Cadastrar no estoque";
            btnAdcionar.UseVisualStyleBackColor = true;
            // 
            // dgvEstoque
            // 
            dgvEstoque.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstoque.Location = new Point(358, 58);
            dgvEstoque.Name = "dgvEstoque";
            dgvEstoque.ReadOnly = true;
            dgvEstoque.RowHeadersWidth = 72;
            dgvEstoque.Size = new Size(420, 262);
            dgvEstoque.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvEstoque);
            Controls.Add(btnAdcionar);
            Controls.Add(numericUpDown1);
            Controls.Add(lblQtd);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEstoque).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private TextBox txtNome;
        private Label lblQtd;
        private NumericUpDown numericUpDown1;
        private Button btnAdcionar;
        private DataGridView dgvEstoque;
    }
}
