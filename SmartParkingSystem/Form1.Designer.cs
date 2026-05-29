using System.Drawing;
using System.Windows.Forms;

namespace SmartParkingSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // ── Vehicle Registration panel ────────────────────────────────────
        private GroupBox grpRegistration;
        private Label lblPlate, lblVehicleType, lblHours, lblAssignedSlot;
        private TextBox txtPlate, txtHours, txtAssignedSlot;
        private ComboBox cmbVehicleType;
        private GroupBox grpActions;
        private Button btnRegister, btnUpdate;

        // ── Parking Status panel ──────────────────────────────────────────
        private GroupBox grpSlots;
        private Panel panelSlots;

        // ── Current Transaction panel ─────────────────────────────────────
        private GroupBox grpTransaction;
        private Label lblLblPlate, lblTxPlate;
        private Label lblLblVehicle, lblTxVehicle;
        private Label lblLblDuration, lblTxDuration;
        private Label lblLblSlot, lblTxSlot;
        private Label lblLblOvertime, lblTxOvertime;
        private GroupBox grpFeeCalc;
        private Label lblLblStandard, lblStandardFee;
        private Label lblLblService, lblServiceCharge;
        private Label lblLblTotal, lblTotal;

        // ── Payments and Receipts panel ───────────────────────────────────
        private GroupBox grpPayments;
        private Label lblDiscount, lblPayAmount, lblChange;
        private ComboBox cmbDiscount;
        private TextBox txtPayAmount, txtChange, txtReceipt;
        private Button btnProcessPayment, btnGenerateReceipt, btnClearForm;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Smart Parking Management System";
            this.Size = new Size(980, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 9);

            // ── Helpers ───────────────────────────────────────────────────
            Label Lbl(string text, int x, int y) =>
                new Label { Text = text, Location = new Point(x, y), AutoSize = true };

            TextBox Txt(int x, int y, int w) =>
                new TextBox { Location = new Point(x, y), Width = w };

            // ═══════════════════════════════════════════════════════════════
            //  1. VEHICLE REGISTRATION
            // ═══════════════════════════════════════════════════════════════
            grpRegistration = new GroupBox
            {
                Text = "Vehicle Registration",
                Location = new Point(10, 10),
                Size = new Size(190, 200)
            };

            lblPlate = Lbl("Plate Number", 10, 22);
            txtPlate = Txt(10, 40, 160);

            lblVehicleType = Lbl("Vehicle Type", 10, 68);
            cmbVehicleType = new ComboBox
            {
                Location = new Point(10, 86),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbVehicleType.Items.AddRange(new object[] { "Car", "Motorcycle", "Van" });
            cmbVehicleType.SelectedIndex = 0;

            lblHours = Lbl("Hours Parked", 10, 114);
            txtHours = Txt(10, 132, 160);

            lblAssignedSlot = Lbl("Assigned Slot", 10, 158);
            txtAssignedSlot = Txt(10, 176, 160);
            txtAssignedSlot.ReadOnly = true;

            grpRegistration.Controls.AddRange(new Control[]
            { lblPlate, txtPlate, lblVehicleType, cmbVehicleType,
              lblHours, txtHours, lblAssignedSlot, txtAssignedSlot });

            // Actions
            grpActions = new GroupBox
            {
                Text = "Actions",
                Location = new Point(10, 218),
                Size = new Size(190, 90)
            };

            btnRegister = new Button
            {
                Text = "Register Vehicle",
                Location = new Point(10, 22),
                Size = new Size(160, 28),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRegister.Click += btnRegister_Click;

            btnUpdate = new Button
            {
                Text = "Update Status",
                Location = new Point(10, 54),
                Size = new Size(160, 28),
                BackColor = Color.DarkOrange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnUpdate.Click += btnUpdate_Click;

            grpActions.Controls.AddRange(new Control[] { btnRegister, btnUpdate });

            // ═══════════════════════════════════════════════════════════════
            //  2. PARKING STATUS
            // ═══════════════════════════════════════════════════════════════
            grpSlots = new GroupBox
            {
                Text = "Parking Status",
                Location = new Point(210, 10),
                Size = new Size(310, 300)
            };

            panelSlots = new Panel
            {
                Location = new Point(10, 20),
                Size = new Size(290, 270),
                AutoScroll = true
            };

            grpSlots.Controls.Add(panelSlots);

            // ═══════════════════════════════════════════════════════════════
            //  3. CURRENT TRANSACTION
            // ═══════════════════════════════════════════════════════════════
            grpTransaction = new GroupBox
            {
                Text = "Current Transaction",
                Location = new Point(530, 10),
                Size = new Size(220, 180)
            };

            int ty = 22, th = 22;
            lblLblPlate = Lbl("Plate Number", 10, ty); lblTxPlate = new Label { Text = "-", Location = new Point(115, ty), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) }; ty += th;
            lblLblVehicle = Lbl("Vehicle Info", 10, ty); lblTxVehicle = new Label { Text = "-", Location = new Point(115, ty), AutoSize = true }; ty += th;
            lblLblDuration = Lbl("Duration", 10, ty); lblTxDuration = new Label { Text = "-", Location = new Point(115, ty), AutoSize = true }; ty += th;
            lblLblSlot = Lbl("Slot", 10, ty); lblTxSlot = new Label { Text = "-", Location = new Point(115, ty), AutoSize = true }; ty += th;
            lblLblOvertime = Lbl("Overtime Fee", 10, ty); lblTxOvertime = new Label { Text = "-", Location = new Point(115, ty), AutoSize = true }; ty += th;

            grpTransaction.Controls.AddRange(new Control[]
            { lblLblPlate, lblTxPlate, lblLblVehicle, lblTxVehicle,
              lblLblDuration, lblTxDuration, lblLblSlot, lblTxSlot,
              lblLblOvertime, lblTxOvertime });

            // Fee Calculation sub-group
            grpFeeCalc = new GroupBox
            {
                Text = "Fee Calculation",
                Location = new Point(530, 198),
                Size = new Size(220, 110)
            };

            int fy = 22, fh = 22;
            lblLblStandard = Lbl("Standard Fee", 10, fy); lblStandardFee = new Label { Text = "-", Location = new Point(120, fy), AutoSize = true }; fy += fh;
            lblLblService = Lbl("Service Charge", 10, fy); lblServiceCharge = new Label { Text = "-", Location = new Point(120, fy), AutoSize = true }; fy += fh;
            lblLblTotal = Lbl("Total", 10, fy); lblTotal = new Label { Text = "-", Location = new Point(120, fy), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };

            grpFeeCalc.Controls.AddRange(new Control[]
            { lblLblStandard, lblStandardFee, lblLblService, lblServiceCharge,
              lblLblTotal, lblTotal });

            // ═══════════════════════════════════════════════════════════════
            //  4. PAYMENTS AND RECEIPTS
            // ═══════════════════════════════════════════════════════════════
            grpPayments = new GroupBox
            {
                Text = "Payments and Receipts",
                Location = new Point(760, 10),
                Size = new Size(195, 460)
            };

            lblDiscount = Lbl("Discount", 10, 22);
            cmbDiscount = new ComboBox
            {
                Location = new Point(10, 40),
                Width = 170,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDiscount.Items.AddRange(new object[] { "None", "Senior Citizen", "Employee" });
            cmbDiscount.SelectedIndex = 0;

            lblPayAmount = Lbl("Pay Amount", 10, 70);
            txtPayAmount = Txt(10, 88, 170);

            lblChange = Lbl("Change", 10, 116);
            txtChange = Txt(10, 134, 170);
            txtChange.ReadOnly = true;

            txtReceipt = new TextBox
            {
                Location = new Point(10, 162),
                Size = new Size(170, 185),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Courier New", 7),
                BackColor = Color.White
            };

            btnProcessPayment = new Button
            {
                Text = "Process Payment",
                Location = new Point(10, 354),
                Size = new Size(170, 28),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnProcessPayment.Click += btnProcessPayment_Click;

            btnGenerateReceipt = new Button
            {
                Text = "Generate Receipt",
                Location = new Point(10, 386),
                Size = new Size(170, 28),
                BackColor = Color.SlateBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnGenerateReceipt.Click += btnGenerateReceipt_Click;

            btnClearForm = new Button
            {
                Text = "Clear Form",
                Location = new Point(10, 418),
                Size = new Size(170, 28),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClearForm.Click += btnClearForm_Click;

            grpPayments.Controls.AddRange(new Control[]
            { lblDiscount, cmbDiscount, lblPayAmount, txtPayAmount,
              lblChange, txtChange, txtReceipt,
              btnProcessPayment, btnGenerateReceipt, btnClearForm });

            // ═══════════════════════════════════════════════════════════════
            //  ADD ALL TO FORM
            // ═══════════════════════════════════════════════════════════════
            this.Controls.AddRange(new Control[]
            {
                grpRegistration, grpActions,
                grpSlots,
                grpTransaction, grpFeeCalc,
                grpPayments
            });
        }
    }
}

