using System.Threading;
using Cobalt.ProgressReporting;

namespace Cobalt;

public class AsyncArgs
{
	public static readonly AsyncArgs Empty = new AsyncArgs();

	public CancellationToken CancellationToken { get; private set; }

	public Progress Progress { get; private set; }

	public CallContext CallContext { get; private set; }

	public bool IsCancellationRequested => CancellationToken.IsCancellationRequested;

	public AsyncArgs(CancellationToken cancellationToken)
	{
		CancellationToken = cancellationToken;
		Progress = Progress.Nil;
	}

	public AsyncArgs(Progress progress)
	{
		CancellationToken = CancellationToken.None;
		Progress = progress ?? Progress.Nil;
	}

	public AsyncArgs(AsyncArgs asyncArgs, Progress progress)
	{
		CancellationToken = asyncArgs.CancellationToken;
		Progress = progress ?? Progress.Nil;
		CallContext = asyncArgs.CallContext;
	}

	public AsyncArgs(CallContext callContext)
	{
		CancellationToken = CancellationToken.None;
		Progress = Progress.Nil;
		CallContext = callContext;
	}

	public AsyncArgs(CancellationToken cancellationToken, Progress progress, CallContext callContext)
	{
		CancellationToken = cancellationToken;
		Progress = progress ?? Progress.Nil;
		CallContext = callContext;
	}

	public AsyncArgs Get(IWorkValue childProgressWorkValue, string childProgressName = null)
	{
		return new AsyncArgs(CancellationToken, Progress.CreateChildProgress(childProgressWorkValue, childProgressName), CallContext);
	}

	private AsyncArgs()
	{
		CancellationToken = CancellationToken.None;
		Progress = Progress.Nil;
	}
}
