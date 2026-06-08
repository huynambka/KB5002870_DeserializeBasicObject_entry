using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal class FlowManager
{
	internal readonly List<FlowInstance> ActiveFlows = new List<FlowInstance>();

	internal int ActiveFlowCount => ActiveFlows.Count;

	internal FlowManager(int flowInstances, string flowName, IContentIntegrationEngine localEngine, FlowEvaluationConfig flowEvaluationConfig, PerformanceCountedQueue<AzureFeedingItem> inputQueue, PerformanceCountedQueue<AzureFeedingItem> outputQueue, TaskScheduler scheduler, bool startTasks)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(5824900u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker: Flow Manager for flow {0} will attempt to start {1} flows with profiling mode {2}.", new object[3] { flowName, flowInstances, flowEvaluationConfig.ProfilingMode });
		for (int i = 0; i < flowInstances; i++)
		{
			ActiveFlows.Add(new FlowInstance(flowName, i, flowEvaluationConfig, localEngine, outputQueue, inputQueue, scheduler, startTasks));
		}
	}
}
