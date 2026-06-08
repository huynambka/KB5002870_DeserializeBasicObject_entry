namespace AngleSharp.Network;

public interface IResourceLoader : ILoader
{
	IDownload DownloadAsync(ResourceRequest request);
}
