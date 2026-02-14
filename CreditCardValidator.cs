using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

public class CreditCardValidator
{
         public static bool IsValid(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            return false;

        // Remove tudo que não for número
        cardNumber = Regex.Replace(cardNumber, @"\D", "");

        if (cardNumber.Length < 13 || cardNumber.Length > 19)
            return false;

        return IsValidLuhn(cardNumber);
    }

    private static bool IsValidLuhn(string number)
    {
        int sum = 0;
        bool alternate = false;

        for (int i = number.Length - 1; i >= 0; i--)
        {
            int n = int.Parse(number[i].ToString());

            if (alternate)
            {
                n *= 2;
                if (n > 9)
                    n -= 9;
            }

            sum += n;
            alternate = !alternate;
        }

        return (sum % 10 == 0);
    }

    public static string GetCardBrand(string cardNumber)
    {
        cardNumber = Regex.Replace(cardNumber, @"\D", "");

        if (cardNumber.StartsWith("4"))
            return "Visa";

        if (Regex.IsMatch(cardNumber, @"^(5[1-5])") ||
            Regex.IsMatch(cardNumber, @"^(222[1-9]|22[3-9]\d|2[3-6]\d{2}|27[01]\d|2720)"))
            return "MasterCard";

        if (Regex.IsMatch(cardNumber, @"^(4011|4312|4389)"))
            return "Elo";

        if (Regex.IsMatch(cardNumber, @"^(34|37)"))
            return "American Express";

        if (Regex.IsMatch(cardNumber, @"^(6011|65|64[4-9])"))
            return "Discover";

        if (cardNumber.StartsWith("6062"))
            return "HiperCard";

        if (Regex.IsMatch(cardNumber, @"^(30|36|38)"))
            return "Diners Club";

        if (cardNumber.StartsWith("50"))
            return "Aura";

        if (Regex.IsMatch(cardNumber, @"^(352[8-9]|35[3-8][0-9])"))
            return "JCB";

        if (Regex.IsMatch(cardNumber, @"^(2014|2149)"))
            return "EnRoute";

        if (Regex.IsMatch(cardNumber, @"^(8699|6002|2131|1800)"))
            return "Voyager";

        return "Bandeira desconhecida";
    }
}
