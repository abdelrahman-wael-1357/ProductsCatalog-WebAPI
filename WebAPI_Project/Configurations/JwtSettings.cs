using System.Text;

namespace WebAPI_Project.Configurations
{
    public class JwtSettings : IValidatableObject
    {
        [Required]
        public string Issuer { get; set; } = string.Empty;
        
        [Required]
        public string Audience { get; set; } = string.Empty;
        
        [Required]
        public string SecretKey { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if((!string.IsNullOrWhiteSpace(SecretKey)) && (Encoding.UTF8.GetByteCount(SecretKey) < 32))
            {
                yield return new ValidationResult("JWT SecretKey must be at least 32 bytes for HS256.", 
                                                  new[] { nameof(SecretKey) });
            }
        }
    }
}
