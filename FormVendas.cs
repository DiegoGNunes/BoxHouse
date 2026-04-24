using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BoxHouse
{
    public partial class FormVendas : Form
    {
        List<Produto> listaProdutos = new List<Produto>();
        decimal total = 0;

        public FormVendas()
        {
            InitializeComponent();
        }

        private void FormVendas_Load(object sender, EventArgs e)
        {
         
            listaProdutos.Add(new Produto("Ração", 50));
            listaProdutos.Add(new Produto("Brinquedo", 20));
            listaProdutos.Add(new Produto("Coleira", 30));

           // Criei a lista de produtos e deixei ela "amarrada" ao combobox.
            cbProdutos.DataSource = listaProdutos;

            // Aqui é para mostrar ao usuário o texto da propriedade nome.
            cbProdutos.DisplayMember = "Nome";

            // Aqui fica salvo o valor do item.
            cbProdutos.ValueMember = "Preco";

           
            dgvItensAdicionados.Columns.Clear();
            dgvItensAdicionados.Columns.Add("Produto", "Produto");
            dgvItensAdicionados.Columns.Add("Quantidade", "Quantidade");
            dgvItensAdicionados.Columns.Add("Preco", "Preço");
            dgvItensAdicionados.Columns.Add("Subtotal", "Subtotal");

            
            lbTotalPedido.Text = "Total do Pedido: R$ 0,00";
        }

        
        private void btnSelecionarProduto_Click(object sender, EventArgs e)

        {   // Aqui eu digo para o programa "se o valor for igual a 0, mostre a mensagem a seguir.".
            if (nmQuantidade.Value == 0)
            {
                MessageBox.Show("Quantidade deve ser maior que zero!");
                return;
            }

            // Aqui eu pego o objeto selecionado no combobox e trato ele como um Produto, me permitindo acessar o produto.Preco e produto.Nome mais fácilmente.
            Produto produto = (Produto)cbProdutos.SelectedItem;
            int quantidade = (int)nmQuantidade.Value;

            // Como aqui se trata de preço uso o decimal e digo que o valor total é igual ao valor do produto * a quantidade.
            decimal subtotal = produto.Preco * quantidade;

            dgvItensAdicionados.Rows.Add(
                produto.nomeProduto,
                quantidade,

                // Aqui eu exibo o valor com "F2", que vai mostrar apenas duas casas decimais.
                produto.Preco.ToString("F2"),

                // Aqui eu mostro o subtotal, de acordo com os itens selecionados.
                subtotal.ToString("F2")
            );

            // Aqui eu somo o subtotal ao que já existe no geral.
            total += subtotal;

            lbTotalPedido.Text = "Total do Pedido: R$ " + total.ToString("F2");
        }

        
        private void btnFinalizarPedido_Click(object sender, EventArgs e)
        {
            // Aqui eu digo que caso a quantidade de itens seja igual a 0, é para exibir a mensagem.
            if (dgvItensAdicionados.Rows.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um item ao pedido!");
                return;
            }

            MessageBox.Show("Pedido finalizado!\nTotal: R$ " + total.ToString("F2"));

           
            dgvItensAdicionados.Rows.Clear();
            total = 0;
            lbTotalPedido.Text = "Total do Pedido: R$ 0,00";
        }
    }
}