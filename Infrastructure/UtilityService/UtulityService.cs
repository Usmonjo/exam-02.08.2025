using System;

namespace Infrastructure.UtilityService;

public static class UtulityService
{
    public static string FormatDate(DateTime date)
    {
        return date.ToString();
    }
    public static bool ValidateEmail(string email)
    {
        if (email.Contains('@')) return true;
        else return false;
         
    }
    // public static string FormatCustomerName(string name)
    // {
        
    //  }
}
