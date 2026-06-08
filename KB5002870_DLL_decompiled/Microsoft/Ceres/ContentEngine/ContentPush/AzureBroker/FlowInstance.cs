using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Services;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal class FlowInstance
{
	private long sequenceId = 1L;

	private readonly IContentIntegrationEngine localEngine;

	private ConcurrentDictionary<long, AzureFeedingItem> outstandingItems;

	private readonly PerformanceCountedQueue<AzureFeedingItem> feedingCompletedItems;

	private readonly PerformanceCountedQueue<AzureFeedingItem> readyItems;

	private readonly FlowEvaluationConfig flowConfig;

	private readonly string flowName;

	private readonly TaskScheduler scheduler;

	private CallbackConsumer consumer;

	private readonly bool startTasks;

	private readonly int instanceId;

	private int totalRetryCount;

	private readonly TimeSpan profilingDataRefreshInterval = TimeSpan.FromMinutes(5.0);

	private DateTime lastProfilingDataRefresh;

	internal Guid FlowIdentifier => ExecutionInfo.FlowIdentifier;

	internal ConcurrentDictionary<long, AzureFeedingItem> OutstandingItems => outstandingItems;

	private FlowExecutionInfo ExecutionInfo { get; set; }

	internal CallbackConsumer Consumer => consumer;

	internal EvaluationState FlowState
	{
		get
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Invalid comparison between Unknown and I4
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Invalid comparison between Unknown and I4
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			FlowExecutionInfo executionInfo = ExecutionInfo;
			if ((int)executionInfo.State == 10 || (int)executionInfo.State == 8 || (int)executionInfo.State == 6)
			{
				return executionInfo.State;
			}
			if ((int)flowConfig.ProfilingMode == 3 && DateTime.UtcNow > lastProfilingDataRefresh + profilingDataRefreshInterval)
			{
				ExecutionInfo = localEngine.RefreshForProfilingData(executionInfo.FlowIdentifier);
				lastProfilingDataRefresh = DateTime.UtcNow;
				ULS.SendTraceTag(18952547u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker: Profiling data for flow {0} ([OperatorName;TotalTime;Operations;Avg;Min;Max;Last]): {1}", new object[2]
				{
					ExecutionInfo.FlowIdentifier,
					string.Join(",", from x in ExecutionInfo.ProfilingData.OperatorProfilingData
						where x.Operations > 0 && x.TotalTimeMillis > 0.0
						orderby x.TotalTimeMillis descending
						select $"[{x.OperatorName.Replace('/', '_')};{x.TotalTimeMillis};{x.Operations};{x.TotalTimeMillis / (double)x.Operations:0.####};{x.MinimumTimeMillis};{x.MaximumTimeMillis};{x.LastTimeMillis}]")
				});
			}
			else
			{
				ExecutionInfo = localEngine.Refresh(executionInfo.FlowIdentifier);
			}
			return ExecutionInfo.State;
		}
	}

	internal FlowInstance(string flowName, int instanceId, FlowEvaluationConfig flowConfig, IContentIntegrationEngine localEngine, PerformanceCountedQueue<AzureFeedingItem> completedItems, PerformanceCountedQueue<AzureFeedingItem> readyItems, TaskScheduler scheduler, bool startTasks)
	{
		this.instanceId = instanceId;
		this.flowName = flowName;
		this.flowConfig = flowConfig;
		this.localEngine = localEngine;
		feedingCompletedItems = completedItems;
		this.readyItems = readyItems;
		this.scheduler = scheduler;
		outstandingItems = new ConcurrentDictionary<long, AzureFeedingItem>();
		this.startTasks = startTasks;
		if (startTasks)
		{
			scheduler.RunActionInLoop(PushWork, "PushWork_" + flowName + "#" + instanceId);
		}
	}

	internal void StartFlow()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		totalRetryCount = 0;
		scheduler.Token.ThrowIfCancellationRequested();
		if (consumer != null)
		{
			consumer.FlowStopped = true;
			consumer = null;
			outstandingItems = new ConcurrentDictionary<long, AzureFeedingItem>();
			sequenceId = 1L;
		}
		ExecutionInfo = localEngine.ExecuteFlow(flowName, flowConfig);
		if ((int)ExecutionInfo.State != 4)
		{
			ULS.SendTraceTag(7174283u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker: Flow {0} instance {1} id {2} failed to start: {3}", new object[4] { flowName, instanceId, ExecutionInfo.FlowIdentifier, ExecutionInfo.FailMessage });
		}
		else
		{
			ULS.SendTraceTag(7174284u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker: Flow {0} instance {1} id {2} successfully started.", new object[3] { flowName, instanceId, ExecutionInfo.FlowIdentifier });
			consumer = new CallbackConsumer(ExecutionInfo.FlowIdentifier, localEngine, feedingCompletedItems, outstandingItems, scheduler.Token);
			if (startTasks)
			{
				scheduler.RunActionInLoop(consumer.ConsumeCallbacks, "CallbackConsumer_" + ExecutionInfo.Name + "#" + instanceId + "_" + ExecutionInfo.FlowIdentifier);
			}
		}
		Guid flowId = ExecutionInfo.FlowIdentifier;
		scheduler.Token.Register(delegate
		{
			localEngine.AbortFlow(flowId);
		});
	}

	internal void PushWork()
	{
		if (readyItems.IsCompleted)
		{
			throw new OperationCanceledException("queue closed");
		}
		CheckAndFixFlow();
		AzureFeedingItem azureFeedingItem = readyItems.Take(scheduler.Token);
		try
		{
			ULS.CorrelationStart(azureFeedingItem.CorrelationId);
			PushItem(azureFeedingItem);
		}
		finally
		{
			ULS.CorrelationEnd();
		}
	}

	private void PushItem(AzureFeedingItem item)
	{
		FeedingDocument val = item.ToFeedingDocument();
		item.SequenceId = sequenceId;
		outstandingItems[sequenceId] = item;
		do
		{
			if (DateTime.UtcNow > item.Deadline)
			{
				if (!outstandingItems.TryRemove(item.SequenceId, out var _))
				{
					ULS.SendTraceTag(18741335u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker: Failed to remove document {0} from outstanding items in flow {1}", new object[2] { item.DocumentId, ExecutionInfo.FlowIdentifier });
				}
				ULS.SendTraceTag(18741336u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker: Not submitting document {0} version {1} to flow {2}, deadline is: {3}.", new object[4]
				{
					item.DocumentId,
					item.Version,
					ExecutionInfo.FlowIdentifier,
					item.Deadline.ToString("u", CultureInfo.InvariantCulture)
				});
				break;
			}
			long num = localEngine.Submit(ExecutionInfo.FlowIdentifier, ExecutionInfo.SingleInput, val, TimeSpan.FromMilliseconds(10000.0));
			if (num >= 0)
			{
				sequenceId++;
				break;
			}
			ULS.SendTraceTag(8443588u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker: Failed to submit document {0} version {1} with sequence {2} to flow {3}. Queue size is: {4}. Number of outstanding items: {5}. First 50 items: {6}", new object[7]
			{
				item.DocumentId,
				item.Version,
				item.SequenceId,
				ExecutionInfo.FlowIdentifier,
				-num,
				outstandingItems.Count,
				string.Join(",", from x in outstandingItems.Take(50)
					select $"{x.Value.DocumentId}v{x.Value.Version}")
			});
			scheduler.Token.ThrowIfCancellationRequested();
			totalRetryCount++;
		}
		while (!CheckAndFixFlow());
	}

	private bool CheckAndFixFlow()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if (ExecutionInfo == null || (int)FlowState != 4)
		{
			StartFlow();
			if (ExecutionInfo == null || (int)FlowState != 4)
			{
				throw new InvalidOperationException("Failed to start flow");
			}
			return true;
		}
		return false;
	}
}
