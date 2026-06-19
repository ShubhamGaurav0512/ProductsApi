namespace ProductsApi.Exceptions
{
    /// <summary>
    /// Thrown when a requested resource (e.g. a product) does not exist.
    /// Caught by the global exception middleware and mapped to a 404.
    /// </summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}
