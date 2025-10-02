// Andrew Stein
// 11/20/2023
//The purpose of this program is to calculate the users intrest acruments


Console.Write("Enter the starting investment: ");
decimal decAmount = Convert.ToDecimal(Console.ReadLine());
Console.Write("Enter number of years 1-5: ");
int intNumOfYears = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter intrest rate 2,3,5%: ");
double dblIntrestetRate = Convert.ToDouble(Console.ReadLine());

if ((dblIntrestetRate >= 1 && dblIntrestetRate <= 5) && (intNumOfYears >= 1 && intNumOfYears <= 5))
{

    for (int i = 1; i <= intNumOfYears; i++)
    {
        decAmount = decAmount * (decimal)((1 + (dblIntrestetRate / 100)));
    }

    Console.WriteLine(decAmount);
}
else
{
    Console.WriteLine("Please enter valid data.");
}