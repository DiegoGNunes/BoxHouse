using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoxHouse
{
    internal class Produto
    {
        public string nomeProduto { get; set; }
        public decimal Preco { get; set; }

        // Esse é o construtor.
        public Produto(string nome, decimal preco)
        {
            //Aqui eu pego o valor do formulário, o parâmetro nome minúsculo, e guardo ele no Nome maiúsculo.
            nomeProduto = nome;

            //Aqui eu pego o valor do formulário, o parâmetro preco minúsculo, e guardo ele no Preco maiúsculo.
            Preco = preco;
        }

        // Quando eu colocava o objeto dentro do combobox o Windows Forms transformava ele em texto, e ficava mostrando na tela em vez do item, foi a solução que eu achei.
        public override string ToString()
        {
            //Aqui é para mostrar o nome do produto para o usuário.
            return nomeProduto;
        }
    }

}

