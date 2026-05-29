using System;

namespace SmartParkingSystem
{
    // ════════════════════════════════════════════════════════════════════════
    //  CLASS: ParkingTransaction
    //  Represents one complete parking record for a vehicle.
    //  Demonstrates: Class, Constructor, Properties, and Functions.
    // ════════════════════════════════════════════════════════════════════════
    public class ParkingTransaction
    {
        // ── Constants ────────────────────────────────────────────────────────
        private const decimal SERVICE_CHARGE = 20m;
        private const int OVERTIME_THRESHOLD = 8;   // hours

        // Parking rates per hour (regular)
        private const decimal RATE_CAR = 50m;
        private const decimal RATE_MOTORCYCLE = 30m;
        private const decimal RATE_VAN = 70m;

        // Overtime multiplier (1.5× regular rate)
        private const decimal OVERTIME_MULTIPLIER = 1.5m;

        // ── Properties (auto-set by constructor / payment) ───────────────────
        public string PlateNumber { get; private set; }
        public string VehicleType { get; private set; }
        public string SlotNumber { get; private set; }
        public DateTime EntryTime { get; private set; }

        // HoursParked has a setter so Update Status can change it
        private int _hoursParked;
        public int HoursParked
        {
            get => _hoursParked;
            set
            {
                _hoursParked = value;
                RecalculateFees();   // recalculate every time hours change
            }
        }

        // ── Fee breakdown (read-only outside this class) ─────────────────────
        public decimal StandardFee { get; private set; }
        public decimal OvertimeFee { get; private set; }
        public decimal ServiceCharge { get; private set; }
        public decimal TotalBeforeDiscount { get; private set; }

        // ── Payment fields (set by Form after Process Payment) ───────────────
        public string DiscountType { get; set; } = "None";
        public decimal DiscountRate { get; set; } = 0m;
        public decimal FinalTotal { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Change { get; set; }
        public bool IsPaid { get; set; } = false;

        // ════════════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        //  Automatically initialises the transaction the moment a vehicle
        //  is registered — just like a hotel front desk recording a check-in.
        // ════════════════════════════════════════════════════════════════════
        public ParkingTransaction(string plateNumber, string vehicleType,
                                  int hoursParked, string slotNumber)
        {
            PlateNumber = plateNumber.ToUpper().Trim();
            VehicleType = vehicleType;
            SlotNumber = slotNumber;
            EntryTime = DateTime.Now;
            ServiceCharge = SERVICE_CHARGE;

            // Setting the property triggers RecalculateFees()
            HoursParked = hoursParked;
        }

        // ════════════════════════════════════════════════════════════════════
        //  FUNCTION: GetHourlyRate
        //  Returns the regular hourly rate for the vehicle type.
        // ════════════════════════════════════════════════════════════════════
        public decimal GetHourlyRate()
        {
            switch (VehicleType)
            {
                case "Motorcycle": return RATE_MOTORCYCLE;
                case "Van": return RATE_VAN;
                default: return RATE_CAR;       // Car (default)
            }
        }

        // ════════════════════════════════════════════════════════════════════
        //  FUNCTION: RecalculateFees
        //  Computes standard fee, overtime fee, and total.
        //  Called automatically whenever HoursParked is set.
        // ════════════════════════════════════════════════════════════════════
        private void RecalculateFees()
        {
            decimal rate = GetHourlyRate();

            if (_hoursParked <= OVERTIME_THRESHOLD)
            {
                // No overtime
                StandardFee = rate * _hoursParked;
                OvertimeFee = 0m;
            }
            else
            {
                // First 8 hours at regular rate, remainder at overtime rate
                StandardFee = rate * OVERTIME_THRESHOLD;
                int overtimeHours = _hoursParked - OVERTIME_THRESHOLD;
                decimal overtimeRate = rate * OVERTIME_MULTIPLIER;
                OvertimeFee = overtimeRate * overtimeHours;
            }

            TotalBeforeDiscount = StandardFee + OvertimeFee + ServiceCharge;
        }

        // ════════════════════════════════════════════════════════════════════
        //  FUNCTION: GenerateReceipt
        //  Builds and returns a formatted receipt string.
        // ════════════════════════════════════════════════════════════════════
        public string GenerateReceipt()
        {
            string discountLine = DiscountRate > 0
                ? $"  Discount ({DiscountType} 20%): -P{(TotalBeforeDiscount * DiscountRate):0.00}\r\n"
                : "";

            return
                "╔══════════════════════════════════╗\r\n" +
                "║   SMART PARKING MANAGEMENT SYS   ║\r\n" +
                "╠══════════════════════════════════╣\r\n" +
                $"  Date/Time : {EntryTime:MM/dd/yyyy hh:mm tt}\r\n" +
                $"  Plate No  : {PlateNumber}\r\n" +
                $"  Vehicle   : {VehicleType}\r\n" +
                $"  Slot      : {SlotNumber}\r\n" +
                $"  Duration  : {HoursParked} hour(s)\r\n" +
                "──────────────────────────────────\r\n" +
                $"  Standard Fee   : P{StandardFee:0.00}\r\n" +
                (OvertimeFee > 0 ? $"  Overtime Fee   : P{OvertimeFee:0.00}\r\n" : "") +
                $"  Service Charge : P{ServiceCharge:0.00}\r\n" +
                $"  Subtotal       : P{TotalBeforeDiscount:0.00}\r\n" +
                discountLine +
                "──────────────────────────────────\r\n" +
                $"  TOTAL DUE      : P{FinalTotal:0.00}\r\n" +
                $"  AMOUNT PAID    : P{AmountPaid:0.00}\r\n" +
                $"  CHANGE         : P{Change:0.00}\r\n" +
                "╚══════════════════════════════════╝\r\n" +
                "     Thank you for parking with us!  ";
        }
    }
}
