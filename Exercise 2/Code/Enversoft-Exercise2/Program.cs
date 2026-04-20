using Enversoft_Exercise2.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Enversoft_Exercise2.Models;


Console.WriteLine("Application started.");

try
{
    RunApplication();
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}
finally
{
    Console.WriteLine("Application finished.");
}

static void RunApplication()
{
    // use relative paths to ensure project works regardless of where the project is located on the file system
    string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\"));

    string inputFilePath = Path.Combine(projectRoot, "Input", "Data.csv");

    string clientSurnameReportPath = Path.Combine(projectRoot, "Output", "ClientSurnameReport.csv");
    string addressReportPath = Path.Combine(projectRoot, "Output", "AddressReport.csv");

    FileHelper fileHelper = new FileHelper();
    
    List<ClientModel> clients = fileHelper.ReadClients(inputFilePath);

    var groupedClients = clients
        .GroupBy(c => c.LastName)
        .Select(g => new 
            {   LastName = g.Key, 
                Count = g.Count() 
            }
        )
        .ToList();

    AddressHelper addressHelper = new AddressHelper();

    var addresses = clients
        .Where(c => !string.IsNullOrWhiteSpace(c.Address))
        .Select(c => addressHelper.ParseAddress(c.Address!))
        .OrderBy(a => a.StreetName)
        .ThenBy(a => a.StreetNumber)
        .ToList();

    fileHelper.WriteClientSurnameReport( clientSurnameReportPath, groupedClients);
    fileHelper.WriteAddressReport(addressReportPath, addresses);
}