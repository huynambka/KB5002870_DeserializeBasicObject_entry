using System;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal abstract class AbstractReliabilityMonitor
{
	protected readonly ScenarioContext scenarioContext;

	internal abstract void Success(LogEvent diagnostics);

	internal abstract void Failure(LogEvent diagnostics, Exception exception);

	internal abstract void Failure(LogEvent diagnostics, ErrorClassification errorClassification);

	internal abstract void LogEvent();

	internal AbstractReliabilityMonitor(ScenarioContext scenarioContext)
	{
		this.scenarioContext = scenarioContext;
	}

	internal virtual void LogTrace(SPLogLevel level, string message, params object[] args)
	{
		Logger.Trace(SPComponentId.Search, level, message, args);
	}

	internal SPOperationId GetSPOperationId()
	{
		if (scenarioContext.SearchOperationType == SearchOperationType.MultiGeoSearch)
		{
			switch (scenarioContext.EvaluationMode)
			{
			case SearchEvaluationMode.QueryEchoing:
				return SPOperationId.Search_MultiGeo_EchoRequest;
			case SearchEvaluationMode.QueryEchoingFull:
				return SPOperationId.Search_MultiGeo_FullEchoRequest;
			case SearchEvaluationMode.QueryExtendedEchoing:
				return SPOperationId.Search_MultiGeo_ExtendedEchoRequest;
			case SearchEvaluationMode.QueryExtendedEchoingFull:
				return SPOperationId.Search_MultiGeo_FullExtendedEchoRequest;
			case SearchEvaluationMode.QueryForwarding:
				return SPOperationId.Search_MultiGeo_ForwardedRequest;
			}
		}
		if (scenarioContext.SearchOperationType == SearchOperationType.UnifiedOneDriveSearch)
		{
			switch (scenarioContext.EvaluationMode)
			{
			case SearchEvaluationMode.QueryEchoingFull:
				return SPOperationId.Search_SubstrateSearch_FullEchoRequest;
			case SearchEvaluationMode.QueryForwarding:
				return SPOperationId.Search_SubstrateSearch_ForwardedRequest;
			}
		}
		if (scenarioContext.SearchOperationType == SearchOperationType.TenantShardSearch)
		{
			switch (scenarioContext.EvaluationMode)
			{
			case SearchEvaluationMode.QueryEchoingFull:
				return SPOperationId.Search_TenantShardSearch_FullEchoRequest;
			case SearchEvaluationMode.QueryExtendedEchoingFull:
				return SPOperationId.Search_TenantShardSearch_FullExtendedEchoRequest;
			case SearchEvaluationMode.QueryForwarding:
				return SPOperationId.Search_TenantShardSearch_ForwardedRequest;
			}
		}
		if (scenarioContext.SearchOperationType == SearchOperationType.SpHomeSearch)
		{
			switch (scenarioContext.EvaluationMode)
			{
			case SearchEvaluationMode.QueryEchoingFull:
				return SPOperationId.Search_SpHomeSearch_FullEchoRequest;
			case SearchEvaluationMode.QueryForwarding:
				return SPOperationId.Search_SpHomeSearch_ForwardedRequest;
			}
		}
		if (scenarioContext.SearchOperationType == SearchOperationType.PersonalRelevanceContext)
		{
			switch (scenarioContext.EvaluationMode)
			{
			case SearchEvaluationMode.QueryEchoingFull:
				return SPOperationId.Search_PersonalRelevance_FullEchoRequest;
			case SearchEvaluationMode.QueryForwarding:
				return SPOperationId.Search_PersonalRelevance_ForwardedRequest;
			}
		}
		return SPOperationId.Search_Default_Default;
	}

	internal SPFeatureId GetSPFeatureId()
	{
		if (scenarioContext.SearchOperationType == SearchOperationType.MultiGeoSearch)
		{
			return SPFeatureId.Search_MultiGeo;
		}
		if (scenarioContext.SearchOperationType == SearchOperationType.UnifiedOneDriveSearch)
		{
			return SPFeatureId.Search_SubstrateSearch;
		}
		if (scenarioContext.SearchOperationType == SearchOperationType.TenantShardSearch)
		{
			return SPFeatureId.Search_TenantShardSearch;
		}
		if (scenarioContext.SearchOperationType == SearchOperationType.SpHomeSearch)
		{
			return SPFeatureId.Search_SpHomeSearch;
		}
		if (scenarioContext.SearchOperationType == SearchOperationType.PersonalRelevanceContext)
		{
			return SPFeatureId.Search_PersonalRelevance;
		}
		return SPFeatureId.Search_Default;
	}
}
