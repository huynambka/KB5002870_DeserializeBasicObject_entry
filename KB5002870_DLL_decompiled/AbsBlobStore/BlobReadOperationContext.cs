using System;
using System.Threading;
using System.Threading.Tasks;

namespace AbsBlobStore;

public class BlobReadOperationContext : BlobOperationContext
{
	private CancellationTokenSource _delayCancelSource = new CancellationTokenSource();

	private CancellationTokenSource _cts;

	public BlobReadOperationContext(RequestInfo requestInfo, BlobOperationResult result)
		: base(requestInfo, result)
	{
		if (!requestInfo.RequestConditions.GetReadBlobInfoOnly)
		{
			_cts = new CancellationTokenSource();
			CancellationToken = _cts.Token;
		}
	}

	public override async Task OnPreExecute(int millisecondsDelay, BlobOperationResult result)
	{
		if (millisecondsDelay == 0)
		{
			return;
		}
		Exception ex = null;
		try
		{
			await Task.Delay(millisecondsDelay, _delayCancelSource.Token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (TaskCanceledException ex2)
		{
			if (!_delayCancelSource.IsCancellationRequested)
			{
				ex = ex2;
			}
		}
		catch (Exception ex3)
		{
			ex = ex3;
		}
		if (ex != null)
		{
			result.Exception = ex;
			result.PreExecuteErrorCode = ErrorCodes.GenericPreExecuteError;
		}
		else if (CancellationToken.IsCancellationRequested)
		{
			result.PreExecuteErrorCode = ErrorCodes.OperationCancelled;
		}
	}

	public override void OnPostExecute(BlobOperationResult result)
	{
		if (!RequestInfo.RequestConditions.GetReadBlobInfoOnly)
		{
			if (result.ErrorCode == ErrorCodes.Nil)
			{
				_cts.Cancel();
			}
			_delayCancelSource.Cancel();
		}
	}

	public sealed override void Dispose()
	{
		if (!_disposed)
		{
			if (_delayCancelSource != null)
			{
				_delayCancelSource.Dispose();
				_delayCancelSource = null;
			}
			if (_cts != null)
			{
				_cts.Dispose();
				_cts = null;
			}
			if (Result.ErrorCode == ErrorCodes.Nil)
			{
				Interlocked.Increment(ref RequestInfo.HostRequestMetrics.GetBlobGroupsSuccessCount);
			}
			_disposed = true;
			base.Dispose();
		}
	}
}
