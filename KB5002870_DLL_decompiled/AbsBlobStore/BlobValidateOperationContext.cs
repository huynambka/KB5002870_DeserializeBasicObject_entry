using System.Threading;
using System.Threading.Tasks;

namespace AbsBlobStore;

public class BlobValidateOperationContext : BlobOperationContext
{
	public BlobValidateOperationContext(RequestInfo requestInfo, BlobOperationResult result)
		: base(requestInfo, result)
	{
		CancellationToken = CancellationToken.None;
	}

	public override async Task OnPreExecute(int millisecondsDelay, BlobOperationResult result)
	{
		await Task.FromResult<object>(null).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override void OnPostExecute(BlobOperationResult result)
	{
	}

	public sealed override void Dispose()
	{
		if (Result.ErrorCode == ErrorCodes.Nil)
		{
			Interlocked.Increment(ref RequestInfo.HostRequestMetrics.ValidateBlobGroupsSuccessCount);
		}
		base.Dispose();
	}
}
