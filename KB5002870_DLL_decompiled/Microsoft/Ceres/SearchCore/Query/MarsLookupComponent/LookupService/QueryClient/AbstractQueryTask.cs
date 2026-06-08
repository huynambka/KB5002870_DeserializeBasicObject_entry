using System;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal abstract class AbstractQueryTask<TParameters, TResult> : IQueryTask where TParameters : class where TResult : class
{
	private readonly LogContext log = new LogContext(typeof(AbstractQueryTask<TParameters, TResult>));

	private int isFinished;

	private long queuedForExecutionTimeStamp;

	private long sendToIndexTimeStamp;

	public long ExecutionQueueTime { get; private set; }

	public long IndexCellSendTime { get; private set; }

	public long IndexCellSpentTime { get; private set; }

	public long SizeEstimate => Request.SizeEstimate;

	public bool IsFinished
	{
		get
		{
			int num = Thread.VolatileRead(ref isFinished);
			return num == 1;
		}
		private set
		{
			Thread.VolatileWrite(ref isFinished, value ? 1 : 0);
		}
	}

	public abstract IIndexNodeQueryRequest Request { get; }

	public abstract TParameters RequestParameters { get; set; }

	public Guid QueryRequestId
	{
		get
		{
			return Request.QueryRequestId;
		}
		private set
		{
			Request.QueryRequestId = value;
		}
	}

	public Guid QueryServiceId
	{
		get
		{
			return Request.QueryServiceId;
		}
		set
		{
			Request.QueryServiceId = value;
		}
	}

	public Guid QueryClientId
	{
		get
		{
			return Request.QueryClientId;
		}
		set
		{
			Request.QueryClientId = value;
		}
	}

	public Guid CorrelationId
	{
		get
		{
			return Request.CorrelationId;
		}
		set
		{
			Request.CorrelationId = value;
		}
	}

	public IQuerySession Session { get; set; }

	public int? SessionIteration { get; set; }

	public Exception FailCause { get; private set; }

	public bool IsFailed => FailCause != null;

	public TResult Result { get; private set; }

	public IIndexCell IndexCell { get; set; }

	public bool SkipTask { get; set; }

	public Guid GroupId { get; set; }

	public void QueuedForExecution()
	{
		queuedForExecutionTimeStamp = TimingUtils.TimeStamp();
	}

	public void SendToIndex()
	{
		ExecutionQueueTime = TimingUtils.MillisecondsSince(queuedForExecutionTimeStamp);
		sendToIndexTimeStamp = TimingUtils.TimeStamp();
	}

	public void SentToIndex()
	{
		IndexCellSendTime = TimingUtils.MillisecondsSince(sendToIndexTimeStamp);
	}

	public void CallbackReceivedOrTaskFailed()
	{
		if (IndexCellSpentTime == 0)
		{
			IndexCellSpentTime = TimingUtils.MillisecondsSince(sendToIndexTimeStamp);
		}
	}

	public void SetRequestTarget(IIndexCell indexCell, string indexName)
	{
		Request.IndexSystemName = indexCell.IndexSystemName;
		Request.IndexNodeName = indexCell.NodeName;
		Request.IndexCell = indexCell.Name;
		Request.IndexName = indexName;
		Request.QueryServiceId = QueryServiceId;
		Request.QueryClientId = QueryClientId;
		Request.QueryRequestId = QueryRequestId;
		Request.CorrelationId = CorrelationId;
	}

	public void RecreateQueryId()
	{
		QueryRequestId = Guid.NewGuid();
	}

	public void Complete(IIndexNodeQueryResult result)
	{
		if (Interlocked.Exchange(ref isFinished, 1) == 1)
		{
			return;
		}
		if (Session != null)
		{
			Guid? guid = Session.TrySetWinner(GroupId, this);
			if (!guid.HasValue)
			{
				UnsafeFailed(new InvalidOperationException("Completed task belonged to an expired session iteration."));
				return;
			}
			if (guid != QueryRequestId)
			{
				UnsafeFailed(new PreemptionException($"Completed task {QueryRequestId} of session {Session} was preempted by another competing task {guid}."));
				return;
			}
		}
		if (log.IsVerboseEnabled())
		{
			ULS.SendTraceTag(2401185u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("QueryTask {0} completed with result {1}.", new object[2] { QueryRequestId, result }));
		}
		Result = result as TResult;
		if (Result == null && log.IsVerboseEnabled())
		{
			ULS.SendTraceTag(2401186u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("QueryTask {0} received null or wrongly typed result: {1}", new object[2] { QueryRequestId, result }));
		}
		UnsafeCompletedCallback();
	}

	private void UnsafeFailed(Exception exception)
	{
		ULS.SendTraceTag(2401187u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("QueryTask {0} failed: {1}", new object[2]
		{
			QueryRequestId,
			(exception is InvalidOperationException) ? exception.Message : Logs.ExceptionInfo(exception)
		}));
		FailCause = exception;
		UnsafeCompletedCallback();
	}

	public void Failed(Exception exception)
	{
		if (Interlocked.Exchange(ref isFinished, 1) != 1)
		{
			UnsafeFailed(exception);
		}
	}

	private void UnsafeCompletedCallback()
	{
		if (Session != null)
		{
			Session.RequestCompleted(this);
		}
	}

	public virtual void Clear()
	{
		QueryRequestId = Guid.Empty;
		QueryServiceId = Guid.Empty;
		CorrelationId = Guid.Empty;
		Session = null;
		SessionIteration = null;
		Result = null;
		FailCause = null;
		queuedForExecutionTimeStamp = 0L;
		ExecutionQueueTime = 0L;
		sendToIndexTimeStamp = 0L;
		IndexCellSendTime = 0L;
		IndexCellSpentTime = 0L;
		IsFinished = false;
		SkipTask = false;
	}

	public virtual void Free()
	{
	}
}
