using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NovaHarvest.Web.Pages;

public class TicketModel : PageModel
{
    public string? ReservationCode { get; private set; }
    public string? Product { get; private set; }
    public int Kilos { get; private set; }
    public string? PickupLocation { get; private set; }
    public DateTime GeneratedAt { get; private set; }
    public void OnGet()
    {
        ReservationCode = "RES-0001";
        Product = "Cereza Picota";
        Kilos = 20;
        PickupLocation = "Cooperativa del Valle del Jerte";
        GeneratedAt = DateTime.Now;
    }
}

