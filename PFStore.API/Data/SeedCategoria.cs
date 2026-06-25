using Microsoft.EntityFrameworkCore;
using PFStore.API.Models;

namespace PFStore.API.Data.Seeds;

public class SeedCategoria
{
    public SeedCategoria(ModelBuilder builder)
    {
        builder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nome = "Todas" },
            new Categoria { Id = 2, Nome = "Tradicionais" },
            new Categoria { Id = 3, Nome = "Especiais" },
            new Categoria { Id = 4, Nome = "Doces" },
            new Categoria { Id = 5, Nome = "Bebidas" }
        );
    }
}