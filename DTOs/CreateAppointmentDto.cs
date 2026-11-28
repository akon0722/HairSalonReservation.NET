namespace HairSalonReservation.DTOs;

public class CreateAppointmentDto
{
    public string ClientName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public decimal Price { get; set; }
}