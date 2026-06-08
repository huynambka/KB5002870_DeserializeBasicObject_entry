using System;
using System.Threading;
using System.Threading.Tasks;

namespace AbsBlobStore;

public abstract class BlobOperationContext : IDisposable
{
	public readonly RequestInfo RequestInfo;

	public CancellationToken CancellationToken;

	protected BlobOperationResult Result;

	protected bool _disposed;

	protected BlobOperationContext(RequestInfo requestInfo, BlobOperationResult result)
	{
		RequestInfo = requestInfo;
		Result = result;
	}

	public abstract Task OnPreExecute(int millisecondsDelay, BlobOperationResult result);

	public abstract void OnPostExecute(BlobOperationResult result);

	public virtual void Dispose()
	{
	}
}
