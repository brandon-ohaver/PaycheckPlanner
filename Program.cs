using System.Text.Json;
using System.IO;

string path = @"./planner.json";
PlannerData plannerData;

if (!File.Exists(path))
{


    plannerData = new PlannerData
    {
        Bills = new List<Bill>
        {
            new Bill { Name = "Rent", Amount = 1150m, DateDue = new DateOnly(2026, 12, 5), IsRecurring = true},
            new Bill { Name = "Car Insurance", Amount = 200m, DateDue = new DateOnly(2026, 12, 31), IsRecurring = true},
            new Bill { Name = "Internet", Amount = 100m, DateDue = new DateOnly(2027, 1, 12), IsRecurring = false},
        },
        Paychecks = new List<Paycheck>
        {
            new Paycheck { UserBeingPaid = "Jeff", NetPay = 1600m, DateReceived = new DateOnly(2026, 12, 8)},
            new Paycheck { UserBeingPaid = "Jeff", NetPay = 1600m, DateReceived = new DateOnly(2026, 12, 23)},
            new Paycheck { UserBeingPaid = "Tabitha", NetPay = 3000m, DateReceived = new DateOnly(2026, 12, 12)},
        },
        Debts = new List<DebtPayment>
        {
            new DebtPayment { DebtName = "Vehicle Loan", Balance = 20000m, MinimumPayment = 250m, PaymentAmount = 300m, DateDue = new DateOnly(2026, 12, 1)},
            new DebtPayment { DebtName = "Credit Card", Balance = 3000m, MinimumPayment = 100m, PaymentAmount = 200m, DateDue = new DateOnly(2026, 12, 1)}, 
        }
    };
    
} else
{
    string json = File.ReadAllText(path);
    plannerData = JsonSerializer.Deserialize<PlannerData>(json) ?? new PlannerData();
}

decimal totalBills = plannerData.Bills.Sum(bill => bill.Amount);
decimal totalPaychecks = plannerData.Paychecks.Sum(paycheck => paycheck.NetPay);
decimal totalDebtsPaid = plannerData.Debts.Sum(debt => debt.PaymentAmount);

decimal remainingAfterBillsAndDebt = totalPaychecks - totalBills - totalDebtsPaid;

Console.WriteLine($"The total bills is {totalBills:C}");
Console.WriteLine($"The total pay is {totalPaychecks:C}");
Console.WriteLine($"The total debt paid is {totalDebtsPaid:C}");
Console.WriteLine($"The remaining amount is {remainingAfterBillsAndDebt:C}");

// Console.WriteLine(bills[0].GetDueDate(2027, 1));
// Console.WriteLine(bills[1].GetDueDate(2027, 2));
// Console.WriteLine(bills[2].GetDueDate(2027, 1));
// Console.WriteLine(bills[2].GetDueDate(2027, 2));
// Console.WriteLine(bills[1].GetDueDate(2026, 11));

string jsonString = JsonSerializer.Serialize(plannerData);

File.WriteAllText(path, jsonString);

public class Bill {
    public required string Name { get; set; }
    public required decimal Amount { get; set; }
    public required DateOnly DateDue { get; set; }
    public required bool IsRecurring { get; set; }

    public DateOnly? GetDueDate(int year, int month)
    {
        if (!IsRecurring && DateDue.Month == month && DateDue.Year == year)
        {
            return DateDue;
        }

        if (IsRecurring)
        {
            int totalDaysInMonth = DateTime.DaysInMonth(year, month);
            int dayDue = Math.Min(totalDaysInMonth, DateDue.Day);
            DateOnly requestedDueDate = new DateOnly(year, month, dayDue);

            if (requestedDueDate < DateDue)
            {
                return null;
            }
            
            return requestedDueDate;
        }

        return null;
    }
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

public class PlannerData
{
    public List<Bill> Bills { get; set; } = new();
    public List<Paycheck> Paychecks { get; set; } = new();
    public List<DebtPayment> Debts { get; set; } = new();
}