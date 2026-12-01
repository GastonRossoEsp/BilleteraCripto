using BilleteraCriptoProg3.Data;
using BilleteraCriptoProg3.DTOs;
using BilleteraCriptoProg3.Entities;
using BilleteraCriptoProg3.Services;
using BilleteraCriptoProg3.Tests.Helpers;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using Xunit;

namespace BilleteraCriptoProg3.Tests.Services
{
    public class TransaccionServiceTests
    {
        private static TransaccionService CrearServicio(AppDbContext context, double precio = 100)
        {
            var handler = new HttpMessageHandlerFalso(precio);
            var httpClient = new HttpClient(handler);

            var factory = new Mock<IHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);

            var logger = Mock.Of<ILogger<TransaccionService>>();

            return new TransaccionService(context, factory.Object, logger);
        }

        private static Cliente CrearCliente(decimal saldo = 1000)
        {
            return new Cliente
            {
                Nombre = "Gaston Rosso",
                Email = "gaston@gmail.com",
                Saldo = saldo
            };
        }

        private static TransaccionRequestDTO CrearRequest (int clienteId, string metodo = "purchase", string codigo = "btc", double cantidad = 2)
        {
            return new TransaccionRequestDTO
            {
                ClienteId = clienteId,
                CodigoCripto = codigo,
                Metodo = metodo,
                CantCripto = cantidad,
                Datetime = DateTime.UtcNow
            };
        }

        // Simula una respuesta de CriptoYa con un precio fijo.
        private class HttpMessageHandlerFalso : HttpMessageHandler
        {
            private readonly double _precio;

            public HttpMessageHandlerFalso(double precio)
            {
                _precio = precio;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var json = $@"{{
                    ""exchangeTest"": {{
                        ""ask"": {_precio},
                        ""totalAsk"": {_precio},
                        ""bid"": {_precio},
                        ""totalBid"": {_precio}
                    }}
                }}";

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                };

                return Task.FromResult(response);
            }
        }

        [Fact]
        public async Task CrearCompra_SaldoSuficiente_RegistraCompraYDescuentaSaldo()
        {
            using var context = TestDbContextFactory.Create();
            var cliente = CrearCliente(1000);

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            var service = CrearServicio(context, 100);
            var request = CrearRequest(cliente.Id, "purchase", "btc", 2);

            var resultado = await service.CreateTransaccionAsync(request);

            Assert.Equal("btc", resultado.CodigoCripto);
            Assert.Equal("purchase", resultado.Metodo);
            Assert.Equal(2, resultado.CantCripto);
            Assert.Equal(200, resultado.Dinero);
            Assert.Equal(800, cliente.Saldo);
            Assert.Single(context.Transacciones);
        }

        [Fact]
        public async Task CrearCompra_SaldoInsuficiente_LanzaExcepcion()
        {
            using var context = TestDbContextFactory.Create();
            var cliente = CrearCliente(100);

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            var service = CrearServicio(context, 100);
            var request = CrearRequest(cliente.Id, "purchase", "btc", 2);

            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateTransaccionAsync(request));

            Assert.Equal(100, cliente.Saldo);
            Assert.Empty(context.Transacciones);
        }

        [Fact]
        public async Task CrearVenta_CriptoDisponible_RegistraVentaYAcreditaSaldo()
        {
            using var context = TestDbContextFactory.Create();
            var cliente = CrearCliente(500);

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            // El cliente tiene 5 BTC comprados.
            context.Transacciones.Add(new Transaccion
            {
                ClienteId = cliente.Id,
                CodigoCripto = "btc",
                Metodo = "purchase",
                CantCripto = 5,
                Dinero = 500,
                Datetime = DateTime.UtcNow
            });

            await context.SaveChangesAsync();

            var service = CrearServicio(context, 100);
            var request = CrearRequest(cliente.Id, "sale", "btc", 2);

            var resultado = await service.CreateTransaccionAsync(request);

            Assert.Equal("sale", resultado.Metodo);
            Assert.Equal(2, resultado.CantCripto);
            Assert.Equal(200, resultado.Dinero);
            Assert.Equal(700, cliente.Saldo);
            Assert.Equal(2, context.Transacciones.Count());
        }

        [Fact]
        public async Task CrearVenta_CriptoInsuficiente_LanzaExcepcion()
        {
            using var context = TestDbContextFactory.Create();
            var cliente = CrearCliente(500);

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            // El cliente solamente tiene 1 BTC.
            context.Transacciones.Add(new Transaccion
            {
                ClienteId = cliente.Id,
                CodigoCripto = "btc",
                Metodo = "purchase",
                CantCripto = 1,
                Dinero = 100,
                Datetime = DateTime.UtcNow
            });

            await context.SaveChangesAsync();

            var service = CrearServicio(context, 100);
            var request = CrearRequest(cliente.Id, "sale", "btc", 2);

            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateTransaccionAsync(request));

            Assert.Equal(500, cliente.Saldo);
            Assert.Single(context.Transacciones);
        }

        [Fact]
        public async Task CrearTransaccion_CantidadCero_LanzaExcepcion()
        {
            using var context = TestDbContextFactory.Create();
            var cliente = CrearCliente();

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            var service = CrearServicio(context);
            var request = CrearRequest(cliente.Id, cantidad: 0);

            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateTransaccionAsync(request));

            Assert.Empty(context.Transacciones);
        }

        [Fact]
        public async Task CrearTransaccion_ClienteInexistente_LanzaExcepcion()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            var request = CrearRequest(999);

            await Assert.ThrowsAsync<Exception>(() => service.CreateTransaccionAsync(request));

            Assert.Empty(context.Transacciones);
        }

        [Fact]
        public async Task EliminarCompra_CompraExistente_RevierteSaldoYElimina()
        {
            using var context = TestDbContextFactory.Create();
            var cliente = CrearCliente(800);

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            var compra = new Transaccion
            {
                ClienteId = cliente.Id,
                CodigoCripto = "btc",
                Metodo = "purchase",
                CantCripto = 2,
                Dinero = 200,
                Datetime = DateTime.UtcNow
            };

            context.Transacciones.Add(compra);
            await context.SaveChangesAsync();

            var service = CrearServicio(context);

            var resultado = await service.DeleteTransaccionAsync(compra.Id);

            Assert.True(resultado);
            Assert.Equal(1000, cliente.Saldo);
            Assert.Empty(context.Transacciones);
        }

        [Fact]
        public async Task EliminarTransaccion_IdInexistente_RetornaFalse()
        {
            using var context = TestDbContextFactory.Create();
            var service = CrearServicio(context);

            var resultado = await service.DeleteTransaccionAsync(999);

            Assert.False(resultado);
        }

        [Fact]
        public async Task ActualizarCompra_CambiaCantidadYActualizaSaldo()
        {
            using var context = TestDbContextFactory.Create();
            var cliente = CrearCliente(800);

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            var compra = new Transaccion
            {
                ClienteId = cliente.Id,
                CodigoCripto = "btc",
                Metodo = "purchase",
                CantCripto = 2,
                Dinero = 200,
                Datetime = DateTime.UtcNow
            };

            context.Transacciones.Add(compra);
            await context.SaveChangesAsync();

            var service = CrearServicio(context);

            var dto = new UpdateTransaccionDto
            {
                CodigoCripto = "btc",
                Metodo = "purchase",
                CantCripto = 4,
                Datetime = DateTime.UtcNow
            };

            var resultado = await service.UpdateTransaccionAsync(compra.Id, dto);

            Assert.True(resultado);
            Assert.Equal(600, cliente.Saldo);
            Assert.Equal(4, compra.CantCripto);
            // El importe histórico no se modifica al editar.
            Assert.Equal(200, compra.Dinero);
        }
    }
}
