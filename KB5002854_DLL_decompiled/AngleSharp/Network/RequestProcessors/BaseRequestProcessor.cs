using System;
using System.Threading.Tasks;
using AngleSharp.Dom;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Network.RequestProcessors;

internal abstract class BaseRequestProcessor : IRequestProcessor
{
	private IDownload _download;

	private IResourceLoader _loader;

	public IDownload Download => _download;

	public BaseRequestProcessor(IResourceLoader loader)
	{
		_loader = loader;
	}

	public virtual Task ProcessAsync(ResourceRequest request)
	{
		if (IsDifferentToCurrentDownloadUrl(request.Target))
		{
			StartDownload(request);
			return FinishDownloadAsync();
		}
		return null;
	}

	protected abstract Task ProcessResponseAsync(IResponse response);

	protected void StartDownload(ResourceRequest request)
	{
		if (_download != null && !_download.IsCompleted)
		{
			_download.Cancel();
		}
		_download = _loader.DownloadAsync(request);
	}

	protected async Task FinishDownloadAsync()
	{
		IResponse response = await _download.Task.ConfigureAwait(continueOnCapturedContext: false);
		EventTarget eventTarget = _download.Originator as EventTarget;
		string eventName = EventNames.Error;
		if (response != null)
		{
			try
			{
				await ProcessResponseAsync(response).ConfigureAwait(continueOnCapturedContext: false);
				eventName = EventNames.Load;
			}
			catch (Exception)
			{
			}
			finally
			{
				response.Dispose();
			}
		}
		eventTarget?.FireSimpleEvent(eventName);
	}

	private bool IsDifferentToCurrentDownloadUrl(Url target)
	{
		if (_download != null)
		{
			return !target.Equals(_download.Target);
		}
		return true;
	}
}
