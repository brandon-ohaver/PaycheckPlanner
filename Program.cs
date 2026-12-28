List<Bill> bills = new List<Bill>
{
    new Bill { Name = "Rent", Amount = 1150m, DateDue = new DateOnly(2026, 12, 31)},
    new Bill { Name = "Car Insurance", Amount = 200m, DateDue = new DateOnly(2026, 12, 23)},
    new Bill { Name = "Internet", Amount = 100m, DateDue = new DateOnly(2026, 12, 05)}
};

List<Paycheck> paychecks = new List<Paycheck>
{
    new Paycheck { UserBeingPaid = "Jeff", NetPay = 1600m, DateReceived = new DateOnly(2026, 12, 8)},
    new Paycheck { UserBeingPaid = "Jeff", NetPay = 1600m, DateReceived = new DateOnly(2026, 12, 23)},
    new Paycheck { UserBeingPaid = "Tabitha", NetPay = 3000m, DateReceived = new DateOnly(2026, 12, 12)} 
};

List<DebtPayment> debts = new List<DebtPayment>
{
    new DebtPayment { DebtName = "Vehicle Loan", Balance = 20000m, MinimumPayment = 250m, PaymentAmount = 300m, DateDue = new DateOnly(2026, 12, 1)},
    new DebtPayment { DebtName = "Credit Card", Balance = 3000m, MinimumPayment = 100m, PaymentAmount = 200m, DateDue = new DateOnly(2026, 12, 1)}  
};

decimal totalBills = bills.Sum(bill => bill.Amount);
decimal totalPaychecks = paychecks.Sum(paycheck => paycheck.NetPay);
decimal totalDebtsPaid = debts.Sum(debt => debt.PaymentAmount);

decimal remainingAfterBillsAndDebt = totalPaychecks - totalBills - totalDebtsPaid;

Console.WriteLine($"The total bills is {totalBills:C}");
Console.WriteLine($"The total pay is {totalPaychecks:C}");
Console.WriteLine($"The total debt paid is {totalDebtsPaid:C}");
Console.WriteLine($"The remaining amount is {remainingAfterBillsAndDebt:C}");


public class Bill {
    public required string Name { get; set; }
    public required decimal Amount { get; set; }
    public required DateOnly DateDue { get; set; }
}

public class Paycheck
{
    public required string UserBeingPaid { get; set; }
    public required decimal NetPay { get; set; }
    public required DateOnly DateReceived { get; set; }
}

public class DebtPayment
{
    public required string DebtName { get; set; }
    public required decimal Balance { get; set; }
    public required decimal MinimumPayment { get; set; }
    public required decimal PaymentAmount { get; set; }
    public required DateOnly DateDue { get; set; }
}