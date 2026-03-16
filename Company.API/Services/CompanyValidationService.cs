using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace company.API.Services
{
    public class ValidationResults
    {
        public bool IsValid { get; }
        public string? Error { get; }

        private ValidationResults(bool isValid, string? error = null)
        {
            IsValid = isValid;
            Error = error;
        }

        public static ValidationResults Success() => new(true);
        public static ValidationResults Failure(string error) => new(false, error);
    }
    public interface ICompanyValidationService
    {
        public ValidationResults ValidateEAN(string EANToValidate);
        public ValidationResults ValidateBIC(string BICToValidate);
        public ValidationResults ValidateIBAN(string IBANToValidate); 

        public ValidationResults ValidateCVR(string CVRToValidate);

    }

    public class CompanyValidationService : ICompanyValidationService
    {
        public ValidationResults ValidateEAN(string EANToValidate)
        {
            if (!EANToValidate.All(char.IsDigit))
            {
                return ValidationResults.Failure("EAN must contain only digits.");
            }
            if (EANToValidate.Length < 8 || EANToValidate.Length > 12)
            {
                return ValidationResults.Failure($"Ean must be 8-12 digits current length is  {EANToValidate.Length}");
            }

            return ValidationResults.Success();
        }
        public ValidationResults ValidateBIC(string BICToValidate)
        {
            if (!BICToValidate.All(char.IsLetter))
            {
                return ValidationResults.Failure("BIC must only contain letters");
            }
            if (!BICToValidate.All(char.IsUpper))
            {
                return ValidationResults.Failure("All letters must be uppercase");
            }
            if (BICToValidate.Length > 12 || BICToValidate.Length < 8)
            {
                return ValidationResults.Failure($"Ean must be 8-12 current length is {BICToValidate.Length}");
            }
            return ValidationResults.Success();
        }
        public ValidationResults ValidateIBAN(string IBANToValidate)
        {
            if (!IBANToValidate.All(char.IsLetterOrDigit))
            {
                return ValidationResults.Failure("IBAN must only contain letters and digits");
            }
            if (IBANToValidate.Length < 18 || IBANToValidate.Length > 34)
            {
                return ValidationResults.Failure($"Ean must be 18-34 current length is  {IBANToValidate.Length}");
            }
            return ValidationResults.Success();
        }

        public ValidationResults ValidateCVR(string CVRToValidate)
        {
                if (!CVRToValidate.All(char.IsDigit))
                {
                    return ValidationResults.Failure("CVR must contain only digits.");
                }
                if (CVRToValidate.Length != 8)
                {
                    return ValidationResults.Failure($"CVR must be exactly 8 digits current length is {CVRToValidate.Length}");
                }
                return ValidationResults.Success();
        }
        //public bool IsAllUppercase(string str)
        //{
        //    return str.All(char.IsUpper);
        //}
    }
}