using System;
using System.Collections.Generic;
using System.Text;
using Enversoft_Exercise2.Models;

namespace Enversoft_Exercise2.Helpers
{
    public class AddressHelper
    {
        public AddressModel ParseAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                return new AddressModel();
            }

            var parts = address.Split(' ', 2);

            return new AddressModel
            {
                StreetNumber = int.TryParse(parts[0], out int number) ? number : 0,
                StreetName = parts.Length > 1 ? parts[1].Trim() : string.Empty
            };
        }
    }
}
