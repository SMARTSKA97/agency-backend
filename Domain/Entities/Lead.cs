namespace Domain.Entities;

public class Lead
{
    public Guid Id { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string Status { get; set; } = "new lead";
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}