using Microsoft.AspNetCore.Mvc;
using HairSalonReservation.Models;
using HairSalonReservation.DTOs;

namespace HairSalonReservation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    // Uproszczony magazyn danych działający w pamięci aplikacji
    private static List<Appointment> _appointments = new List<Appointment>
    {
        new Appointment { Id = 1, ClientName = "Anna Nowak", ServiceName = "Strzyżenie damskie", StartTime = new DateTime(2026, 12, 5, 10, 0, 0), Price = 120, StylistId = 1 },
        new Appointment { Id = 2, ClientName = "Jan Kowalski", ServiceName = "Strzyżenie męskie", StartTime = new DateTime(2026, 12, 5, 11, 30, 0), Price = 70, StylistId = 1 },
        new Appointment { Id = 3, ClientName = "Ewa Wiśniewska", ServiceName = "Koloryzacja", StartTime = new DateTime(2026, 12, 6, 9, 0, 0), Price = 250, StylistId = 2 }
    };

    // GET: api/appointments (pobierz wszystkie wizyty jako DTO)
    [HttpGet]
    public ActionResult<IEnumerable<AppointmentDto>> GetAll()
    {
        var dtos = _appointments.Select(MapToDto);
        return Ok(dtos);
    }

    // GET: api/appointments/{id} (pobierz jedną wizytę po ID)
    [HttpGet("{id:int}")]
    public ActionResult<AppointmentDto> GetById(int id)
    {
        var appointment = _appointments.FirstOrDefault(a => a.Id == id);
        if (appointment == null) return NotFound("Nie znaleziono takiej wizyty.");

        return Ok(MapToDto(appointment));
    }

    // POST: api/appointments (dodaj nową wizytę do listy)
    [HttpPost]
    public ActionResult<AppointmentDto> Create(CreateAppointmentDto dto)
    {
        // Generowanie nowego ID na podstawie najwyższego obecnego w liście
        var newId = _appointments.Any() ? _appointments.Max(a => a.Id) + 1 : 1;

        var newAppointment = new Appointment
        {
            Id = newId,
            ClientName = dto.ClientName,
            ServiceName = dto.ServiceName,
            StartTime = dto.StartTime,
            Price = dto.Price,
            StylistId = 1 // Przypisujemy testowo stałego fryzjera
        };

        _appointments.Add(newAppointment);

        return CreatedAtAction(nameof(GetById), new { id = newId }, MapToDto(newAppointment));
    }

    // specjalna metoda do mapowania modelu na DTO 
    private static AppointmentDto MapToDto(Appointment a)
    {
        return new AppointmentDto
        {
            Id = a.Id,
            ClientName = a.ClientName,
            ServiceName = a.ServiceName,
            StartTime = a.StartTime,
            Price = a.Price
        };
    }
}