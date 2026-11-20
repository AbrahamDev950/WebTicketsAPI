using AtiendiTicketsAPI.Controllers;
using AtiendiTicketsAPI.Datos;
using AtiendiTicketsAPI.Entidades;
using AtiendiTicketsAPI.Enum;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AtiendiTicketsTests.Controllers;

/// <summary>
/// Clase de pruebas unitarias para el controlador TicketController.
/// </summary>
[TestClass]
public class TicketControllerTests
{
    private ApplicationDbContext _context = null!;
    private TicketController _controller = null!;

    /// <summary>
    /// Inicializa el contexto de la base de datos en memoria y el controlador antes de cada prueba.
    /// </summary>
    [TestInitialize]
    public void Setup()
    {
        // Cada prueba obtiene su propia BD en memoria aislada
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _controller = new TicketController(_context);
    }

    /// <summary>
    /// Limpia los recursos utilizados por el contexto de la base de datos después de cada prueba.
    /// </summary>
    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
    }

    /// <summary>
    /// Prueba unitaria para el método GetTickets.
    /// </summary>
    [TestMethod]
    public async Task GetTickets_DeberiaRetornarOkConTicketsOrdenadosPorFechaAntiguedad()
    {
        // Arrange
        var ticketMasNuevo = new Ticket
        {
            Cliente = "Ana López",
            Asunto = "Error de login",
            Descripcion = "No puede iniciar sesión",
            Prioridad = Prioridad.Alta,
            Estado = Estado.Abierto,
            FechaCreacion = DateTime.UtcNow
        };

        var ticketMasAntiguo = new Ticket
        {
            Cliente = "Carlos Ruiz",
            Asunto = "Solicitud de acceso",
            Descripcion = "Necesita permiso al módulo",
            Prioridad = Prioridad.Media,
            Estado = Estado.Abierto,
            FechaCreacion = DateTime.UtcNow.AddHours(-2)
        };

        await _context.Tickets.AddRangeAsync(ticketMasNuevo, ticketMasAntiguo);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _controller.GetTickets();

        // Assert
        var okResult = resultado as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(StatusCodes.Status200OK, okResult.StatusCode);

        var tickets = okResult.Value as IEnumerable<Ticket>;
        Assert.IsNotNull(tickets);

        var listaTickets = tickets.ToList();
        Assert.AreEqual(2, listaTickets.Count);
        Assert.AreEqual("Carlos Ruiz", listaTickets[0].Cliente); // Más antiguo primero
        Assert.AreEqual("Ana López", listaTickets[1].Cliente);
    }

    /// <summary>
    /// Prueba unitaria para el método GetTicketById.
    /// </summary>
    [TestMethod]
    public async Task GetTicketById_CuandoNoExiste_DeberiaRetornarNotFound()
    {
        // Arrange
        var idInexistente = Guid.NewGuid();

        // Act
        var resultado = await _controller.GetTicketById(idInexistente);

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(NotFoundResult));
    }

    /// <summary>
    /// Prueba unitaria para el método CreateTicket con datos validos.
    /// </summary>
    [TestMethod]
    [DataRow("Juan Pérez", "Problema con la app", "La aplicación se cierra sola", Prioridad.Alta, Estado.Abierto)]
    [DataRow("Laura Martínez", "Solicitud de información", "Necesito detalles del producto", Prioridad.Media, Estado.Abierto)]
    [DataRow("Pedro Sánchez", "Error en el sistema", "No puedo acceder a mi cuenta", Prioridad.Critica, Estado.Abierto)]
    public async Task CreateTicket_ConDatosValidos_DeberiaRetornarCreatedAtAction(string cliente, string asunto, string descripcion, Prioridad prioridad, Estado estado)
    {
        // Arrange
        var nuevoTicket = new Ticket
        {
            Cliente = cliente,
            Asunto = asunto,
            Descripcion = descripcion,
            Prioridad = prioridad,
            Estado = estado
        };

        // Act
        var resultado = await _controller.CreateTicket(nuevoTicket);

        // Assert
        var createdResult = resultado as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
        Assert.AreEqual(StatusCodes.Status201Created, createdResult.StatusCode);
        Assert.AreEqual(nameof(TicketController.GetTicketById), createdResult.ActionName);

        var ticketCreado = createdResult.Value as Ticket;
        Assert.IsNotNull(ticketCreado);
        Assert.AreEqual(cliente, ticketCreado.Cliente);
        Assert.AreEqual(asunto, ticketCreado.Asunto);
        Assert.AreEqual(descripcion, ticketCreado.Descripcion);
        Assert.AreEqual(prioridad, ticketCreado.Prioridad);
        Assert.AreEqual(estado, ticketCreado.Estado);
        
        // Cotejamos que el ticket se haya guardado en la base de datos
        Assert.AreEqual(1, await _context.Tickets.CountAsync());
        Assert.AreEqual(ticketCreado.Id, (await _context.Tickets.FirstAsync()).Id);
    }
    
    
    /// <summary>
    /// Prueba unitaria para el método CreateTicket con datos invalidos.
    /// </summary>
    [TestMethod]
    [DataRow(" ", "Problema con la app", "La aplicación se cierra sola", Prioridad.Alta, Estado.Abierto)]
    [DataRow("Laura Martínez", "    ", "Necesito detalles del producto", Prioridad.Media, Estado.Abierto)]
    [DataRow("Pedro Sánchez", "Error en el sistema", "     ", Prioridad.Critica, Estado.Abierto)]
    [DataRow("Juan Pérez", "Problema con la app", "La aplicación se cierra sola", Prioridad.Critica, Estado.Resuelto)]
    public async Task CreateTicket_ConDatosInvalidos_DeberiaRetornarBadRequest(string cliente, string asunto, string descripcion, Prioridad prioridad, Estado estado)
    {
        // Arrange
        var ticketInvalido = new Ticket
        {
            Cliente = cliente,
            Asunto = asunto,
            Descripcion = descripcion,
            Prioridad = prioridad,
            Estado = estado
        };
        
        
        // Act
        var resultado = await _controller.CreateTicket(ticketInvalido);

        // Assert
        var badRequestResult = resultado as BadRequestObjectResult;
        Assert.IsNotNull(badRequestResult);
        Assert.AreEqual(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);
        Assert.AreEqual(0, await _context.Tickets.CountAsync());
    }
}