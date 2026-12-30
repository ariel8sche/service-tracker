namespace ServiceTracker.Contracts.Interfaces
{
    public interface IPdfTextExtractor
    {
        string ExtractText(byte[] pdf);
    }
}
