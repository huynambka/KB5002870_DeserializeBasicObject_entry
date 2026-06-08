using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.Evaluation.Services.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal class AzureBrokerConfiguration
{
	private static readonly FlowErrorConfig ErrorConfig = new FlowErrorConfig((ErrorHandlingMode)3, (string)null, (string)null, new string[0]);

	internal string SystemIdentifier { get; private set; }

	internal string ConstellationIdentifier { get; private set; }

	internal string ContentFarmIdentifier { get; private set; }

	internal IAzureBackendApi BackendApi { get; private set; }

	internal int FlowInstances { get; private set; }

	internal string FlowName { get; private set; }

	internal IContentIntegrationEngine LocalEngine { get; private set; }

	internal FlowEvaluationConfig EvaluationConfig { get; private set; }

	internal bool StartTimer { get; private set; }

	internal int MaxAgeBeforeRenewal { get; private set; }

	internal int NumGetWorkThreads { get; private set; }

	internal int NumSendUpdateThreads { get; private set; }

	internal int StatusUpdateMaxBatchSize { get; private set; }

	public int MaxWorkItemsToRead { get; private set; }

	internal static FlowEvaluationConfig CreateDefaultEvaluationConfig()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		FlowEvaluationConfig val = new FlowEvaluationConfig();
		val.WaitFor = false;
		val.UseCallbacks = true;
		val.NodeSet = null;
		val.ErrorConfig = ErrorConfig;
		val.FlowProperties = new Dictionary<string, string>();
		val.AbortIfInactive = false;
		EvaluationTraceConfig val2 = new EvaluationTraceConfig();
		val2.CaptureTime = true;
		val2.FieldsToReport = new List<string> { "url", "id" };
		val.EvaluationTraceConfig = val2;
		return val;
	}

	internal AzureBrokerConfiguration(IAzureBackendApi backendApi, string contentFarmIdentifier, string systemIdentifier, string constellationId, FlowEvaluationConfig evaluationConfig, IContentIntegrationEngine localEngine, string flowName, int flowInstances, int maxAgeBeforeRenewal, int numGetWorkThreads, int numSendUpdateThreads, int statusUpdateMaxBatchSize, int maxWorkItemsToRead = 300, bool startTimer = true, bool profileFlows = false)
	{
		MaxAgeBeforeRenewal = maxAgeBeforeRenewal;
		StartTimer = startTimer;
		FlowInstances = flowInstances;
		FlowName = flowName;
		LocalEngine = localEngine;
		EvaluationConfig = evaluationConfig;
		if (profileFlows)
		{
			EvaluationConfig.ProfilingMode = (ProfilingMode)3;
		}
		ContentFarmIdentifier = contentFarmIdentifier;
		SystemIdentifier = systemIdentifier;
		ConstellationIdentifier = constellationId;
		BackendApi = backendApi;
		NumGetWorkThreads = numGetWorkThreads;
		NumSendUpdateThreads = numSendUpdateThreads;
		StatusUpdateMaxBatchSize = statusUpdateMaxBatchSize;
		MaxWorkItemsToRead = maxWorkItemsToRead;
	}
}
