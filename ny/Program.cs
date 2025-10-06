using System.ComponentModel.DataAnnotations;


Employee[] employees =
[
    new ("Lars", "Nielsen", "Østerbrogade 123, 4. th\n2100 København Ø", "+45 2012 3456"),
    new ("Maria Isabel", "García", "Calle Mayor 45, 2ºB\n28013 Madrid", "+34 612 345 678"),
    new ("Fulya", "Tayşi", "Ataköy 9. kısım, A-25B D.35, Bakırköy\n34156 İstanbul", "+90 212 559 67 40")
];

foreach(var employee in employees)
{
    string email;
    if (employee.Telephone.Contains("45"))
    {

        email = "support-dk@fed.company";

    }
    else
        email = "support@fed.company";
    
    var template = $"""
                    Dear {employee.Forenames} {employee.Surname}, we yearly make sure that your contact data is valid. Please check if your address and telephone data are up to date:

                    {employee.Address}

                    {employee.Telephone}

                    If not valid, contact us on {email}
                    """;
   
    Console.WriteLine(template);
}

{
    
}
// YOUR CODE HERE

internal record Employee(
    string Forenames,
    string Surname,
    string Address,
    string Telephone);