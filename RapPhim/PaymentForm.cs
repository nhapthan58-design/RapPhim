using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;
using RapPhim.UI;

namespace RapPhim
{
    public sealed class PaymentForm : Form
    {
        private readonly int _showtimeId;
        private readonly int _staffId;
        private readonly List<Ghe> _selectedSeats;
        private readonly DataGridView _ticketGrid = new();
        private readonly Label _showtimeLabel = new();
        private readonly Label _totalLabel = new();
        private readonly ComboBox _paymentMethodComboBox = new();
        private readonly Button _payButton = new();

        public PaymentForm(int showtimeId, IReadOnlyCollection<int> selectedSeatIds, int staffId)
            : this(showtimeId, DataManager.DanhSachGhe.Where(seat => selectedSeatIds.Contains(seat.MaGhe)).ToList(), staffId)
        {
        }

        public PaymentForm(int showtimeId, IReadOnlyCollection<Ghe> selectedSeats, int staffId)
        {
            _showtimeId = showtimeId;
            _staffId = staffId;
            _selectedSeats = selectedSeats.ToList();
            BuildInterface();
            ExitConfirmation.Attach(this);
            LoadPaymentDetails();
        }

        private void BuildInterface()
        {
            Text = "Ticket payment";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(760, 520);
            BackColor = Color.FromArgb(18, 18, 20);
            ForeColor = Color.FromArgb(244, 244, 245);

            var topBar = new Panel { BackColor = Color.FromArgb(225, 29, 72), Dock = DockStyle.Top, Height = 4 };
            var title = new Label
            {
                Text = "TICKET PAYMENT",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.FromArgb(244, 244, 245),
                BackColor = Color.FromArgb(24, 24, 28),
                Dock = DockStyle.Top,
                Height = 58,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _showtimeLabel.SetBounds(24, 78, 712, 52);
            _showtimeLabel.Font = new Font("Segoe UI", 10F);
            _showtimeLabel.ForeColor = Color.FromArgb(212, 212, 216);

            _ticketGrid.SetBounds(24, 142, 712, 250);
            _ticketGrid.ReadOnly = true;
            _ticketGrid.AllowUserToAddRows = false;
            _ticketGrid.AllowUserToDeleteRows = false;
            _ticketGrid.MultiSelect = false;
            _ticketGrid.RowHeadersVisible = false;
            _ticketGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _ticketGrid.BackgroundColor = Color.FromArgb(18, 18, 20);
            _ticketGrid.BorderStyle = BorderStyle.None;
            _ticketGrid.EnableHeadersVisualStyles = false;
            _ticketGrid.ColumnHeadersHeight = 38;
            _ticketGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(39, 39, 42);
            _ticketGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _ticketGrid.DefaultCellStyle.BackColor = Color.FromArgb(24, 24, 28);
            _ticketGrid.DefaultCellStyle.ForeColor = Color.FromArgb(228, 228, 231);
            _ticketGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(159, 18, 57);
            _ticketGrid.DefaultCellStyle.SelectionForeColor = Color.White;
            _ticketGrid.RowTemplate.Height = 34;

            var paymentMethodLabel = new Label
            {
                Text = "Payment method",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(161, 161, 170),
                AutoSize = true,
                Location = new Point(24, 415)
            };
            _paymentMethodComboBox.SetBounds(24, 440, 250, 32);
            _paymentMethodComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _paymentMethodComboBox.Font = new Font("Segoe UI", 10F);
            _paymentMethodComboBox.Items.AddRange(new object[] { "Cash", "Bank transfer", "Card" });
            _paymentMethodComboBox.SelectedIndex = 0;
            _paymentMethodComboBox.BackColor = Color.FromArgb(39, 39, 42);
            _paymentMethodComboBox.ForeColor = Color.White;

            _totalLabel.SetBounds(310, 432, 250, 42);
            _totalLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            _totalLabel.ForeColor = Color.FromArgb(52, 211, 153);
            _totalLabel.TextAlign = ContentAlignment.MiddleRight;

            _payButton.Text = "PAY NOW";
            _payButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _payButton.BackColor = Color.FromArgb(225, 29, 72);
            _payButton.ForeColor = Color.White;
            _payButton.FlatStyle = FlatStyle.Flat;
            _payButton.FlatAppearance.BorderSize = 0;
            _payButton.SetBounds(570, 430, 166, 44);
            _payButton.Click += OnPayButtonClick;

            Controls.AddRange(new Control[] { topBar, title, _showtimeLabel, _ticketGrid, paymentMethodLabel, _paymentMethodComboBox, _totalLabel, _payButton });
        }

        private void LoadPaymentDetails()
        {
            var showtime = DataManager.DanhSachLichChieu.FirstOrDefault(item => item.MaLichChieu == _showtimeId);
            if (showtime == null)
            {
                _showtimeLabel.Text = "Showtime not found.";
                _payButton.Enabled = false;
                return;
            }

            _showtimeLabel.Text = $"Movie: {showtime.TenPhim}    Room: {showtime.TenPhong}\nShowtime: {showtime.GioBatDau:HH:mm dd/MM/yyyy} - {showtime.GioKetThuc:HH:mm}";
            _ticketGrid.DataSource = _selectedSeats.Select(seat => new PaymentTicketRow
            {
                SeatName = seat.TenGhe,
                SeatType = GheService.DinhDangLoaiGhe(seat.LoaiGhe),
                UnitPrice = PaymentService.CalculateUnitPrice(_showtimeId, seat)
            }).ToList();

            if (_ticketGrid.Columns[nameof(PaymentTicketRow.SeatName)] != null)
                _ticketGrid.Columns[nameof(PaymentTicketRow.SeatName)]!.HeaderText = "Seat";
            if (_ticketGrid.Columns[nameof(PaymentTicketRow.SeatType)] != null)
                _ticketGrid.Columns[nameof(PaymentTicketRow.SeatType)]!.HeaderText = "Seat type";
            if (_ticketGrid.Columns[nameof(PaymentTicketRow.UnitPrice)] != null)
            {
                _ticketGrid.Columns[nameof(PaymentTicketRow.UnitPrice)]!.HeaderText = "Unit price";
                _ticketGrid.Columns[nameof(PaymentTicketRow.UnitPrice)]!.DefaultCellStyle.Format = "N0' VND'";
            }

            _totalLabel.Text = $"Total: {_selectedSeats.Sum(seat => PaymentService.CalculateUnitPrice(_showtimeId, seat)):N0} VND";
            _payButton.Enabled = _selectedSeats.Count > 0;
        }

        private void OnPayButtonClick(object? sender, EventArgs e)
        {
            var total = _ticketGrid.DataSource is List<PaymentTicketRow> rows ? rows.Sum(row => row.UnitPrice) : 0m;
            var confirmation = MessageBox.Show(
                $"Confirm payment for {_selectedSeats.Count} ticket(s), total {total:N0} VND?",
                "Confirm payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes) return;

            var result = PaymentService.ProcessPayment(
                _showtimeId,
                _staffId,
                _selectedSeats,
                _paymentMethodComboBox.SelectedItem?.ToString() ?? string.Empty);
            if (!result.Succeeded || result.Transaction == null)
            {
                MessageBox.Show(result.Message, "Payment failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var showtime = DataManager.DanhSachLichChieu.First(item => item.MaLichChieu == _showtimeId);
            using var invoiceForm = new InvoiceForm(result.Transaction, showtime, _selectedSeats);
            invoiceForm.ShowDialog(this);
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    internal sealed class PaymentTicketRow
    {
        public string SeatName { get; set; } = string.Empty;
        public string SeatType { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
    }
}
