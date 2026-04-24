namespace BoxHouse
{
    partial class FormClientes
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
            this.gbCadastroCliente = new System.Windows.Forms.GroupBox();
            this.btnBuscarPorNome = new System.Windows.Forms.Button();
            this.btnLimparCampos = new System.Windows.Forms.Button();
            this.btnSalvarCliente = new System.Windows.Forms.Button();
            this.mtxtTelefone = new System.Windows.Forms.MaskedTextBox();
            this.txtNomePet = new System.Windows.Forms.TextBox();
            this.txtNomeCliente = new System.Windows.Forms.TextBox();
            this.lbNomePet = new System.Windows.Forms.Label();
            this.lbTelefone = new System.Windows.Forms.Label();
            this.lbNomeCliente = new System.Windows.Forms.Label();
            this.gbListaClientesCadastrados = new System.Windows.Forms.GroupBox();
            this.dgvClientesCadastrados = new System.Windows.Forms.DataGridView();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.gbCadastroCliente.SuspendLayout();
            this.gbListaClientesCadastrados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientesCadastrados)).BeginInit();
            this.SuspendLayout();
            // 
            // gbCadastroCliente
            // 
            this.gbCadastroCliente.Controls.Add(this.txtBuscar);
            this.gbCadastroCliente.Controls.Add(this.btnBuscarPorNome);
            this.gbCadastroCliente.Controls.Add(this.btnLimparCampos);
            this.gbCadastroCliente.Controls.Add(this.btnSalvarCliente);
            this.gbCadastroCliente.Controls.Add(this.mtxtTelefone);
            this.gbCadastroCliente.Controls.Add(this.txtNomePet);
            this.gbCadastroCliente.Controls.Add(this.txtNomeCliente);
            this.gbCadastroCliente.Controls.Add(this.lbNomePet);
            this.gbCadastroCliente.Controls.Add(this.lbTelefone);
            this.gbCadastroCliente.Controls.Add(this.lbNomeCliente);
            this.gbCadastroCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCadastroCliente.Location = new System.Drawing.Point(12, 12);
            this.gbCadastroCliente.Name = "gbCadastroCliente";
            this.gbCadastroCliente.Size = new System.Drawing.Size(709, 187);
            this.gbCadastroCliente.TabIndex = 0;
            this.gbCadastroCliente.TabStop = false;
            this.gbCadastroCliente.Text = "Cadastro de novo Cliente";
            // 
            // btnBuscarPorNome
            // 
            this.btnBuscarPorNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarPorNome.Location = new System.Drawing.Point(509, 137);
            this.btnBuscarPorNome.Name = "btnBuscarPorNome";
            this.btnBuscarPorNome.Size = new System.Drawing.Size(175, 23);
            this.btnBuscarPorNome.TabIndex = 9;
            this.btnBuscarPorNome.Text = "Buscar por Nome";
            this.btnBuscarPorNome.UseVisualStyleBackColor = true;
            this.btnBuscarPorNome.Click += new System.EventHandler(this.btnBuscarPorNome_Click);
            // 
            // btnLimparCampos
            // 
            this.btnLimparCampos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimparCampos.Location = new System.Drawing.Point(269, 137);
            this.btnLimparCampos.Name = "btnLimparCampos";
            this.btnLimparCampos.Size = new System.Drawing.Size(175, 23);
            this.btnLimparCampos.TabIndex = 8;
            this.btnLimparCampos.Text = "Limpar Campos";
            this.btnLimparCampos.UseVisualStyleBackColor = true;
            this.btnLimparCampos.Click += new System.EventHandler(this.btnLimparCampos_Click);
            // 
            // btnSalvarCliente
            // 
            this.btnSalvarCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvarCliente.Location = new System.Drawing.Point(9, 137);
            this.btnSalvarCliente.Name = "btnSalvarCliente";
            this.btnSalvarCliente.Size = new System.Drawing.Size(175, 23);
            this.btnSalvarCliente.TabIndex = 7;
            this.btnSalvarCliente.Text = "Salvar Cliente";
            this.btnSalvarCliente.UseVisualStyleBackColor = true;
            this.btnSalvarCliente.Click += new System.EventHandler(this.btnSalvarCliente_Click);
            // 
            // mtxtTelefone
            // 
            this.mtxtTelefone.Location = new System.Drawing.Point(122, 58);
            this.mtxtTelefone.Mask = "(99) 00000-0000";
            this.mtxtTelefone.Name = "mtxtTelefone";
            this.mtxtTelefone.Size = new System.Drawing.Size(123, 22);
            this.mtxtTelefone.TabIndex = 6;
            // 
            // txtNomePet
            // 
            this.txtNomePet.Location = new System.Drawing.Point(122, 84);
            this.txtNomePet.Name = "txtNomePet";
            this.txtNomePet.Size = new System.Drawing.Size(562, 22);
            this.txtNomePet.TabIndex = 5;
            // 
            // txtNomeCliente
            // 
            this.txtNomeCliente.Location = new System.Drawing.Point(122, 29);
            this.txtNomeCliente.Name = "txtNomeCliente";
            this.txtNomeCliente.Size = new System.Drawing.Size(562, 22);
            this.txtNomeCliente.TabIndex = 3;
            // 
            // lbNomePet
            // 
            this.lbNomePet.AutoSize = true;
            this.lbNomePet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNomePet.Location = new System.Drawing.Point(6, 82);
            this.lbNomePet.Name = "lbNomePet";
            this.lbNomePet.Size = new System.Drawing.Size(89, 16);
            this.lbNomePet.TabIndex = 2;
            this.lbNomePet.Text = "Nome do Pet:";
            // 
            // lbTelefone
            // 
            this.lbTelefone.AutoSize = true;
            this.lbTelefone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTelefone.Location = new System.Drawing.Point(6, 58);
            this.lbTelefone.Name = "lbTelefone";
            this.lbTelefone.Size = new System.Drawing.Size(64, 16);
            this.lbTelefone.TabIndex = 1;
            this.lbTelefone.Text = "Telefone:";
            // 
            // lbNomeCliente
            // 
            this.lbNomeCliente.AutoSize = true;
            this.lbNomeCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNomeCliente.Location = new System.Drawing.Point(6, 29);
            this.lbNomeCliente.Name = "lbNomeCliente";
            this.lbNomeCliente.Size = new System.Drawing.Size(47, 16);
            this.lbNomeCliente.TabIndex = 0;
            this.lbNomeCliente.Text = "Nome:";
            // 
            // gbListaClientesCadastrados
            // 
            this.gbListaClientesCadastrados.Controls.Add(this.dgvClientesCadastrados);
            this.gbListaClientesCadastrados.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbListaClientesCadastrados.Location = new System.Drawing.Point(12, 249);
            this.gbListaClientesCadastrados.Name = "gbListaClientesCadastrados";
            this.gbListaClientesCadastrados.Size = new System.Drawing.Size(709, 189);
            this.gbListaClientesCadastrados.TabIndex = 1;
            this.gbListaClientesCadastrados.TabStop = false;
            this.gbListaClientesCadastrados.Text = "Lista de Clientes Cadastrados";
            // 
            // dgvClientesCadastrados
            // 
            this.dgvClientesCadastrados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClientesCadastrados.Location = new System.Drawing.Point(9, 19);
            this.dgvClientesCadastrados.Name = "dgvClientesCadastrados";
            this.dgvClientesCadastrados.Size = new System.Drawing.Size(694, 164);
            this.dgvClientesCadastrados.TabIndex = 0;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(509, 113);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(175, 22);
            this.txtBuscar.TabIndex = 10;
            // 
            // FormClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(729, 450);
            this.Controls.Add(this.gbListaClientesCadastrados);
            this.Controls.Add(this.gbCadastroCliente);
            this.Name = "FormClientes";
            this.Text = "FormClientes";
            this.Load += new System.EventHandler(this.FormClientes_Load);
            this.gbCadastroCliente.ResumeLayout(false);
            this.gbCadastroCliente.PerformLayout();
            this.gbListaClientesCadastrados.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientesCadastrados)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbCadastroCliente;
        private System.Windows.Forms.Label lbNomePet;
        private System.Windows.Forms.Label lbTelefone;
        private System.Windows.Forms.Label lbNomeCliente;
        private System.Windows.Forms.Button btnBuscarPorNome;
        private System.Windows.Forms.Button btnLimparCampos;
        private System.Windows.Forms.Button btnSalvarCliente;
        private System.Windows.Forms.MaskedTextBox mtxtTelefone;
        private System.Windows.Forms.TextBox txtNomePet;
        private System.Windows.Forms.TextBox txtNomeCliente;
        private System.Windows.Forms.GroupBox gbListaClientesCadastrados;
        private System.Windows.Forms.DataGridView dgvClientesCadastrados;
        private System.Windows.Forms.TextBox txtBuscar;
    }
}