namespace ProductsApi.Exceptions
{
    /// <summary>
    /// Thrown for business-rule validation failures (e.g. duplicate SKU).
    /// Caught by the global exception middleware and mapped to a 400.
    /// </summary>
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message) { }
    }
}
