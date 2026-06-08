using System;
using System.Linq;
using Cobalt.ProgressReporting;

namespace Cobalt;

public abstract class CopyStorageBase<TSource, TDest>
{
	public TSource Source { get; private set; }

	public TDest Dest { get; private set; }

	public UserAgent UserAgent { get; set; }

	public RoundtripClientScenario RoundtripClientScenario { get; set; }

	public int MaxTries { get; set; }

	public TimeSpan WaitTime { get; set; }

	public Error SourceError { get; protected set; }

	public Error DestError { get; protected set; }

	public Error Error => SourceError ?? DestError;

	public Action<RequestBatch, Request> BeforeExecuteDestinationRequest { get; set; }

	public Action<RequestBatch, Request> AfterExecuteDestinationRequest { get; set; }

	protected CopyStorageBase(TSource source, TDest dest)
	{
		if (source == null || dest == null)
		{
			throw new ArgumentNullException();
		}
		Source = source;
		Dest = dest;
	}

	protected bool ExecuteRequestBatch(CobaltEndpoint endpoint, RequestBatch requestBatch, Progress progress, bool throwAnyErrors)
	{
		if (requestBatch.Requests.Count() != 1)
		{
			throw new InvalidOperationException();
		}
		Request request = requestBatch.Requests.Single();
		if (BeforeExecuteDestinationRequest != null)
		{
			BeforeExecuteDestinationRequest(requestBatch, request);
		}
		if (UserAgent != null)
		{
			requestBatch.CoreRequestBatchOption.Input.UserAgent = UserAgent;
		}
		requestBatch.CoreRequestBatchOption.Input.RoundtripClientScenario = RoundtripClientScenario;
		endpoint.ExecuteRequestBatchWithRetry(requestBatch, progress, MaxTries, WaitTime);
		if (AfterExecuteDestinationRequest != null)
		{
			AfterExecuteDestinationRequest(requestBatch, request);
		}
		if (request.Failed)
		{
			if (throwAnyErrors)
			{
				request.ThrowIfError();
			}
			DestError = request.Error;
			return false;
		}
		return true;
	}
}
