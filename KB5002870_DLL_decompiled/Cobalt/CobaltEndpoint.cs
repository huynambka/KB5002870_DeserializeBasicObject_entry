using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cobalt.ProgressReporting;

namespace Cobalt;

public abstract class CobaltEndpoint : ICobaltGraphEndpoint
{
	private class RoundtripAgainstEndpoint : Roundtrip
	{
		private readonly CobaltEndpoint _endpoint;

		public RoundtripAgainstEndpoint(CobaltEndpoint endpoint)
		{
			_endpoint = endpoint;
		}

		protected override void OnExecuteRoundtrip()
		{
			_endpoint.ExecuteRequestBatch(base.RequestBatch);
		}
	}

	public abstract void ExecuteRequestBatch(RequestBatch requestBatch);

	public virtual void ExecuteRequestBatch(RequestBatch requestBatch, Progress progress)
	{
		using (Progress.Ensure(progress, "Executing Request Batch"))
		{
			ExecuteRequestBatch(requestBatch);
		}
	}

	public virtual async Task ExecuteRequestBatchAsync(RequestBatch requestBatch, AsyncArgs asyncArgs = null)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		CallContextThreadSwitchManager pause = CallContext.PauseForThreadSwitch();
		try
		{
			await Task.Run(delegate
			{
				CallContextThreadSwitchManager callContextThreadSwitchManager2 = pause;
				using (CallContext.Set(callContextThreadSwitchManager2.CallContext))
				{
					ExecuteRequestBatch(requestBatch, asyncArgs.Progress);
				}
			}, asyncArgs.CancellationToken);
		}
		finally
		{
			CallContextThreadSwitchManager callContextThreadSwitchManager = pause;
			((IDisposable)callContextThreadSwitchManager/*cast due to .constrained prefix*/).Dispose();
		}
	}

	public void ExecuteRequestBatchWithRetry(RequestBatch requestBatch, Progress progress, int maxTries, TimeSpan waitTime)
	{
		int num = 1;
		bool flag;
		do
		{
			flag = false;
			if (num > 1)
			{
				requestBatch.Reset();
			}
			ExecuteRequestBatch(requestBatch);
			if (requestBatch.Requests.Any((Request r) => r.Failed && r.Error.ErrorValue.GetErrorInfo().HasFlag(ErrorInfo.Transient)) && num < maxTries)
			{
				num = checked(num + 1);
				progress.DescriptiveProgress = "Waiting before retry";
				Thread.Sleep(waitTime);
				flag = true;
			}
		}
		while (flag);
	}

	public async Task ExecuteRequestBatchWithRetryAsync(RequestBatch requestBatch, int maxTries, TimeSpan waitTime, AsyncArgs asyncArgs = null)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		using (CallContext.Set(asyncArgs))
		{
			int numberOfTries = 1;
			bool repeat;
			do
			{
				repeat = false;
				if (numberOfTries > 1)
				{
					requestBatch.Reset();
				}
				using (CallContext.PauseForThreadSwitch())
				{
					await ExecuteRequestBatchAsync(requestBatch, asyncArgs);
				}
				if (requestBatch.Requests.Any((Request r) => r.Failed && r.Error.ErrorValue.GetErrorInfo().HasFlag(ErrorInfo.Transient)) && numberOfTries < maxTries)
				{
					numberOfTries = checked(numberOfTries + 1);
					asyncArgs.Progress.DescriptiveProgress = "Waiting before retry";
					using (CallContext.PauseForThreadSwitch())
					{
						await Task.Delay(waitTime, asyncArgs.CancellationToken);
					}
					repeat = true;
				}
			}
			while (repeat && !asyncArgs.IsCancellationRequested);
		}
	}

	public void ExecuteSingleRequest(Request request)
	{
		RequestBatch requestBatch = new RequestBatch();
		requestBatch.AddRequest(request);
		ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
	}

	public Roundtrip CreateRoundtrip()
	{
		return new RoundtripAgainstEndpoint(this);
	}

	public virtual DataElementGraph GetDataElementGraph(DataElementGraphOnEndpointConfig config = null, bool newGraph = false, FilePartitionId? filePartitionId = null)
	{
		return new DataElementGraphOnEndpoint2(this, config, newGraph, filePartitionId);
	}
}
