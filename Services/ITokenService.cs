namespace ProductsApi.Services
{
    /// <summary>
    /// Generates signed JWT access tokens for authenticated users.
    /// </summary>
    public interface ITokenService
    {
        string GenerateToken(string username);
    }
}
