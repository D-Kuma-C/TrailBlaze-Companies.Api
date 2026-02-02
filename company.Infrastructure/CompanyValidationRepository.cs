using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace company.Infrastructure
{
    public class CompanyValidationRepository
    { 
        public string ValidateEAN(string EANToValidate)
        {
            if (!EANToValidate.All(char.IsDigit))
            {
               throw new ArgumentException("EAN must contain only numeric characters");
            //    return BadRequest("EAN must contain only numeric characters.");
            } 
            if (EANToValidate.Length<8|| EANToValidate.Length>11)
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
            if (BICToValidate.Length>11 || BICToValidate.Length<8)
            {
                throw new ArgumentException("BIC must be between 8 and 11 characters long");
            }
            return BICToValidate;
        }
         //if (!paymentInfoUpdate.EAN.All(char.IsDigit))
            //{
            //    _logger.LogWarning("Invalid EAN format for Company with ID: {Id}", id);
            //    return BadRequest("EAN must contain only numeric characters.");
            //}
            //    if (paymentInfoUpdate.EAN.Length < 8 || paymentInfoUpdate.EAN.Length > 13)
            //{
            //    _logger.LogWarning("Invalid EAN length for Company with ID: {Id}", id);
            //    return BadRequest("EAN must be between 8 and 13 characters long.");

            //} 
            //    if (!paymentInfoUpdate.BIC.All(char.IsLetter))
            //{
            //    _logger.LogWarning("Invalid BIC format for Company with ID: {Id}", id);
            //    return BadRequest("BIC must contain only alphabetic characters.");
            //}
            //if (!paymentInfoUpdate.BIC.All(char.IsUpper))
            //{
            //    _logger.LogWarning("Invalid BIC format for Company with ID: {Id}", id);
            //    return BadRequest("BIC must contain only Uppercase alphabetic characters.");
            //}
            //if (paymentInfoUpdate.BIC.Length <8 || paymentInfoUpdate.BIC.Length >11)
            //{
            //    _logger.LogWarning("Invalid BIC length for Company with ID: {Id}", id);
            //    return BadRequest("BIC must be between 8 and 11 characters long.");
            //} 
             //public bool IsAllUppercase(string str)
        //{
        //    return str.All(char.IsUpper);
        //}
    }
}