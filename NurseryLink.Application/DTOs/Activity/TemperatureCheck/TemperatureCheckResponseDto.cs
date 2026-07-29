namespace NurseryLink.Application.DTOs.Activity.TemperatureCheck;

public class TemperatureCheckResponseDto
{
    public int TemperatureCheckId { get; set; }
    public decimal Value { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int StudentId { get; set; }
}

