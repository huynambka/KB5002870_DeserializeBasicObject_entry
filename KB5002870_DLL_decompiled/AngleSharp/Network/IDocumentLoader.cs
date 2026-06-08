namespace AngleSharp.Network;

public interface IDocumentLoader : ILoader
{
	IDownload DownloadAsync(DocumentRequest request);
}
