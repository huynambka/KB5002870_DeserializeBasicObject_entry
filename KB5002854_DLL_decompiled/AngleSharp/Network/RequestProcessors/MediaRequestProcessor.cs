using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom;
using AngleSharp.Dom.Media;
using AngleSharp.Services;
using AngleSharp.Services.Media;

namespace AngleSharp.Network.RequestProcessors;

internal class MediaRequestProcessor<TMediaInfo> : ResourceRequestProcessor<TMediaInfo> where TMediaInfo : IMediaInfo
{
	private TMediaInfo _media;

	public MediaNetworkState NetworkState
	{
		get
		{
			IDownload download = base.Download;
			if (download != null)
			{
				if (download.IsRunning)
				{
					return MediaNetworkState.Loading;
				}
				if (base.Resource == null)
				{
					return MediaNetworkState.NoSource;
				}
			}
			return MediaNetworkState.Idle;
		}
	}

	private MediaRequestProcessor(IConfiguration options, IResourceLoader loader)
		: base(options, loader)
	{
	}

	internal static MediaRequestProcessor<TMediaInfo> Create(Element element)
	{
		Document owner = element.Owner;
		IConfiguration options = owner.Options;
		IResourceLoader loader = owner.Loader;
		if (options == null || loader == null)
		{
			return null;
		}
		return new MediaRequestProcessor<TMediaInfo>(options, loader);
	}

	protected override async Task ProcessResponseAsync(IResponse response)
	{
		IResourceService<TMediaInfo> service = GetService(response);
		if (service != null)
		{
			CancellationToken none = CancellationToken.None;
			MediaRequestProcessor<TMediaInfo> mediaRequestProcessor = this;
			_ = mediaRequestProcessor._media;
			mediaRequestProcessor._media = await service.CreateAsync(response, none).ConfigureAwait(continueOnCapturedContext: false);
		}
	}
}
