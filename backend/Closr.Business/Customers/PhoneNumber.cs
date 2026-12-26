namespace Closr.Business.Customers;

public static class PhoneNumber
{

    public static string Normalize(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return "";

        var digits = new string(phone.Where(char.IsDigit).ToArray());

        if (digits.StartsWith("00383"))
            digits = digits[2..];

        if (digits.StartsWith("383"))
            digits = "0" + digits[3..];

        return digits;
    }
}