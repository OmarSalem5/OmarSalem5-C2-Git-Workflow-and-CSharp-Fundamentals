// ========== EMPLOYEE DATA ==========

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;


// ========== VALIDATION ==========

bool isValid = true;
string errorMessage = "";
if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}

else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}
// ========== CALCULATIONS ==========


// ========== CALCULATIONS ==========

// Calculate net sales
decimal netSales = grossSales - returnedProducts;

// Calculate achievement percentage
decimal achievementPercentage = (netSales / monthlyTarget) * 100;

// Determine commission rate
decimal commissionRate;
// Calculate Performance Status
string performanceStatus;

if (achievementPercentage >= 150)
{
    performanceStatus = "Outstanding";
}
else if (achievementPercentage >= 100)
{
    performanceStatus = "Target Achieved";
}
else if (achievementPercentage >= 50)
{
    performanceStatus = "Below Target";
}
else
{
    performanceStatus = "Needs Improvement";
}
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

// Calculate return rate
decimal returnRate = grossSales == 0
    ? 0m
    : (returnedProducts / grossSales) * 100;

// Calculate commission deduction
decimal commissionDeduction = 0m;

if (returnRate > 10)
{
    commissionDeduction = originalCommission * 0.50m;
}
// Calculate final commission
decimal finalCommission = originalCommission - commissionDeduction;
// Final Monthly Compensation

// Performance Bonus
decimal performanceBonus = 0m;

if (achievementPercentage >= 150 && returnRate <= 5)
{
    performanceBonus = 2000m;
}
decimal finalMonthlyCompensation = basicSalary + finalCommission + performanceBonus;
// ========== REPORT ==========

// ========== REPORT ==========

if (isValid)
{
    Console.WriteLine("========== MONTHLY SALES COMPENSATION REPORT ==========");
    Console.WriteLine("Employee Name: " + employeeName);
    Console.WriteLine("Basic Salary: " + basicSalary.ToString("N2"));
    Console.WriteLine("Gross Sales: " + grossSales.ToString("N2"));
    Console.WriteLine("Returned Products: " + returnedProducts.ToString("N2"));
    Console.WriteLine("Net Sales: " + netSales.ToString("N2"));
    Console.WriteLine("Monthly Target: " + monthlyTarget.ToString("N2"));
    Console.WriteLine("Achievement: " + achievementPercentage.ToString("N2") + "%");
    Console.WriteLine("Performance Status: " + performanceStatus);
    Console.WriteLine("Return Rate: " + returnRate.ToString("N2") + "%");
    Console.WriteLine("Commission Rate: " + (commissionRate * 100).ToString("N0") + "%");
    Console.WriteLine("Original Commission: " + originalCommission.ToString("N2"));
    Console.WriteLine("Deduction: " + commissionDeduction.ToString("N2"));
    Console.WriteLine("Final Commission: " + finalCommission.ToString("N2"));
    Console.WriteLine($"Performance Bonus: {performanceBonus:N2}");
    Console.WriteLine($"Final Monthly Compensation: {finalMonthlyCompensation:N2}");
}
else
{
    Console.WriteLine(errorMessage);
}