using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace company.API.Services 
{
    public interface ICompanyValidationService
    {
        public string ValidateEAN(string EANToValidate);
        public string ValidateBIC(string BICToValidate); 
        public string ValidateIBAN(string IBANToValidate);

    }
    public class CompanyValidationService: ICompanyValidationService
    {
         public string ValidateEAN(string EANToValidate)
        {
            if (!EANToValidate.All(char.IsDigit))
            {
               throw new ArgumentException("EAN must contain only numeric characters");
            //    return BadRequest("EAN must contain only numeric characters.");
            } 
            if (EANToValidate.Length<7|| EANToValidate.Length>12)
            {
                throw new ArgumentException("EAN must be between 8 and 13 characters long");
            }

            return EANToValidate;
        }
        public string ValidateBIC(string BICToValidate)
        {
            if (!BICToValidate.All(char.IsLetter))
            {
                throw new ArgumentException("BIC must contain only alphabetic characters");
            }
            if (BICToValidate.All(char.IsUpper))
            {
                throw new ArgumentException("BIC must contain uppercase alphabetic characters");
            }
            if (BICToValidate.Length>12 || BICToValidate.Length<7)
            {
                throw new ArgumentException("BIC must be between 8 and 11 characters long");
            }
            return BICToValidate;
        }
        public string ValidateIBAN(string IBANToValidate)
        {
            if (!IBANToValidate.All(char.IsLetterOrDigit))
            {
                throw new ArgumentException("IBAN must be made up of letters and digits");
            }
            if (IBANToValidate.Length>18|| IBANToValidate.Length<35)
            {
                throw new ArgumentException("IBAN must have a length of at least 18. max 34");
            } 
            return IBANToValidate;
        }
             //public bool IsAllUppercase(string str)
        //{
        //    return str.All(char.IsUpper);
        //}
    }
}