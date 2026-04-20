using System;
using System.Collections.Generic;
using System.IO;
using Enversoft_Exercise2.Models;

public class FileHelper
{
    public List<ClientModel> ReadClients(string filePath)
    {
        ValidatePath(filePath);

        if (!File.Exists(filePath))
            throw new FileNotFoundException("File not found.", filePath);

        var clients = new List<ClientModel>();
        var lines = File.ReadAllLines(filePath)
                .Skip(1);

        foreach (var line in lines)
        {
            var parts = line.Split(',');

            if (parts.Length < 4)
                continue;

            clients.Add(new ClientModel
            {
                FirstName = parts[0].Trim(),
                LastName = parts[1].Trim(),
                Address = parts[2].Trim(),
                PhoneNumber = parts[3].Trim()
            });
        }

        return clients;
    }

    public void WriteClientSurnameReport(
        string filePath,
        IEnumerable<dynamic> groupedClients)
    {
        ValidatePath(filePath);

        var lines = new List<string>();

        foreach (var client in groupedClients)
        {
            lines.Add($"{client.LastName} , {client.Count}");
        }

        File.WriteAllLines(filePath, lines);
    }

    public void WriteAddressReport(
        string filePath,
        IEnumerable<AddressModel> addresses)
    {
        ValidatePath(filePath);

        List<string> lines = new List<string>();

        foreach (var address in addresses)
        {
            lines.Add($"{address.StreetNumber} {address.StreetName}");
        }

        File.WriteAllLines(filePath, lines);
    }

    private void ValidatePath(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));
    }
}