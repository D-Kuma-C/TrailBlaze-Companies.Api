using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace company.API.Services 
{
    public interface ICompanyValidationService
    {
        public bool ValidateEAN(string EANToValidate);
        public bool ValidateBIC(string BICToValidate); 
        public bool ValidateIBAN(string IBANToValidate);

    }
    public class CompanyValidationService: ICompanyValidationService
    {
         public bool ValidateEAN(string EANToValidate)
        {
            if (!EANToValidate.All(char.IsDigit))
            {
               return false;
            } 
            if (EANToValidate.Length < 8 || EANToValidate.Length > 13)
            {
                return false;
            }

            return true;
        }
        public bool ValidateBIC(string BICToValidate)
        {
            if (!BICToValidate.All(char.IsLetter))
            {
                return false;
            }
            if (!BICToValidate.All(char.IsUpper))
            {
                return false;
            }
            if (BICToValidate.Length > 12 || BICToValidate.Length < 8)
            {
                return false;
            }
            return true;
        }
        public bool ValidateIBAN(string IBANToValidate)
        {
            if (!IBANToValidate.All(char.IsLetterOrDigit))
            {
                return false;
            }
            if (IBANToValidate.Length < 18 || IBANToValidate.Length > 34)
            {
                return false;
            } 
            return true;
        }
             //public bool IsAllUppercase(string str)
        //{
        //    return str.All(char.IsUpper);
        //}
    }
}