using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt;

public class RequestRouterMultiplexier : RequestRouter
{
	private readonly List<RequestProcessor> _processors;

	public RequestRouterMultiplexier(params RequestProcessor[] processors)
		: this((IEnumerable<RequestProcessor>)processors)
	{
	}

	public RequestRouterMultiplexier(IEnumerable<RequestProcessor> processors)
	{
		_processors = processors.Concat(new NoOpRequestProcessor().AsEnumerable()).ToList();
	}

	public sealed override bool HandlesRequest(Request request)
	{
		return _processors.Any((RequestProcessor processor) => processor.HandlesRequest(request));
	}

	protected override void OnSetHowToHandleRequestExceptionHandler(HowToHandleRequestExceptionHandler howToHandleRequestExceptionHandler)
	{
		if (_processors == null)
		{
			return;
		}
		foreach (RequestProcessor processor in _processors)
		{
			processor.SetHowToHandleRequestExceptionHandler(howToHandleRequestExceptionHandler);
		}
	}

	protected override RequestProcessor RouteRequest(Request request)
	{
		return _processors.FirstOrDefault((RequestProcessor x) => x.HandlesRequest(request));
	}

	protected void AddProcessor(RequestProcessor processor)
	{
		_processors.Add(processor);
	}
}
