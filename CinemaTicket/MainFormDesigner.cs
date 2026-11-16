
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CinemaTicketSystem;

public partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private ComboBox cmbMovie = null!;

    private RadioButton rbStandard = null!;
    private RadioButton rbVip = null!;
    private RadioButton rbBalcony = null!;

    private TextBox txtTicketCount = null!;

    private CheckBox chk3D = null!;
    private CheckBox chkStudent = null!;

    private Button btnSell = null!;

    private Label lblAvailableSeats = null!;
    private Label lblSoldTickets = null!;
    private Label lblRevenue = null!;
    private Label lblAverage = null!;

    private ListBox lstSales = null!;

    private void InitializeComponent()
    {
        Color background = Color.FromArgb(18, 20, 30);
        Color panelBackground = Color.FromArgb(30, 34, 48);
        Color inputBackground = Color.FromArgb(45, 49, 65);
        Color accent = Color.FromArgb(110, 92, 245);
        Color textColor = Color.FromArgb(240, 242, 250);

        SuspendLayout();

        // MAIN WINDOW
        Text = "Cinema Ticket System | Име и факултетен номер";
        ClientSize = new Size(1035, 710);
        MinimumSize = new Size(1050, 750);
        StartPosition = FormStartPosition.CenterScreen;

        BackColor = background;
        ForeColor = textColor;
        Font = new Font("Segoe UI", 10);

        AutoScroll = true;

        // HEADER
        Label lblTitle = new Label
        {
            Text = "CINEMA TICKET SYSTEM",
            Location = new Point(35, 25),
            Size = new Size(650, 45),
            Font = new Font(
                "Segoe UI", 23, FontStyle.Bold),
            ForeColor = Color.White
        };

        Label lblSubtitle = new Label
        {
            Text = "Система за продажба на билети",
            Location = new Point(38, 75),
            Size = new Size(500, 30),
            ForeColor = Color.LightGray
        };

        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);

        // TICKET PANEL
        Panel ticketPanel = new Panel
        {
            Location = new Point(35, 125),
            Size = new Size(465, 540),
            BackColor = panelBackground
        };

        Controls.Add(ticketPanel);

        Label lblNewSale = new Label
        {
            Text = "НОВА ПРОДАЖБА",
            Location = new Point(25, 20),
            Size = new Size(410, 35),
            Font = new Font(
                "Segoe UI", 15, FontStyle.Bold)
        };

        ticketPanel.Controls.Add(lblNewSale);

        // MOVIE SELECTION
        Label lblMovie = new Label
        {
            Text = "Изберете прожекция:",
            Location = new Point(25, 75),
            Size = new Size(350, 30)
        };

        ticketPanel.Controls.Add(lblMovie);

        cmbMovie = new ComboBox
        {
            Location = new Point(25, 110),
            Size = new Size(410, 35),
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = inputBackground,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        cmbMovie.Items.AddRange(new object[]
        {
            "Филм 1 - 12 лв.",
            "Филм 2 - 14 лв.",
            "Филм 3 - 16 лв."
        });

        cmbMovie.SelectedIndex = 0;
        ticketPanel.Controls.Add(cmbMovie);

        // ZONE SELECTION
        Label lblZone = new Label
        {
            Text = "Зона в залата:",
            Location = new Point(25, 165),
            Size = new Size(350, 30)
        };

        ticketPanel.Controls.Add(lblZone);

        rbStandard = new RadioButton
        {
            Text = "Стандартен партер",
            Location = new Point(25, 200),
            Size = new Size(230, 30),
            Checked = true
        };

        rbVip = new RadioButton
        {
            Text = "ВИП ложа (+5 лв.)",
            Location = new Point(25, 235),
            Size = new Size(230, 30)
        };

        rbBalcony = new RadioButton
        {
            Text = "Балкон (-2 лв.)",
            Location = new Point(25, 270),
            Size = new Size(230, 30)
        };

        ticketPanel.Controls.Add(rbStandard);
        ticketPanel.Controls.Add(rbVip);
        ticketPanel.Controls.Add(rbBalcony);

        // TICKET COUNT
        Label lblCount = new Label
        {
            Text = "Брой билети (1–10):",
            Location = new Point(25, 315),
            Size = new Size(350, 30)
        };

        ticketPanel.Controls.Add(lblCount);

        txtTicketCount = new TextBox
        {
            Location = new Point(25, 350),
            Size = new Size(410, 35),
            Text = "1",
            BackColor = inputBackground,
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        ticketPanel.Controls.Add(txtTicketCount);

        // ADDITIONAL OPTIONS
        chk3D = new CheckBox
        {
            Text = "Очила за 3D (+2 лв./билет)",
            Location = new Point(25, 395),
            Size = new Size(390, 30)
        };

        chkStudent = new CheckBox
        {
            Text = "Ученическа/студентска карта (-20%)",
            Location = new Point(25, 430),
            Size = new Size(410, 30)
        };

        ticketPanel.Controls.Add(chk3D);
        ticketPanel.Controls.Add(chkStudent);

        // SELL BUTTON
        btnSell = new Button
        {
            Text = "ПРОДАЙ БИЛЕТИ",
            Location = new Point(25, 475),
            Size = new Size(410, 45),
            BackColor = accent,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font(
                "Segoe UI", 12, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        btnSell.FlatAppearance.BorderSize = 0;
        btnSell.Click += BtnSell_Click;

        ticketPanel.Controls.Add(btnSell);

        // STATISTICS PANEL
        Panel statsPanel = new Panel
        {
            Location = new Point(525, 125),
            Size = new Size(475, 240),
            BackColor = panelBackground
        };

        Controls.Add(statsPanel);

        Label lblStatsTitle = new Label
        {
            Text = "СТАТИСТИКА",
            Location = new Point(25, 20),
            Size = new Size(420, 35),
            Font = new Font(
                "Segoe UI", 15, FontStyle.Bold)
        };

        statsPanel.Controls.Add(lblStatsTitle);

        lblAvailableSeats = CreateStatLabel(70);
        lblSoldTickets = CreateStatLabel(110);
        lblRevenue = CreateStatLabel(150);
        lblAverage = CreateStatLabel(190);

        statsPanel.Controls.Add(lblAvailableSeats);
        statsPanel.Controls.Add(lblSoldTickets);
        statsPanel.Controls.Add(lblRevenue);
        statsPanel.Controls.Add(lblAverage);

        // SALES HISTORY PANEL
        Panel historyPanel = new Panel
        {
            Location = new Point(525, 385),
            Size = new Size(475, 280),
            BackColor = panelBackground
        };

        Controls.Add(historyPanel);

        Label lblHistoryTitle = new Label
        {
            Text = "ИСТОРИЯ НА ПРОДАЖБИТЕ",
            Location = new Point(25, 20),
            Size = new Size(430, 35),
            Font = new Font(
                "Segoe UI", 14, FontStyle.Bold)
        };

        historyPanel.Controls.Add(lblHistoryTitle);

        lstSales = new ListBox
        {
            Location = new Point(20, 65),
            Size = new Size(435, 195),
            BackColor = Color.FromArgb(22, 25, 35),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.None,
            Font = new Font("Consolas", 9),
            HorizontalScrollbar = true,
            IntegralHeight = false
        };

        historyPanel.Controls.Add(lstSales);

        ResumeLayout(false);
    }

    private Label CreateStatLabel(int y)
    {
        return new Label
        {
            Location = new Point(25, y),
            Size = new Size(430, 30),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10)
        };
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }
}
