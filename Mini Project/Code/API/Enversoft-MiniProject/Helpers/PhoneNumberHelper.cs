namespace Enversoft_MiniProject.Helpers;

public static class PhoneNumberHelper
{
    public static string RemoveSpaces(string phoneNumber)
    {
        return phoneNumber?.Replace(" ", "") ?? string.Empty;
    }

    public static string ClassifyPhoneType(string phoneNumber)
    {
        var cleanNumber = RemoveSpaces(phoneNumber);

        if (string.IsNullOrEmpty(cleanNumber))
            return "Unknown";

        if (cleanNumber.StartsWith("06") || cleanNumber.StartsWith("07") || cleanNumber.StartsWith("08"))
            return "Mobile";

        return "Landline";
    }
}
