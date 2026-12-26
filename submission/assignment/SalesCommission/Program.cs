string EmployeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal Gross_monthly_sales_revenue = 210000m;
decimal Returned_products_value = 6000m;
decimal Monthly_sales_target = 120000m;

bool isValid = true;
string errorMessage = "";

if (isValid)
{
    decimal NetSales = Gross_monthly_sales_revenue - Returned_products_value;
    decimal TargetAchievement = NetSales / Monthly_sales_target * 100;
    
        decimal commissionRate;
    if (TargetAchievement < 50)
    {
        commissionRate = 0m;
    }
    else if (TargetAchievement < 100)
    {
        commissionRate = 0.02m;
    }
    else if (TargetAchievement < 150)
    {
        commissionRate = 0.05m;
    }
    else
    {
        commissionRate = 0.08m;
    }
    decimal originalCommission = NetSales * commissionRate;

    Console.WriteLine(EmployeeName);
    Console.WriteLine(NetSales);

}
else
{
    Console.WriteLine(errorMessage);
}