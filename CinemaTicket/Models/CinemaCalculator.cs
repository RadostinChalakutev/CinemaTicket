
using System;
using System.Collections.Generic;

namespace CinemaTicket.Models;

public static class CinemaCalculator
{
    // Calculate the price of one ticket
    public static double CalculateTicketPrice(
        double basePrice,
        string zone,
        bool has3D,
        bool hasStudentDiscount)
    {
        if (basePrice <= 0)
        {
            throw new ArgumentException(
                "Базовата цена трябва да е положителна.");
        }

        double price = basePrice;

        // Zone adjustment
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
                    "Невалидна зона!");
        }

        // 3D glasses
        if (has3D)
        {
            price += 2.00;
        }

        // Student discount
        if (hasStudentDiscount)
        {
            price *= 0.80;
        }

        return Math.Round(
            price,
            2,
            MidpointRounding.AwayFromZero);
    }

    // Calculate total purchase price
    public static double CalculateTotalPrice(
        double pricePerTicket,
        int ticketCount)
    {
        if (ticketCount < 1 || ticketCount > 10)
        {
            throw new ArgumentException(
                "Броят билети трябва да е от 1 до 10.");
        }

        return Math.Round(
            pricePerTicket * ticketCount,
            2,
            MidpointRounding.AwayFromZero);
    }

    // Calculate statistics using a foreach loop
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

        totalRevenue = Math.Round(
            totalRevenue,
            2,
            MidpointRounding.AwayFromZero);

        if (sales.Count > 0)
        {
            averagePurchase = Math.Round(
                totalRevenue / sales.Count,
                2,
                MidpointRounding.AwayFromZero);
        }
    }
}
