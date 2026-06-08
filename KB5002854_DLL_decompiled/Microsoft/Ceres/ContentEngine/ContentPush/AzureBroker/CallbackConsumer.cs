using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.ContentEngine.Services.SubmissionService;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal class CallbackConsumer
{
	private sealed class FlowMutexClass
	{
	}

	private readonly Guid flowId;

	private readonly FlowMutexClass flowMutex;

	private readonly IContentIntegrationEngine localEngine;

	private readonly ConcurrentDictionary<long, AzureFeedingItem> outstandingItems;

	private readonly PerformanceCountedQueue<AzureFeedingItem> feedingCompletedItems;

	private readonly CancellationToken token;

	private bool flowStopped;

	public bool FlowStopped
	{
		get
		{
			lock (flowMutex)
			{
				return flowStopped;
			}
		}
		set
		{
			lock (flowMutex)
			{
				flowStopped = value;
			}
		}
	}

	public CallbackConsumer(Guid flowId, IContentIntegrationEngine localEngine, PerformanceCountedQueue<AzureFeedingItem> feedingCompletedItems, ConcurrentDictionary<long, AzureFeedingItem> outstandingItems, CancellationToken token)
	{
		this.flowId = flowId;
		this.localEngine = localEngine;
		this.feedingCompletedItems = feedingCompletedItems;
		this.token = token;
		this.outstandingItems = outstandingItems;
		flowMutex = new FlowMutexClass();
	}

	internal void ConsumeCallbacks()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Invalid comparison between Unknown and I4
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		if (feedingCompletedItems.IsAddingCompleted)
		{
			throw new OperationCanceledException("queue closed");
		}
		if (FlowStopped)
		{
			foreach (KeyValuePair<long, AzureFeedingItem> outstandingItem in outstandingItems)
			{
				Callback val = new Callback((CallbackType)1, outstandingItem.Key, outstandingItem.Key, "NA");
				val.TransienceLevel = (TransienceLevel)1;
				Callback val2 = val;
				val2.AddError("Flow has stopped");
				outstandingItem.Value.Callback = val2;
				feedingCompletedItems.Add(outstandingItem.Value, token);
			}
			throw new OperationCanceledException("flow stopped");
		}
		Callback val3 = localEngine.TakeCallback(flowId);
		try
		{
			if (val3.CorrelationId.HasValue)
			{
				ULS.CorrelationStart(val3.CorrelationId.Value);
			}
			for (long num = val3.StartOperationId; num <= val3.EndOperationId; num++)
			{
				if (!outstandingItems.TryRemove(num, out var value))
				{
					string text = $"Azure Broker: Could not get outstanding item for operation id {num} on flow {flowId}. It came back from flow with status: {val3.CallbackType}.";
					ULS.SendTraceTag(7174282u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, text);
					throw new InternalConsistencyException(text);
				}
				ULSTraceLevel val4 = (ULSTraceLevel)(((int)val3.CallbackType == 1) ? 15 : 50);
				ULS.SendTraceTag(7174281u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, val4, "Azure Broker: Callback {0} from {1} for {2} version {3}. Timing[ms]: {4} Subtimings[ms]: {5}", new object[6]
				{
					val3.CallbackType,
					(val3.SourceOperator == null) ? "(null)" : val3.SourceOperator.Replace("/", "_"),
					value.DocumentId,
					value.Version,
					(val3.FlowTimings != null) ? (val3.FlowTimings.EndTime - val3.FlowTimings.StartTime).TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture) : "NA",
					(val3.FlowTimings != null && val3.FlowTimings.SubTimings != null) ? string.Join(",", val3.FlowTimings.SubTimings.Select((KeyValuePair<string, TimeStampManager> x) => string.Format("{0}: {1}", x.Key.Replace("/", "_"), (x.Value.EndTime - x.Value.StartTime).TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture)))) : "NA"
				});
				value.Callback = val3;
				feedingCompletedItems.Add(value, token);
			}
		}
		finally
		{
			if (val3.CorrelationId.HasValue)
			{
				ULS.CorrelationEnd();
			}
		}
	}
}
