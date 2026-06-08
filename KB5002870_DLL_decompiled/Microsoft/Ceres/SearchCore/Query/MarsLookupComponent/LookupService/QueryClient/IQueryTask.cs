using System;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

public interface IQueryTask
{
	Guid QueryRequestId { get; }

	Guid QueryClientId { get; set; }

	Guid QueryServiceId { get; set; }

	IQuerySession Session { get; set; }

	int? SessionIteration { get; set; }

	IIndexNodeQueryRequest Request { get; }

	bool IsFailed { get; }

	Exception FailCause { get; }

	IIndexCell IndexCell { get; }

	long ExecutionQueueTime { get; }

	long IndexCellSendTime { get; }

	long IndexCellSpentTime { get; }

	long SizeEstimate { get; }

	bool IsFinished { get; }

	bool SkipTask { get; set; }

	Guid GroupId { get; set; }

	Guid CorrelationId { get; }

	void RecreateQueryId();

	void Complete(IIndexNodeQueryResult result);

	void Failed(Exception exception);

	void Free();

	void QueuedForExecution();

	void SendToIndex();

	void SentToIndex();

	void CallbackReceivedOrTaskFailed();
}
