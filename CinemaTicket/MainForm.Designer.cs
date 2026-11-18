
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CinemaTicket;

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
        // Color palette
        Color background = Color.FromArgb(18, 20, 30);
        Color panelBg = Color.FromArgb(30, 34, 48);
        Color inputBg = Color.FromArgb(45, 49, 65);
        Color accent = Color.FromArgb(110, 92, 245);
        Color textColor = Color.FromArgb(240, 242, 250);

        SuspendLayout();

        // Main form
        Text = "CinemaTicket | Име Фамилия | ФН: 000000";
        ClientSize = new Size(1080, 730);
        MinimumSize = new Size(950, 720);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = background;
        ForeColor = textColor;
        Font = new Font("Segoe UI", 10);
        AutoScroll = true;
        AutoScaleMode = AutoScaleMode.Font;

        // Header
        Label lblTitle = new Label
        {
            Text = "CINEMA TICKET SYSTEM",
            Location = new Point(30, 20),
            Size = new Size(700, 48),
            Font = new Font(
                "Segoe UI", 24, FontStyle.Bold),
            ForeColor = Color.White
        };

        Label lblSubtitle = new Label
        {
            Text = "Система за продажба на билети",
            Location = new Point(32, 75),
            Size = new Size(600, 30),
            ForeColor = Color.LightGray
        };

        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);

        // Main ticket panel
        Panel ticketPanel = new Panel
        {
            Location = new Point(30, 120),
            Size = new Size(490, 565),
            BackColor = panelBg
        };

        Controls.Add(ticketPanel);

        Label lblNewSale = new Label
        {
            Text = "НОВА ПРОДАЖБА",
            Location = new Point(25, 20),
            Size = new Size(430, 38),
            Font = new Font(
                "Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.White
        };

        ticketPanel.Controls.Add(lblNewSale);

        // Movie selection
        Label lblMovie = new Label
        {
            Text = "Изберете филмова прожекция:",
            Location = new Point(25, 75),
            Size = new Size(400, 28),
            ForeColor = textColor
        };

        ticketPanel.Controls.Add(lblMovie);

        cmbMovie = new ComboBox
        {
            Location = new Point(25, 110),
            Size = new Size(440, 35),
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = inputBg,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            TabIndex = 0
        };

        cmbMovie.Items.AddRange(new object[]
        {
            "Филм 1 - 12 лв.",
            "Филм 2 - 14 лв.",
            "Филм 3 - 16 лв."
        });

        cmbMovie.SelectedIndex = 0;
        ticketPanel.Controls.Add(cmbMovie);

        // Zone label
        Label lblZone = new Label
        {
            Text = "Изберете зона в залата:",
            Location = new Point(25, 155),
            Size = new Size(400, 28),
            ForeColor = textColor
        };

        ticketPanel.Controls.Add(lblZone);

        // Radio buttons
        rbStandard = new RadioButton
        {
            Text = "Стандартен партер (базова цена)",
            Location = new Point(25, 190),
            Size = new Size(400, 28),
            Checked = true,
            ForeColor = textColor,
            TabIndex = 1
        };

        rbVip = new RadioButton
        {
            Text = "ВИП ложа (+5 лв. на билет)",
            Location = new Point(25, 225),
            Size = new Size(400, 28),
            ForeColor = textColor,
            TabIndex = 2
        };

        rbBalcony = new RadioButton
        {
            Text = "Балкон (-2 лв. на билет)",
            Location = new Point(25, 260),
            Size = new Size(400, 28),
            ForeColor = textColor,
            TabIndex = 3
        };

        ticketPanel.Controls.Add(rbStandard);
        ticketPanel.Controls.Add(rbVip);
        ticketPanel.Controls.Add(rbBalcony);

        // Ticket count
        Label lblCount = new Label
        {
            Text = "Брой билети (от 1 до 10):",
            Location = new Point(25, 305),
            Size = new Size(400, 28),
            ForeColor = textColor
        };

        ticketPanel.Controls.Add(lblCount);

        txtTicketCount = new TextBox
        {
            Location = new Point(25, 340),
            Size = new Size(440, 35),
            Text = "1",
            BackColor = inputBg,
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            TabIndex = 4
        };

        ticketPanel.Controls.Add(txtTicketCount);

        // Checkboxes
        chk3D = new CheckBox
        {
            Text = "Очила за 3D (+2 лв. на билет)",
            Location = new Point(25, 385),
            Size = new Size(430, 30),
            ForeColor = textColor,
            TabIndex = 5
        };

        chkStudent = new CheckBox
        {
            Text = "Ученическа/студентска карта (-20%)",
            Location = new Point(25, 420),
            Size = new Size(435, 30),
            ForeColor = textColor,
            TabIndex = 6
        };

        ticketPanel.Controls.Add(chk3D);
        ticketPanel.Controls.Add(chkStudent);

        // Sell button
        btnSell = new Button
        {
            Text = "ПРОДАЙ БИЛЕТИ",
            Location = new Point(25, 475),
            Size = new Size(440, 50),
            BackColor = accent,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font(
                "Segoe UI", 12, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TabIndex = 7
        };

        btnSell.FlatAppearance.BorderSize = 0;
        btnSell.Click += BtnSell_Click;

        ticketPanel.Controls.Add(btnSell);

        // Statistics panel
        Panel statsPanel = new Panel
        {
            Location = new Point(540, 120),
            Size = new Size(510, 235),
            BackColor = panelBg
        };

        Controls.Add(statsPanel);

        Label lblStatsTitle = new Label
        {
            Text = "СТАТИСТИКА",
            Location = new Point(25, 18),
            Size = new Size(455, 35),
            Font = new Font(
                "Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.White
        };

        statsPanel.Controls.Add(lblStatsTitle);

        lblAvailableSeats = CreateStatLabel(65);
        lblSoldTickets = CreateStatLabel(105);
        lblRevenue = CreateStatLabel(145);
        lblAverage = CreateStatLabel(185);

        statsPanel.Controls.Add(lblAvailableSeats);
        statsPanel.Controls.Add(lblSoldTickets);
        statsPanel.Controls.Add(lblRevenue);
        statsPanel.Controls.Add(lblAverage);

        // Sales history panel
        Panel historyPanel = new Panel
        {
            Location = new Point(540, 375),
            Size = new Size(510, 310),
            BackColor = panelBg
        };

        Controls.Add(historyPanel);

        Label lblHistoryTitle = new Label
        {
            Text = "ИСТОРИЯ НА ПРОДАЖБИТЕ",
            Location = new Point(25, 20),
            Size = new Size(465, 38),
            Font = new Font(
                "Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.White
        };

        historyPanel.Controls.Add(lblHistoryTitle);

        lstSales = new ListBox
        {
            Location = new Point(20, 70),
            Size = new Size(470, 215),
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

    private static Label CreateStatLabel(int y)
    {
        return new Label
        {
            Location = new Point(25, y),
            Size = new Size(460, 32),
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
