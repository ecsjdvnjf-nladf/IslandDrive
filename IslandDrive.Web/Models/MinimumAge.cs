using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace IslandDrive.Web.Models
{
    public class MinimumAge : ValidationAttribute, IClientModelValidator
    {
        private readonly int _age;

        public MinimumAge (int age)
        {
            _age = age;
            ErrorMessage = $"You must be atleast {age} years old to rent a car.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null) return ValidationResult.Success;

            if(value is DateTime dateOfbirth)
            {
                var tdy = DateTime.Today;
                var age = tdy.Year - dateOfbirth.Year;
                if (dateOfbirth.Date > tdy.AddYears(-age)) age--;

                if (age >= _age) return ValidationResult.Success;

            }
            return new ValidationResult(ErrorMessage);
        }

        public void AddValidation(ClientModelValidationContext ctx)
        {
            ctx.Attributes["data-val"] = "true";
            ctx.Attributes["data-val-minimumage"] = ErrorMessage!;
            ctx.Attributes["data-val-minimumage-age"] = _age.ToString();
        }
    }
}
