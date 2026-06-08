using System;
using System.Threading;
using System.Threading.Tasks;

namespace AbsBlobStore;

internal class DecryptTenantKeyContext : TenantKeyContext
{
	private CancellationTokenSource _delayCancelSource = new CancellationTokenSource();

	public DecryptTenantKeyContext(Guid requestId, TenantKeyOperationResult result)
		: base(requestId, result)
	{
	}

	public async Task OnPreExecute(int millisecondsDelay, TenantKeyOperationResult result)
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
			result.ErrorCode = TenantKeyOperationErrorCode.Unknown;
		}
		else if (CancellationToken.IsCancellationRequested)
		{
			result.ErrorCode = TenantKeyOperationErrorCode.Canceled;
		}
	}

	public void OnPostExecute(TenantKeyOperationResult result)
	{
		if (result.IsSuccess)
		{
			_cts.Cancel();
		}
		_delayCancelSource.Cancel();
	}

	public override void Dispose()
	{
		if (_delayCancelSource != null)
		{
			_delayCancelSource.Dispose();
			_delayCancelSource = null;
		}
		base.Dispose();
	}
}
