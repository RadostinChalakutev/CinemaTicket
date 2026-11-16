using System;
using System.Collections.Generic;

namespace CinemaTicketSystem.Models;

public static class CinemaCalculator
{
    public static double CalculateTicketPrice(
        double basePrice,
        string zone,
        bool has3D,
        bool hasStudentDiscount)
    {
        double price = basePrice;

        switch (zone)
        {
            case "Стандартен партер":
                break;

            case "ВИП ложа":
                price += 5.00;
                break;

            case "Балкон":
                price -= 2.00;
                break;

            default:
                throw new ArgumentException(
                    "Невалидна зона в киносалона.");
        }

        if (has3D)
        {
            price += 2.00;
        }

        if (hasStudentDiscount)
        {
            price *= 0.80;
        }

        return Math.Round(
            price,
            2,
            MidpointRounding.AwayFromZero);
    }

    public static double CalculateTotalPrice(
        double pricePerTicket,
        int ticketCount)
    {
        return Math.Round(
            pricePerTicket * ticketCount,
            2,
            MidpointRounding.AwayFromZero);
    }

    public static void CalculateStatistics(
        List<TicketSale> sales,
        out int totalTickets,
        out double totalRevenue,
        out double averagePurchase)
    {
        totalTickets = 0;
        totalRevenue = 0;
        averagePurchase = 0;

        foreach (TicketSale sale in sales)
        {
            totalTickets += sale.TicketCount;
            totalRevenue += sale.TotalPrice;
        }

        if (sales.Count > 0)
        {
            averagePurchase = totalRevenue / sales.Count;
        }

        totalRevenue = Math.Round(totalRevenue, 2);

        averagePurchase = Math.Round(
            averagePurchase,
            2,
            MidpointRounding.AwayFromZero);
    }
}