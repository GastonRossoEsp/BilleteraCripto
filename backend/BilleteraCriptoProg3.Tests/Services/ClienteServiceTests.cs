using BilleteraCriptoProg3.DTOs;
using BilleteraCriptoProg3.Entities;
using BilleteraCriptoProg3.Services;
using BilleteraCriptoProg3.Tests.Helpers;
using Microsoft.Extensions.Http;
using Moq;
using Xunit;

namespace BilleteraCriptoProg3.Tests.Services
{
    public class ClienteServiceTests
    {
        private static ClienteService CrearServicio(BilleteraCriptoProg3.Data.AppDbContext context)
        {
            var httpFactory = Mock.Of<IHttpClientFactory>();
            var criptoYaService = new CriptoYaService(httpFactory);
            return new ClienteService(context, criptoYaService);
        }

        private static ClienteDTO CrearClienteDTO(string nombre = "Gaston Rosso", string email = "gaston@gmail.com", decimal saldo = 0)
        {
            return new ClienteDTO
            {
                Nombre = nombre,
                Email = email,
                Saldo = saldo
            };
        }

        [Fact]
        public async Task CrearCliente_DatosValidos_CrearClienteCorrectamente()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            var dto = CrearClienteDTO(" Gaston Rosso ", " GASTON@GMAIL.COM ", 5000);
            var resultado = await service.CreateClienteAsync(dto);

            Assert.NotEqual(0, resultado.Id);
            Assert.Equal("Gaston Rosso", resultado.Nombre);
            Assert.Equal("gaston@gmail.com", resultado.Email);
            Assert.Equal(0, resultado.Saldo);
            Assert.Single(context.Clientes);
        }

        [Fact]
        public async Task CrearCliente_EmailInvalido_LanzaExcepcion()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            var dto = CrearClienteDTO(email: "correo-invalido");

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.CreateClienteAsync(dto));

            Assert.Empty(context.Clientes);
        }

        [Fact]
        public async Task CrearCliente_EmailDuplicado_LanzaExcepcion()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            context.Clientes.Add(new Cliente
            {
                Nombre = "Gaston",
                Email = "gaston@gmail.com",
                Saldo = 0
            });

            await context.SaveChangesAsync();

            var dto = CrearClienteDTO(email: "GASTON@GMAIL.COM");

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.CreateClienteAsync(dto));

            Assert.Single(context.Clientes);
        }

        [Fact]
        public async Task ObtenerCliente_ClienteInexistente_RetornaNull()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            var resultado = await service.GetClienteByIdAsync(100);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task ActualizarCliente_DatosValidos_ActualizaCorrectamente()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            var cliente = new Cliente
            {
                Nombre = "Gaston",
                Email = "gaston@gmail.com",
                Saldo = 5000
            };

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            var dto = CrearClienteDTO("Pedro", "pedro@gmail.com");

            var resultado = await service.UpdateClienteAsync(cliente.Id, dto);

            Assert.NotNull(resultado);
            Assert.Equal("Pedro", resultado.Nombre);
            Assert.Equal("pedro@gmail.com", resultado.Email);
            Assert.Equal(5000, resultado.Saldo);
        }

        [Fact]
        public async Task EliminarCliente_ClienteExistente_EliminaCorrectamente()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            var cliente = new Cliente
            {
                Nombre = "Gaston",
                Email = "gaston@gmail.com",
                Saldo = 1000
            };

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            var resultado = await service.DeleteClienteAsync(cliente.Id);

            Assert.True(resultado);
            Assert.Empty(context.Clientes);
        }

        [Fact]
        public async Task EliminarCliente_ClienteInexistente_RetornaFalse()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            var resultado = await service.DeleteClienteAsync(100);

            Assert.False(resultado);
        }

        [Fact]
        public async Task CargarSaldo_MontoValido_AumentaSaldo()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            var cliente = new Cliente
            {
                Nombre = "Gaston",
                Email = "gaston@gmail.com",
                Saldo = 1000
            };

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            var resultado = await service.CargarSaldoAsync(cliente.Id, 500);

            Assert.Equal(1500, resultado.Saldo);
        }

        [Fact]
        public async Task CargarSaldo_MontoCero_LanzaExcepcion()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            var cliente = new Cliente
            {
                Nombre = "Gaston",
                Email = "gaston@gmail.com",
                Saldo = 1000
            };

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.CargarSaldoAsync(cliente.Id, 0));

            Assert.Equal(1000, cliente.Saldo);
        }

        [Fact]
        public async Task CargarSaldo_ClienteInexistente_LanzaExcepcion()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => service.CargarSaldoAsync(100, 500));
        }
    }
}
