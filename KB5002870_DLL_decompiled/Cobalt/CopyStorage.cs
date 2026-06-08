using System;
using System.Linq;
using System.Threading.Tasks;
using Cobalt.ProgressReporting;

namespace Cobalt;

public abstract class CopyStorage<TSource> : CopyStorageBase<TSource, CobaltEndpoint>
{
	protected CopyStorage(TSource source, CobaltEndpoint dest)
		: base(source, dest)
	{
	}

	public bool Copy(Progress progress = null, bool throwAnyErrors = true)
	{
		return CopyAsync(new AsyncArgs(progress), throwAnyErrors, executeSynchronously: true).GetAwaiter().GetResult();
	}

	public abstract Task<bool> CopyAsync(AsyncArgs asyncArgs = null, bool throwAnyErrors = true, bool executeSynchronously = false);

	protected async Task ExecuteDestRequestBatchAsync(RequestBatch requestBatch, AsyncArgs asyncArgs, bool executeSynchronously)
	{
		using (CallContext.Set(asyncArgs))
		{
			if (requestBatch.Requests.Count() != 1)
			{
				throw new InvalidOperationException();
			}
			if (base.UserAgent != null)
			{
				requestBatch.CoreRequestBatchOption.Input.UserAgent = base.UserAgent;
			}
			requestBatch.CoreRequestBatchOption.Input.RoundtripClientScenario = base.RoundtripClientScenario;
			if (base.BeforeExecuteDestinationRequest != null)
			{
				base.BeforeExecuteDestinationRequest(requestBatch, requestBatch.Requests.Single());
			}
			if (executeSynchronously)
			{
				base.Dest.ExecuteRequestBatchWithRetry(requestBatch, asyncArgs.Progress, base.MaxTries, base.WaitTime);
			}
			else
			{
				using (CallContext.PauseForThreadSwitch())
				{
					await base.Dest.ExecuteRequestBatchWithRetryAsync(requestBatch, base.MaxTries, base.WaitTime, asyncArgs);
				}
			}
			if (base.AfterExecuteDestinationRequest != null)
			{
				base.AfterExecuteDestinationRequest(requestBatch, requestBatch.Requests.Single());
			}
		}
	}
}
