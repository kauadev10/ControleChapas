namespace ControleChapas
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
            label1 = new Label();
            dtpData = new DateTimePicker();
            label2 = new Label();
            txtOP = new TextBox();
            label3 = new Label();
            txtTrabalho = new TextBox();
            label4 = new Label();
            numQuantidade = new NumericUpDown();
            label5 = new Label();
            txtOperador = new TextBox();
            btnSalvar = new Button();
            label6 = new Label();
            txtCliente = new TextBox();
            dgvRegistros = new DataGridView();
            lblTotalChapas = new Label();
            lblCaixas = new Label();
            lblRestantes = new Label();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRegistros).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 28);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "Data";
            label1.Click += label1_Click;
            // 
            // dtpData
            // 
            dtpData.Location = new Point(12, 65);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(136, 23);
            dtpData.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(182, 28);
            label2.Name = "label2";
            label2.Size = new Size(86, 15);
            label2.TabIndex = 2;
            label2.Text = "Número da OP";
            // 
            // txtOP
            // 
            txtOP.Location = new Point(182, 64);
            txtOP.Name = "txtOP";
            txtOP.Size = new Size(100, 23);
            txtOP.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(511, 28);
            label3.Name = "label3";
            label3.Size = new Size(106, 15);
            label3.TabIndex = 4;
            label3.Text = "Nome do Trabalho";
            // 
            // txtTrabalho
            // 
            txtTrabalho.Location = new Point(499, 65);
            txtTrabalho.Name = "txtTrabalho";
            txtTrabalho.Size = new Size(127, 23);
            txtTrabalho.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(663, 28);
            label4.Name = "label4";
            label4.Size = new Size(122, 15);
            label4.TabIndex = 6;
            label4.Text = "Quantidade de Chapa";
            // 
            // numQuantidade
            // 
            numQuantidade.Location = new Point(665, 64);
            numQuantidade.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numQuantidade.Name = "numQuantidade";
            numQuantidade.Size = new Size(120, 23);
            numQuantidade.TabIndex = 7;
            numQuantidade.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(836, 28);
            label5.Name = "label5";
            label5.Size = new Size(57, 15);
            label5.TabIndex = 8;
            label5.Text = "Operador";
            // 
            // txtOperador
            // 
            txtOperador.Location = new Point(836, 65);
            txtOperador.Name = "txtOperador";
            txtOperador.Size = new Size(124, 23);
            txtOperador.TabIndex = 9;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(1049, 24);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(155, 23);
            btnSalvar.TabIndex = 10;
            btnSalvar.Text = "Salvar Registro";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(370, 28);
            label6.Name = "label6";
            label6.Size = new Size(44, 15);
            label6.TabIndex = 11;
            label6.Text = "Cliente";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(331, 63);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(123, 23);
            txtCliente.TabIndex = 12;
            // 
            // dgvRegistros
            // 
            dgvRegistros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRegistros.Location = new Point(12, 213);
            dgvRegistros.Name = "dgvRegistros";
            dgvRegistros.Size = new Size(1207, 370);
            dgvRegistros.TabIndex = 13;
            dgvRegistros.CellContentClick += dataGridView1_CellContentClick;
            // 
            // lblTotalChapas
            // 
            lblTotalChapas.AutoSize = true;
            lblTotalChapas.Location = new Point(1049, 112);
            lblTotalChapas.Name = "lblTotalChapas";
            lblTotalChapas.Size = new Size(103, 15);
            lblTotalChapas.TabIndex = 14;
            lblTotalChapas.Text = "Total de Chapas: 0";
            lblTotalChapas.Click += label7_Click;
            // 
            // lblCaixas
            // 
            lblCaixas.AutoSize = true;
            lblCaixas.Location = new Point(1049, 140);
            lblCaixas.Name = "lblCaixas";
            lblCaixas.Size = new Size(112, 15);
            lblCaixas.TabIndex = 15;
            lblCaixas.Text = "Caixas Completas: 0";
            lblCaixas.Click += label8_Click;
            // 
            // lblRestantes
            // 
            lblRestantes.AutoSize = true;
            lblRestantes.Location = new Point(1049, 171);
            lblRestantes.Name = "lblRestantes";
            lblRestantes.Size = new Size(111, 15);
            lblRestantes.TabIndex = 16;
            lblRestantes.Text = "Chapas Restantes: 0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1231, 595);
            Controls.Add(lblRestantes);
            Controls.Add(lblCaixas);
            Controls.Add(lblTotalChapas);
            Controls.Add(dgvRegistros);
            Controls.Add(txtCliente);
            Controls.Add(label6);
            Controls.Add(btnSalvar);
            Controls.Add(txtOperador);
            Controls.Add(label5);
            Controls.Add(numQuantidade);
            Controls.Add(label4);
            Controls.Add(txtTrabalho);
            Controls.Add(label3);
            Controls.Add(txtOP);
            Controls.Add(label2);
            Controls.Add(dtpData);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRegistros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dtpData;
        private Label label2;
        private TextBox txtOP;
        private Label label3;
        private TextBox txtTrabalho;
        private Label label4;
        private NumericUpDown numQuantidade;
        private Label label5;
        private TextBox txtOperador;
        private Button btnSalvar;
        private Label label6;
        private TextBox txtCliente;
        private DataGridView dgvRegistros;
        private Label lblTotalChapas;
        private Label lblCaixas;
        private Label lblRestantes;
    }
}
