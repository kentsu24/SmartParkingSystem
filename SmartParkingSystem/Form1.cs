using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartParkingSystem
{
    public partial class Form1 : Form
    {
        // ─── Parking slot grid ───────────────────────────────────────────
        private const int ROWS = 7;   // A – G
        private const int COLS = 5;   // 1 – 5
        private Button[,] slotButtons = new Button[ROWS, COLS];
        private string[,] slotOccupant = new string[ROWS, COLS]; // plate or null

        // ─── Currently selected slot ──────────────────────────────────────
        private int selectedRow = -1, selectedCol = -1;

        // ─── Current transaction ──────────────────────────────────────────
        private ParkingTransaction currentTransaction = null;

        public Form1()
        {
            InitializeComponent();
            BuildSlotGrid();
        }

        // ════════════════════════════════════════════════════════════════════
        //  SLOT GRID
        // ════════════════════════════════════════════════════════════════════
        private void BuildSlotGrid()
        {
            string[] rowLabels = { "A", "B", "C", "D", "E", "F", "G" };
            int startX = 10, startY = 10, btnW = 52, btnH = 34, gap = 4;

            for (int r = 0; r < ROWS; r++)
                for (int c = 0; c < COLS; c++)
                {
                    var btn = new Button
                    {
                        Text = rowLabels[r] + (c + 1),
                        Tag = new int[] { r, c },
                        BackColor = Color.LimeGreen,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 8, FontStyle.Bold),
                        Size = new Size(btnW, btnH),
                        Location = new Point(startX + c * (btnW + gap),
                                             startY + r * (btnH + gap)),
                        FlatStyle = FlatStyle.Flat
                    };
                    btn.FlatAppearance.BorderColor = Color.DarkGreen;
                    btn.Click += SlotButton_Click;
                    panelSlots.Controls.Add(btn);
                    slotButtons[r, c] = btn;
                }
        }

        private void SlotButton_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var idx = (int[])btn.Tag;
            int r = idx[0], c = idx[1];

            if (slotOccupant[r, c] != null) return; // occupied – cannot select

            // Deselect previous
            if (selectedRow >= 0)
            {
                slotButtons[selectedRow, selectedCol].BackColor = Color.LimeGreen;
                slotButtons[selectedRow, selectedCol].FlatAppearance.BorderColor = Color.DarkGreen;
            }

            selectedRow = r; selectedCol = c;
            btn.BackColor = Color.DodgerBlue;
            btn.FlatAppearance.BorderColor = Color.Navy;

            string[] rowLabels = { "A", "B", "C", "D", "E", "F", "G" };
            txtAssignedSlot.Text = rowLabels[r] + (c + 1);
        }

        // ════════════════════════════════════════════════════════════════════
        //  REGISTER VEHICLE
        // ════════════════════════════════════════════════════════════════════
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // ── Validation ───────────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(txtPlate.Text))
            { MessageBox.Show("Please enter a plate number.", "Input Error"); return; }

            if (!int.TryParse(txtHours.Text, out int hours) || hours <= 0)
            { MessageBox.Show("Please enter a valid number of hours.", "Input Error"); return; }

            if (selectedRow < 0)
            { MessageBox.Show("Please select an available parking slot.", "Input Error"); return; }

            string plate = txtPlate.Text.Trim().ToUpper();
            string vehicleType = cmbVehicleType.SelectedItem?.ToString() ?? "Car";
            string[] rowLabels = { "A", "B", "C", "D", "E", "F", "G" };
            string slotName = rowLabels[selectedRow] + (selectedCol + 1);

            // ── Create transaction object ────────────────────────────────
            currentTransaction = new ParkingTransaction(plate, vehicleType, hours, slotName);

            // ── Mark slot occupied ────────────────────────────────────────
            slotOccupant[selectedRow, selectedCol] = plate;
            slotButtons[selectedRow, selectedCol].Text = plate.Length <= 4 ? plate : plate.Substring(0, 4);
            slotButtons[selectedRow, selectedCol].BackColor = Color.Red;
            slotButtons[selectedRow, selectedCol].ForeColor = Color.White;
            slotButtons[selectedRow, selectedCol].FlatAppearance.BorderColor = Color.DarkRed;
            selectedRow = -1; selectedCol = -1;

            // ── Show current transaction ──────────────────────────────────
            DisplayTransaction(currentTransaction);

            MessageBox.Show($"Vehicle {plate} registered successfully in slot {slotName}!",
                            "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ════════════════════════════════════════════════════════════════════
        //  UPDATE STATUS
        // ════════════════════════════════════════════════════════════════════
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (currentTransaction == null)
            { MessageBox.Show("No active transaction to update.", "Info"); return; }

            if (!int.TryParse(txtHours.Text, out int hours) || hours <= 0)
            { MessageBox.Show("Please enter valid hours.", "Input Error"); return; }

            currentTransaction.HoursParked = hours;
            DisplayTransaction(currentTransaction);
            MessageBox.Show("Transaction updated.", "Updated");
        }

        // ════════════════════════════════════════════════════════════════════
        //  DISPLAY CURRENT TRANSACTION
        // ════════════════════════════════════════════════════════════════════
        private void DisplayTransaction(ParkingTransaction t)
        {
            lblTxPlate.Text = t.PlateNumber;
            lblTxVehicle.Text = t.VehicleType;
            lblTxDuration.Text = t.HoursParked + " hrs";
            lblTxSlot.Text = t.SlotNumber;
            lblTxOvertime.Text = t.OvertimeFee > 0 ? "P" + t.OvertimeFee.ToString("0") : "None";

            lblStandardFee.Text = "P" + t.StandardFee.ToString("0");
            lblServiceCharge.Text = "P" + t.ServiceCharge.ToString("0");
            lblTotal.Text = "P" + t.TotalBeforeDiscount.ToString("0");
        }

        // ════════════════════════════════════════════════════════════════════
        //  PROCESS PAYMENT
        // ════════════════════════════════════════════════════════════════════
        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            if (currentTransaction == null)
            { MessageBox.Show("No active transaction.", "Error"); return; }

            if (!decimal.TryParse(txtPayAmount.Text, out decimal paid) || paid <= 0)
            { MessageBox.Show("Please enter a valid payment amount.", "Input Error"); return; }

            string discount = cmbDiscount.SelectedItem?.ToString() ?? "None";
            decimal discountRate = discount == "Senior Citizen" || discount == "Employee" ? 0.20m : 0m;
            decimal finalTotal = currentTransaction.TotalBeforeDiscount * (1 - discountRate);

            if (paid < finalTotal)
            { MessageBox.Show($"Payment insufficient. Amount due: P{finalTotal:0.00}", "Insufficient"); return; }

            decimal change = paid - finalTotal;
            txtChange.Text = change.ToString("0.00");

            currentTransaction.DiscountType = discount;
            currentTransaction.DiscountRate = discountRate;
            currentTransaction.FinalTotal = finalTotal;
            currentTransaction.AmountPaid = paid;
            currentTransaction.Change = change;
            currentTransaction.IsPaid = true;

            MessageBox.Show($"Payment processed!\nTotal: P{finalTotal:0.00}\nChange: P{change:0.00}",
                            "Payment Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ════════════════════════════════════════════════════════════════════
        //  GENERATE RECEIPT
        // ════════════════════════════════════════════════════════════════════
        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            if (currentTransaction == null || !currentTransaction.IsPaid)
            { MessageBox.Show("Please process payment first.", "Info"); return; }

            txtReceipt.Text = currentTransaction.GenerateReceipt();

            // Free up the slot
            FreeSlot(currentTransaction.SlotNumber);
        }

        private void FreeSlot(string slotName)
        {
            string[] rowLabels = { "A", "B", "C", "D", "E", "F", "G" };
            for (int r = 0; r < ROWS; r++)
                for (int c = 0; c < COLS; c++)
                    if (rowLabels[r] + (c + 1) == slotName)
                    {
                        slotOccupant[r, c] = null;
                        slotButtons[r, c].Text = rowLabels[r] + (c + 1);
                        slotButtons[r, c].BackColor = Color.LimeGreen;
                        slotButtons[r, c].ForeColor = Color.White;
                        slotButtons[r, c].FlatAppearance.BorderColor = Color.DarkGreen;
                        return;
                    }
        }

        // ════════════════════════════════════════════════════════════════════
        //  CLEAR FORM
        // ════════════════════════════════════════════════════════════════════
        private void btnClearForm_Click(object sender, EventArgs e)
        {
            txtPlate.Clear();
            txtHours.Clear();
            txtAssignedSlot.Clear();
            txtPayAmount.Clear();
            txtChange.Clear();
            txtReceipt.Clear();
            cmbVehicleType.SelectedIndex = 0;
            cmbDiscount.SelectedIndex = 0;

            lblTxPlate.Text = "-";
            lblTxVehicle.Text = "-";
            lblTxDuration.Text = "-";
            lblTxSlot.Text = "-";
            lblTxOvertime.Text = "-";
            lblStandardFee.Text = "-";
            lblServiceCharge.Text = "-";
            lblTotal.Text = "-";

            currentTransaction = null;
            selectedRow = -1; selectedCol = -1;
        }
    }
}
