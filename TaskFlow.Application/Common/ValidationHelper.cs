using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace TaskFlow.Application.Common
{
    public static class ValidationHelper
    {
        public static async Task CustomValidateAsync<T>(this IValidator<T> validator, T dto)
        {
            if (dto is null)
                throw new Exceptions.ValidationException(new Dictionary<string, string[]>
                {
                    ["Body"] = new[] { "Request body is required" }
                });

            var result = await validator.ValidateAsync(dto);
            if (!result.IsValid)
                throw new Exceptions.ValidationException(
                    result.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    ));
        }
    }
}
