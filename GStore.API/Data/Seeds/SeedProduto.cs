using GStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GStore.API.Data.Seeds;

public class SeedProduto
{
    public SeedProduto(ModelBuilder modelBuilder)
    {
        List<Produto> produtos = [
            // Produto = 1
            new() {
                Id = 1,
                CategoriaId = 1,
                Nome = "Moda da Casa",
                Descricao = @"Pizza na moda do nosso pizzaiollo!",
                ValorCusto = 20,
                ValorVenda = 39.90m,
                Qtde = 1,
                Destaque = true,
                Foto = "/img/produtos/1.png"
            },
            new() {
                Id = 2,
                CategoriaId = 1,
                Nome = "Portuguesa",
                Descricao = @"Pizza clássica!",
                ValorCusto = 20,
                ValorVenda = 39.90m,
                Qtde = 1,
                Destaque = true,
                Foto = "/img/produtos/2.png"
            },
            new() {
                Id = 3,
                CategoriaId = 2,
                Nome = "Frango com Catupiry",
                Descricao = @"Pizza de frango bem temperado e catupiry cremoso!",
                ValorCusto = 20,
                ValorVenda = 39.90m,
                Qtde = 1,
                Destaque = true,
                Foto = "/img/produtos/3.png"
            },
            new() {
                Id = 4,
                CategoriaId = 2,
                Nome = "Baiana",
                Descricao = @"Pizza clássica e bem apimentada!",
                ValorCusto = 20,
                ValorVenda = 39.90m,
                Qtde = 1,
                Destaque = true,
                Foto = "/img/produtos/4.png"
            },
            new() {
                Id = 5,
                CategoriaId = 3,
                Nome = "Rúcula",
                Descricao = @"Pizza com sabor diferente!",
                ValorCusto = 20,
                ValorVenda = 39.90m,
                Qtde = 1,
                Destaque = true,
                Foto = "/img/produtos/5.png"
            },
            new() {
                Id = 6,
                CategoriaId = 3,
                Nome = "Carijó",
                Descricao = @"Um sabor galinhástico completo!",
                ValorCusto = 20,
                ValorVenda = 39.90m,
                Qtde = 1,
                Destaque = true,
                Foto = "/img/produtos/6.png"
            },
            new() {
                Id = 7,
                CategoriaId = 4,
                Nome = "Brigadiro com Morango",
                Descricao = @"Pizza docinha com sabor do verdadeiro morango!",
                ValorCusto = 20,
                ValorVenda = 39.90m,
                Qtde = 1,
                Destaque = true,
                Foto = "/img/produtos/7.png"
            },
            new() {
                Id = 8,
                CategoriaId = 4,
                Nome = "Banana Nevada",
                Descricao = @"A verdadeira banana nevada!",
                ValorCusto = 20,
                ValorVenda = 39.90m,
                Qtde = 1,
                Destaque = true,
                Foto = "/img/produtos/8.png"
            },

        ];
        modelBuilder.Entity<Produto>().HasData(produtos);
    }
}
