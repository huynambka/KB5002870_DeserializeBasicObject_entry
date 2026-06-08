using System;

namespace AngleSharp.Network.Default;

public class ResourceLoader : BaseLoader, IResourceLoader, ILoader
{
	public ResourceLoader(IBrowsingContext context, Predicate<IRequest> filter = null)
		: base(context, filter)
	{
	}

	public virtual IDownload DownloadAsync(ResourceRequest request)
	{
		Request request2 = new Request
		{
			Address = request.Target,
			Method = HttpMethod.Get
		};
		request2.Headers[HeaderNames.Referer] = request.Source.Owner.DocumentUri;
		return DownloadAsync(request2, request.Source);
	}
}
