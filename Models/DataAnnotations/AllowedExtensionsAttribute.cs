using System.ComponentModel.DataAnnotations;

namespace PetShopProj.Models.DataAnnotations
{
    /// <summary>
    /// Validation attribute to restrict uploaded file inputs to a specified list of file extensions.
    /// </summary>
    public class AllowedExtensionsAttribute : ValidationAttribute
    {
        readonly string[] _extensions;

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedExtensionsAttribute"/> class.
        /// </summary>
        /// <param name="extensions">Array of allowed lowercase file extensions (e.g. ".jpg", ".png").</param>
        public AllowedExtensionsAttribute(params string[] extensions) => _extensions = extensions;

        /// <summary>
        /// Validates that if a file is uploaded, its file extension is contained within the allowed extensions list.
        /// </summary>
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null)
            {
                var extension = Path.GetExtension(file.FileName);
                if (!_extensions.Contains(extension.ToLower()))
                    return new ValidationResult(GetErrorMessage());
            }

            return ValidationResult.Success;
        }

        /// <summary>
        /// Gets the default validation error message when an invalid extension is supplied.
        /// </summary>
        public string GetErrorMessage() => $"This photo extension is not allowed!";
    }
}