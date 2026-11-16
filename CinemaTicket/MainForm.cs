
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CinemaTicketSystem.Models;

namespace CinemaTicketSystem;

public partial class MainForm : Form
{
    private const int HallCapacity = 80;

    private int availableSeats = HallCapacity;

    private readonly List<TicketSale> sales = new();

    public MainForm()
    {
        InitializeComponent();
        UpdateStatistics();
    }

    private void BtnSell_Click(object? sender, EventArgs e)
    {
        // Validate ticket count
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

        // Validate purchase limit
        if (ticketCount < 1 || ticketCount > 10)
        {
            MessageBox.Show(
                "Можете да закупите от 1 до 10 билета!",
                "Невалиден брой",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            txtTicketCount.Focus();
            return;
        }

        // Check remaining seats
        if (ticketCount > availableSeats)
        {
            MessageBox.Show(
                $"Няма достатъчно свободни места!\n\n" +
                $"Заявени билети: {ticketCount}\n" +
                $"Свободни места: {availableSeats}",
                "Недостатъчно места",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        // Validate movie selection
        if (cmbMovie.SelectedIndex < 0 ||
            cmbMovie.SelectedIndex > 2)
        {
            MessageBox.Show(
                "Моля, изберете прожекция!",
                "Липсваща прожекция",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        // Determine base price
        double basePrice = cmbMovie.SelectedIndex switch
        {
            0 => 12.00,
            1 => 14.00,
            2 => 16.00,
            _ => 0.00
        };

        // Determine zone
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

        // Calculate ticket price
        double pricePerTicket =
            CinemaCalculator.CalculateTicketPrice(
                basePrice,
                zone,
                chk3D.Checked,
                chkStudent.Checked);

        // Calculate purchase total
        double totalPrice =
            CinemaCalculator.CalculateTotalPrice(
                pricePerTicket,
                ticketCount);

        // Create sale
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

        // Store sale and update seats
        sales.Add(sale);
        availableSeats -= ticketCount;

        // Display sale in ListBox
        lstSales.Items.Add(sale);
        lstSales.SelectedIndex = lstSales.Items.Count - 1;

        // Update statistics
        UpdateStatistics();

        // Show confirmation
        MessageBox.Show(
            $"Продажбата е успешна!\n\n" +
            $"Прожекция: {sale.Movie}\n" +
            $"Зона: {sale.Zone}\n" +
            $"Брой билети: {sale.TicketCount}\n" +
            $"Цена на билет: {sale.PricePerTicket:F2} лв.\n" +
            $"Обща сума: {sale.TotalPrice:F2} лв.\n\n" +
            $"Оставащи места: {availableSeats}",
            "Успешна продажба",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        // Prepare next sale
        txtTicketCount.Text = "1";
        txtTicketCount.Focus();

        // Disable sales when hall is full
        if (availableSeats == 0)
        {
            btnSell.Enabled = false;
            btnSell.Text = "НЯМА СВОБОДНИ МЕСТА";

            MessageBox.Show(
                "Всички 80 места са продадени!",
                "Залата е запълнена",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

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
