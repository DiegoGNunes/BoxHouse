namespace BoxHouse
{
    partial class FormVendas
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
            this.cbProdutos = new System.Windows.Forms.ComboBox();
            this.nmQuantidade = new System.Windows.Forms.NumericUpDown();
            this.btnSelecionarProduto = new System.Windows.Forms.Button();
            this.gbProdutos = new System.Windows.Forms.GroupBox();
            this.lbQuantidade = new System.Windows.Forms.Label();
            this.lbProduto = new System.Windows.Forms.Label();
            this.gbItensPedidos = new System.Windows.Forms.GroupBox();
            this.dgvItensAdicionados = new System.Windows.Forms.DataGridView();
            this.lbTotalPedido = new System.Windows.Forms.Label();
            this.btnFinalizarPedido = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nmQuantidade)).BeginInit();
            this.gbProdutos.SuspendLayout();
            this.gbItensPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItensAdicionados)).BeginInit();
            this.SuspendLayout();
            // 
            // cbProdutos
            // 
            this.cbProdutos.FormattingEnabled = true;
            this.cbProdutos.Location = new System.Drawing.Point(92, 32);
            this.cbProdutos.Name = "cbProdutos";
            this.cbProdutos.Size = new System.Drawing.Size(374, 24);
            this.cbProdutos.TabIndex = 0;
            // 
            // nmQuantidade
            // 
            this.nmQuantidade.Location = new System.Drawing.Point(92, 72);
            this.nmQuantidade.Name = "nmQuantidade";
            this.nmQuantidade.Size = new System.Drawing.Size(120, 22);
            this.nmQuantidade.TabIndex = 1;
            // 
            // btnSelecionarProduto
            // 
            this.btnSelecionarProduto.Location = new System.Drawing.Point(463, 112);
            this.btnSelecionarProduto.Name = "btnSelecionarProduto";
            this.btnSelecionarProduto.Size = new System.Drawing.Size(129, 23);
            this.btnSelecionarProduto.TabIndex = 2;
            this.btnSelecionarProduto.Text = "Selecionar Produto";
            this.btnSelecionarProduto.UseVisualStyleBackColor = true;
            this.btnSelecionarProduto.Click += new System.EventHandler(this.btnSelecionarProduto_Click);
            // 
            // gbProdutos
            // 
            this.gbProdutos.Controls.Add(this.lbQuantidade);
            this.gbProdutos.Controls.Add(this.lbProduto);
            this.gbProdutos.Controls.Add(this.cbProdutos);
            this.gbProdutos.Controls.Add(this.btnSelecionarProduto);
            this.gbProdutos.Controls.Add(this.nmQuantidade);
            this.gbProdutos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbProdutos.Location = new System.Drawing.Point(98, 22);
            this.gbProdutos.Name = "gbProdutos";
            this.gbProdutos.Size = new System.Drawing.Size(601, 141);
            this.gbProdutos.TabIndex = 3;
            this.gbProdutos.TabStop = false;
            this.gbProdutos.Text = "Selecionar Produtos";
            // 
            // lbQuantidade
            // 
            this.lbQuantidade.AutoSize = true;
            this.lbQuantidade.Location = new System.Drawing.Point(6, 78);
            this.lbQuantidade.Name = "lbQuantidade";
            this.lbQuantidade.Size = new System.Drawing.Size(80, 16);
            this.lbQuantidade.TabIndex = 4;
            this.lbQuantidade.Text = "Quantidade:";
            // 
            // lbProduto
            // 
            this.lbProduto.AutoSize = true;
            this.lbProduto.Location = new System.Drawing.Point(6, 35);
            this.lbProduto.Name = "lbProduto";
            this.lbProduto.Size = new System.Drawing.Size(57, 16);
            this.lbProduto.TabIndex = 3;
            this.lbProduto.Text = "Produto:";
            // 
            // gbItensPedidos
            // 
            this.gbItensPedidos.Controls.Add(this.dgvItensAdicionados);
            this.gbItensPedidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbItensPedidos.Location = new System.Drawing.Point(98, 198);
            this.gbItensPedidos.Name = "gbItensPedidos";
            this.gbItensPedidos.Size = new System.Drawing.Size(601, 234);
            this.gbItensPedidos.TabIndex = 4;
            this.gbItensPedidos.TabStop = false;
            this.gbItensPedidos.Text = "Itens do Pedido";
            // 
            // dgvItensAdicionados
            // 
            this.dgvItensAdicionados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItensAdicionados.Location = new System.Drawing.Point(6, 19);
            this.dgvItensAdicionados.Name = "dgvItensAdicionados";
            this.dgvItensAdicionados.Size = new System.Drawing.Size(586, 209);
            this.dgvItensAdicionados.TabIndex = 0;
            // 
            // lbTotalPedido
            // 
            this.lbTotalPedido.AutoSize = true;
            this.lbTotalPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalPedido.Location = new System.Drawing.Point(99, 446);
            this.lbTotalPedido.Name = "lbTotalPedido";
            this.lbTotalPedido.Size = new System.Drawing.Size(281, 25);
            this.lbTotalPedido.TabIndex = 5;
            this.lbTotalPedido.Text = "Total do Pedido : R$ 0,00";
            // 
            // btnFinalizarPedido
            // 
            this.btnFinalizarPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFinalizarPedido.Location = new System.Drawing.Point(562, 438);
            this.btnFinalizarPedido.Name = "btnFinalizarPedido";
            this.btnFinalizarPedido.Size = new System.Drawing.Size(137, 33);
            this.btnFinalizarPedido.TabIndex = 6;
            this.btnFinalizarPedido.Text = "Finalizar Pedido";
            this.btnFinalizarPedido.UseVisualStyleBackColor = true;
            this.btnFinalizarPedido.Click += new System.EventHandler(this.btnFinalizarPedido_Click);
            // 
            // FormVendas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 493);
            this.Controls.Add(this.btnFinalizarPedido);
            this.Controls.Add(this.lbTotalPedido);
            this.Controls.Add(this.gbItensPedidos);
            this.Controls.Add(this.gbProdutos);
            this.Name = "FormVendas";
            this.Text = "FormVendas";
            this.Load += new System.EventHandler(this.FormVendas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nmQuantidade)).EndInit();
            this.gbProdutos.ResumeLayout(false);
            this.gbProdutos.PerformLayout();
            this.gbItensPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItensAdicionados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbProdutos;
        private System.Windows.Forms.NumericUpDown nmQuantidade;
        private System.Windows.Forms.Button btnSelecionarProduto;
        private System.Windows.Forms.GroupBox gbProdutos;
        private System.Windows.Forms.Label lbQuantidade;
        private System.Windows.Forms.Label lbProduto;
        private System.Windows.Forms.GroupBox gbItensPedidos;
        private System.Windows.Forms.DataGridView dgvItensAdicionados;
        private System.Windows.Forms.Label lbTotalPedido;
        private System.Windows.Forms.Button btnFinalizarPedido;
    }
}