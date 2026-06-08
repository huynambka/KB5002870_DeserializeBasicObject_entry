using System.Collections.Generic;

namespace Cobalt;

public abstract class RequestRouter : RequestProcessor
{
	protected sealed override void RouteRequest(Request request, out RequestExecutor requestExecutor, out IList<RequestRouter> routers)
	{
		List<RequestRouter> list = new List<RequestRouter>();
		RequestRouter requestRouter = this;
		requestExecutor = null;
		while (true)
		{
			list.Add(requestRouter);
			RequestProcessor requestProcessor = requestRouter.RouteRequest(request);
			if (requestProcessor == null)
			{
				break;
			}
			requestExecutor = requestProcessor as RequestExecutor;
			if (requestExecutor != null)
			{
				break;
			}
			requestRouter = (RequestRouter)requestProcessor;
		}
		routers = list;
	}

	protected abstract RequestProcessor RouteRequest(Request request);
}
