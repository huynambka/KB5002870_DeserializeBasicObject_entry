using System.Threading.Tasks;

namespace Cobalt;

public sealed class NoOpRequestProcessor : RequestExecutor
{
	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.NoOp;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (!request.Completed)
		{
			request.SetCompletedSuccessfully();
		}
	}

	protected override Task OnExecuteRequestAsync(Request request, AsyncArgs asyncArgs = null)
	{
		if (!request.Completed)
		{
			request.SetCompletedSuccessfully();
		}
		return Task.FromResult(result: false);
	}
}
