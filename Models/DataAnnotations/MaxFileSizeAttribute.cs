using System.ComponentModel.DataAnnotations;

namespace PetShopProj.Models.DataAnnotations
{
    /// <summary>
    /// Validation attribute to restrict uploaded files to a maximum size threshold (in bytes).
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        readonly int _maxFileSize;

        /// <summary>
        /// Initializes a new instance of the <see cref="MaxFileSizeAttribute"/> class.
        /// </summary>
        /// <param name="maxFileSize">The maximum permitted file size in bytes.</param>
        public MaxFileSizeAttribute(int maxFileSize) => _maxFileSize = maxFileSize;

        /// <summary>
        /// Validates that if a file is uploaded, its size does not exceed the allowed threshold.
        /// </summary>
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null)
            {
                if (file.Length > _maxFileSize)
                    return new ValidationResult(GetErrorMessage());
            }

            return ValidationResult.Success;
        }

        /// <summary>
        /// Gets the default validation error message when the file size exceeds the maximum limit.
        /// </summary>
        public string GetErrorMessage() => $"Maximum allowed file size is {_maxFileSize} bytes.";
    }
}