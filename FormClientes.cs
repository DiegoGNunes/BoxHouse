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
    public partial class FormClientes : Form
    {
        List<Cliente> listaClientes = new List<Cliente>();

        public FormClientes()
        {
            InitializeComponent();
        }

        private void FormClientes_Load(object sender, EventArgs e)
        {
        
            dgvClientesCadastrados.Columns.Add("Nome", "Nome");
            dgvClientesCadastrados.Columns.Add("Telefone", "Telefone");
            dgvClientesCadastrados.Columns.Add("Pet", "Pet");
        }

        private void btnSalvarCliente_Click(object sender, EventArgs e)
        {
            string nome = txtNomeCliente.Text;
            // Aqui usei string porque o telefone tem parênteses, o Trim retira os espaços.
            string telefone = mtxtTelefone.Text.Trim();
            string pet = txtNomePet.Text;

            //Aqui eu faço a checagem se o telefone está completo, se não estiver, ele vai exibir o texto pedindo para o usuário colocar o telefone completo.
            if (!mtxtTelefone.MaskFull)
            {
                MessageBox.Show("Preencha o telefone completo!");
                return;
            }

            // Procura na lista qualquer "Any" item, onde cada item vai ser chamado de "c", tal que, o nome desse "c" seja igual ao nome que digitei.
            // O "c" é um apelido para cliente.
            // && é um operador lógico que significa "E", serve para criar uma condição composta, para que o cliente seja considerado duplicado, tanto o nome quanto o telefone tem que ser idênticos.
            bool existe = listaClientes.Any(c =>
                c.nomeCliente == nome && c.Telefone == telefone);

            if (existe)
            {
                MessageBox.Show("Cliente já cadastrado!");
                return;
            }

            Cliente novo = new Cliente()
            {
                nomeCliente = nome,
                Telefone = telefone,
                Pet = pet
            };

            listaClientes.Add(novo);

            AtualizarGrid();
            LimparCampos();
        }

        private void AtualizarGrid()
        {
            dgvClientesCadastrados.Rows.Clear();

            foreach (Cliente c in listaClientes)
            {
                dgvClientesCadastrados.Rows.Add(c.nomeCliente, c.Telefone, c.Pet);
            }
        }

        private void LimparCampos()
        {
            txtNomeCliente.Clear();
            mtxtTelefone.Clear();
            txtNomePet.Clear();
        }

        private void btnBuscarPorNome_Click(object sender, EventArgs e)
        {
            {
                string busca = txtBuscar.Text.ToLower();

                dgvClientesCadastrados.Rows.Clear();

                foreach (Cliente c in listaClientes)
                {
                    if (c.nomeCliente.ToLower().Contains(busca))
                    {
                        dgvClientesCadastrados.Rows.Add(c.nomeCliente, c.Telefone, c.Pet);
                    }
                }
            }
        }

        private void btnLimparCampos_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
    }
}