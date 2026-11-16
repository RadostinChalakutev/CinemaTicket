using System;

namespace CinemaTicketSystem.Models;

public class TicketSale
{
    public string Movie { get; set; } = string.Empty;

    public string Zone { get; set; } = string.Empty;

    public int TicketCount { get; set; }

    public double BasePrice { get; set; }

    public bool Has3DGlasses { get; set; }

    public bool HasStudentDiscount { get; set; }

    public double PricePerTicket { get; set; }

    public double TotalPrice { get; set; }

    public DateTime SaleDate { get; set; } = DateTime.Now;

    public override string ToString()
    {
        return $"{SaleDate:HH:mm:ss} | " +
               $"{Movie} | " +
               $"{Zone} | " +
               $"{TicketCount} билета | " +
               $"{TotalPrice:F2} лв.";
    }
}