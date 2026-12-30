namespace ServiceTracker.Contracts.Exceptions
{
    // El mensaje se le muestra al usuario: no incluir detalles internos.
    public class InvoiceExtractionException : Exception
    {
        public InvoiceExtractionException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }
}
