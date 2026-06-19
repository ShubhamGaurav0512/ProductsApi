using System.ComponentModel.DataAnnotations;

namespace ProductsApi.DTOs
{
    /// <summary>
    /// Credentials submitted to the authentication endpoint.
    /// </summary>
    public class LoginDto
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
