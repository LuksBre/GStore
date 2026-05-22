using GStore.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GStore.API.Data.Seeds;
public class SeedUsuario
{
    public SeedUsuario(ModelBuilder builder)
    {
        #region Perfis de Usuário
        List<IdentityRole> perfis = [
            new() {
                Id = "fc5e81c6-fc55-40b9-be27-a7edae147318",
                Name = "Administrador",
                NormalizedName = "ADMINISTRADOR"
            },  
            new() {
                Id = "9a4f41dc-da22-4547-932b-80caabc060fb",
                Name = "Cliente",
                NormalizedName = "CLIENTE"
            },  
        ];
        builder.Entity<IdentityRole>().HasData(perfis);
        #endregion

        #region Usuario
        List<Usuario> usuarios = [
            new() {
                Id = "e2997f27-36e0-4580-890d-0f8901b11bad",
                Email = "admin@gstore.com.br",
                NormalizedEmail = "ADMIN@GSTORE.COM.BR",
                UserName = "Admin",
                NormalizedUserName = "ADMIN",
                LockoutEnabled = true,
                EmailConfirmed = true,
                Nome = "Luiz Otávio de Andrade Sifrade",
                DataNascimento = DateTime.Parse("09/02/2009"),
                Foto = "/img/usuarios/e2997f27-36e0-4580-890d-0f8901b11bad.png"
                

            }
        ];
        builder.Entity<Usuario>().HasData(usuarios);
        #endregion

        #region Usuário Perfil
        List<IdentityUserRole<string>> userRoles = [
            new() {
                UserId = usuarios[0].Id,
                RoleId = perfis[0].Id
            }
        ];
        builder.Entity<IdentityUserRole<string>>().HasData(userRoles);
        #endregion
    }
}
