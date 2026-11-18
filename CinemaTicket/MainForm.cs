
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CinemaTicket.Models;

namespace CinemaTicket;

public partial class MainForm : Form
{
    // Initial cinema capacity
    private const int HallCapacity = 80;

    // Available seats
    private int availableSeats = HallCapacity;

    // Sales history
    private readonly List<TicketSale> sales = new();

    public MainForm()
    {
        InitializeComponent();
        UpdateStatistics();
    }

    // Sell tickets button event
    private void BtnSell_Click(
        object? sender,
        EventArgs e)
    {
        // 1. Validate ticket count
        if (!int.TryParse(
                txtTicketCount.Text.Trim(),
                out int ticketCount))
        {
            MessageBox.Show(
                "Моля, въведете валиден цял брой билети!",
                "Невалидни данни",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            txtTicketCount.Focus();
            return;
        }

        // 2. Validate ticket limit
        if (ticketCount < 1 || ticketCount > 10)
        {
            MessageBox.Show(
                "В една покупка можете да закупите " +
                "от 1 до 10 билета!",
                "Невалиден брой",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            txtTicketCount.Focus();
            return;
        }

        // 3. Check available seats
        if (ticketCount > availableSeats)
        {
            MessageBox.Show(
                "Няма достатъчно свободни места!\n\n" +
                $"Заявени билети: {ticketCount}\n" +
                $"Свободни места: {availableSeats}",
                "Недостатъчно места",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        // 4. Validate selected movie
        if (cmbMovie.SelectedIndex < 0 ||
            cmbMovie.SelectedIndex > 2)
        {
            MessageBox.Show(
                "Моля, изберете филмова прожекция!",
                "Липсваща прожекция",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        // 5. Determine base ticket price
        double basePrice = cmbMovie.SelectedIndex switch
        {
            0 => 12.00,
            1 => 14.00,
            2 => 16.00,
            _ => 0.00
        };

        // 6. Determine selected zone
        string zone;

        if (rbVip.Checked)
        {
            zone = "ВИП ложа";
        }
        else if (rbBalcony.Checked)
        {
            zone = "Балкон";
        }
        else
        {
            zone = "Стандартен партер";
        }

        // 7. Calculate price per ticket
        double pricePerTicket =
            CinemaCalculator.CalculateTicketPrice(
                basePrice,
                zone,
                chk3D.Checked,
                chkStudent.Checked);

        // 8. Calculate final purchase price
        double totalPrice =
            CinemaCalculator.CalculateTotalPrice(
                pricePerTicket,
                ticketCount);

        // 9. Create sale object
        TicketSale sale = new TicketSale
        {
            Movie = cmbMovie.SelectedItem?.ToString()
                    ?? "Неизвестен филм",

            Zone = zone,

            TicketCount = ticketCount,

            BasePrice = basePrice,

            Has3DGlasses = chk3D.Checked,

            HasStudentDiscount = chkStudent.Checked,

            PricePerTicket = pricePerTicket,

            TotalPrice = totalPrice,

            SaleDate = DateTime.Now
        };

        // 10. Save sale in the collection
        sales.Add(sale);

        // 11. Reduce available seats
        availableSeats -= ticketCount;

        // 12. Add sale to ListBox
        lstSales.Items.Add(sale);

        lstSales.SelectedIndex =
            lstSales.Items.Count - 1;

        // 13. Update statistics
        UpdateStatistics();

        // 14. Show purchase confirmation
        MessageBox.Show(
            "Продажбата е успешна!\n\n" +
            $"Прожекция: {sale.Movie}\n" +
            $"Зона: {sale.Zone}\n" +
            $"Брой билети: {sale.TicketCount}\n" +
            $"Цена на билет: {sale.PricePerTicket:F2} лв.\n" +
            $"Обща сума: {sale.TotalPrice:F2} лв.\n\n" +
            $"Оставащи места: {availableSeats}",
            "Успешна продажба",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        // 15. Reset input
        txtTicketCount.Text = "1";
        txtTicketCount.Focus();

        // 16. Check if the hall is full
        if (availableSeats == 0)
        {
            btnSell.Enabled = false;
            btnSell.Text = "НЯМА СВОБОДНИ МЕСТА";

            MessageBox.Show(
                "Всички 80 места в залата са продадени!",
                "Залата е запълнена",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    // Update cinema statistics
    private void UpdateStatistics()
    {
        CinemaCalculator.CalculateStatistics(
            sales,
            out int totalTickets,
            out double totalRevenue,
            out double averagePurchase);

        lblAvailableSeats.Text =
            $"Свободни места: {availableSeats} / {HallCapacity}";

        lblSoldTickets.Text =
            $"Продадени билети: {totalTickets}";

        lblRevenue.Text =
            $"Общ приход: {totalRevenue:F2} лв.";

        lblAverage.Text =
            $"Средна цена на покупка: {averagePurchase:F2} лв.";
    }
}
