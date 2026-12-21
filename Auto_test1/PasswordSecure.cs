using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Auto_test1
{
    public class PasswordSecure
    {
        public bool GoodPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return false;

            bool hasLower = password.Any(x => char.IsLower(x));
            bool hasUpper = password.Any(x => char.IsUpper(x));
            bool hasDigit = password.Any(x => char.IsDigit(x));
            bool hasSpace = password.Any(x => char.IsWhiteSpace(x));
            if (hasUpper && hasLower && hasDigit && !hasSpace && password.Length>= 8)
                return true;
            else
                return false;

        }

        
    }

    
}
