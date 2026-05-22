using GStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GStore.API.Data.Seeds;

public class SeedCategoria
{
    public SeedCategoria(ModelBuilder modelBuilder)
    {
        List<Categoria> categorias = [
            new() { Id = 1, Nome = "Todas" },
            new() { Id = 2, Nome = "Clássicas" },
            new() { Id = 3, Nome = "Especiais" },
            new() { Id = 4, Nome = "Doces" },
          
        ];
        modelBuilder.Entity<Categoria>().HasData(categorias);
    }
}
    
