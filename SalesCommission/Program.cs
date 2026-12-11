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