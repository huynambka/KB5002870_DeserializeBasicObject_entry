using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cobalt;

public abstract class RequestExecutor : RequestProcessor
{
	protected sealed override void RouteRequest(Request request, out RequestExecutor requestExecutor, out IList<RequestRouter> routers)
	{
		requestExecutor = this;
		routers = new RequestRouter[0];
	}

	protected abstract void OnExecuteRequest(Request request);

	protected virtual Task OnExecuteRequestAsync(Request request, AsyncArgs asyncArgs = null)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		return Task.Run(delegate
		{
			using (CallContext.Set(asyncArgs))
			{
				OnExecuteRequest(request);
			}
		}, asyncArgs.CancellationToken);
	}

	internal void OnExecuteRequestInternal(Request request)
	{
		OnExecuteRequest(request);
	}

	internal Task OnExecuteRequestInternalAsync(Request request, AsyncArgs asyncArgs = null)
	{
		return OnExecuteRequestAsync(request, asyncArgs);
	}
}
