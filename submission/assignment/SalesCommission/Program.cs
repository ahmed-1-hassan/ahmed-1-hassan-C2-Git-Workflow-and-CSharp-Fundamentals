string EmployeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal Gross_monthly_sales_revenue = 0m;
decimal Returned_products_value = 0m;
decimal Monthly_sales_target = 120000m;

bool isValid = true;
string errorMessage = "";

if ( basicSalary< 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.\n";
}

else if ( Gross_monthly_sales_revenue < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.\n";
}

else if ( Returned_products_value < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.\n";
}

else if (Returned_products_value > Gross_monthly_sales_revenue)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.\n";
}

else if (Monthly_sales_target <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}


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
    decimal ReturnRate = 0m;
    if(Gross_monthly_sales_revenue == 0)
    {
        ReturnRate = 0m;
    }
    else
    {
        ReturnRate = Returned_products_value / Gross_monthly_sales_revenue * 100;
    }
    decimal ReturnPenalty = 0m;
    if (ReturnRate > 10)
    {
        ReturnPenalty = originalCommission * 0.5m;
    }
     decimal FinalCommission = originalCommission - ReturnPenalty;
<<<<<<< HEAD
    
=======
     
     decimal PerformanceBonus = 0m;
     if (TargetAchievement >= 150 && ReturnRate <= 5)
     {
        PerformanceBonus = 2000m;
     }
     decimal FinalCompensation = basicSalary + FinalCommission + PerformanceBonus;
>>>>>>> feature/bonus

    Console.WriteLine("==================================================");
    Console.WriteLine("SALES REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name                 : {EmployeeName}");
    Console.WriteLine($"Basic Salary                  : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Monthly Sales Revenue   : {Gross_monthly_sales_revenue:N2} EGP");
    Console.WriteLine($"Returned Products Value       : {Returned_products_value:N2} EGP");
    Console.WriteLine($"Net Sales                     : {NetSales:N2} EGP");
    Console.WriteLine($"Monthly sales target          : {Monthly_sales_target:N2}EGP");
    Console.WriteLine($"Target Achievement            : {TargetAchievement:N2}%");
    Console.WriteLine($"Return Rate                   : {ReturnRate:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate               : {commissionRate*100:0}%");
    Console.WriteLine($"Original Commission           : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction          : {ReturnPenalty:N2} EGP");
    Console.WriteLine($"Final Commission              : {FinalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus             : {PerformanceBonus:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Final Compensation            : {FinalCompensation:N2} EGP");

}
else
{
    Console.WriteLine(errorMessage);
}