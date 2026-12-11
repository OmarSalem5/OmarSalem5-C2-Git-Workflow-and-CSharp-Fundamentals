// ========== EMPLOYEE DATA ==========

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;


// ========== VALIDATION ==========

bool isValid = true;
string errorMessage = "";


// ========== CALCULATIONS ==========

decimal netSales = grossSales - returnedProducts;
// Calculate achievement percentage
decimal achievementPercentage = (netSales / monthlyTarget) * 100;
// Determine commission rate

decimal commissionRate;

if (achievementPercentage < 50)
{
    commissionRate = 0m;
}
else if (achievementPercentage < 100)
{
    commissionRate = 0.02m;
}
else if (achievementPercentage < 150)
{
    commissionRate = 0.05m;
}
else
{
    commissionRate = 0.08m;
}

// Calculate original commission
decimal originalCommission = netSales * commissionRate;
// ========== REPORT ==========

if (isValid)
{
    Console.WriteLine("Employee Name: " + employeeName);
    Console.WriteLine("Net Sales: " + netSales);
}
else
{
    Console.WriteLine(errorMessage);
}