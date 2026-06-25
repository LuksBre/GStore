using Microsoft.EntityFrameworkCore;
using PFStore.API.Models;

namespace PFStore.API.Data.Seeds;

public class SeedProduto
{
    public SeedProduto(ModelBuilder builder)
    {
        builder.Entity<Produto>().HasData(

            new Produto
            {
                Id = 1,
                CategoriaId = 2,
                Nome = "Calabresa",
                Descricao = "Molho de tomate, mussarela, calabresa e cebola.",
                QuantIdade = 50,
                ValorCusto = 20.00M,
                ValorVenda = 49.90M,
                Destaque = true,
                Foto = "/img/produtos/calabresa.jpg"
            },

            new Produto
            {
                Id = 2,
                CategoriaId = 2,
                Nome = "Mussarela",
                Descricao = "Molho de tomate, mussarela e orégano.",
                QuantIdade = 50,
                ValorCusto = 18.00M,
                ValorVenda = 45.90M,
                Destaque = true,
                Foto = "/img/produtos/mussarela.jpg"
            },

            new Produto
            {
                Id = 3,
                CategoriaId = 2,
                Nome = "Portuguesa",
                Descricao = "Presunto, ovos, cebola, ervilha e mussarela.",
                QuantIdade = 50,
                ValorCusto = 22.00M,
                ValorVenda = 54.90M,
                Destaque = true,
                Foto = "/img/produtos/portuguesa.jpg"
            },

            new Produto
            {
                Id = 4,
                CategoriaId = 3,
                Nome = "Frango com Catupiry",
                Descricao = "Frango desfiado, catupiry e mussarela.",
                QuantIdade = 50,
                ValorCusto = 25.00M,
                ValorVenda = 59.90M,
                Destaque = true,
                Foto = "/img/produtos/frango-catupiry.jpg"
            },

            new Produto
            {
                Id = 5,
                CategoriaId = 3,
                Nome = "Quatro Queijos",
                Descricao = "Mussarela, parmesão, provolone e catupiry.",
                QuantIdade = 50,
                ValorCusto = 26.00M,
                ValorVenda = 62.90M,
                Destaque = true,
                Foto = "/img/produtos/quatro-queijos.jpg"
            },

            new Produto
            {
                Id = 6,
                CategoriaId = 3,
                Nome = "Moda da Casa",
                Descricao = "Receita especial da pizzaria.",
                QuantIdade = 50,
                ValorCusto = 28.00M,
                ValorVenda = 69.90M,
                Destaque = true,
                Foto = "/img/produtos/moda-casa.jpg"
            },

            new Produto
            {
                Id = 7,
                CategoriaId = 4,
                Nome = "Chocolate",
                Descricao = "Chocolate ao leite e granulado.",
                QuantIdade = 50,
                ValorCusto = 18.00M,
                ValorVenda = 44.90M,
                Destaque = true,
                Foto = "/img/produtos/chocolate.jpg"
            },

            new Produto
            {
                Id = 8,
                CategoriaId = 4,
                Nome = "Banana com Canela",
                Descricao = "Banana, açúcar e canela.",
                QuantIdade = 50,
                ValorCusto = 17.00M,
                ValorVenda = 42.90M,
                Destaque = false,
                Foto = "/img/produtos/banana-canela.jpg"
            },

            new Produto
            {
                Id = 9,
                CategoriaId = 5,
                Nome = "Coca-Cola 2L",
                Descricao = "Refrigerante Coca-Cola 2 litros.",
                QuantIdade = 100,
                ValorCusto = 8.00M,
                ValorVenda = 14.90M,
                Destaque = false,
                Foto = "/img/produtos/coca-2l.jpg"
            },

            new Produto
            {
                Id = 10,
                CategoriaId = 5,
                Nome = "Guaraná 2L",
                Descricao = "Refrigerante Guaraná 2 litros.",
                QuantIdade = 100,
                ValorCusto = 7.00M,
                ValorVenda = 12.90M,
                Destaque = false,
                Foto = "/img/produtos/guarana-2l.jpg"
            }

        );
    }
}