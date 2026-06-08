using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SubstrateSearchMonitor : AbstractReliabilityMonitor
{
	private readonly IncomingRequestQosEvent substrateSearchQosEvent;

	public SubstrateSearchMonitor(ScenarioContext scenarioContext)
		: base(scenarioContext)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		SPOperationId sPOperationId = GetSPOperationId();
		NullableEnum val = NullableEnum.op_Implicit((Enum)sPOperationId);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)SPComponentId.Search);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)SPFeatureId.Search_SubstrateSearch);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)SPPropertyId.Search);
		NullableEnum val6 = NullableEnum.op_Implicit((Enum)null);
		string clientType = scenarioContext.ClientType;
		substrateSearchQosEvent = new IncomingRequestQosEvent(val, val2, val3, val4, val5, val6, true, clientType, scenarioContext.SpSiteSubscriptionId, ULS.CorrelationGetVisibleID());
	}

	internal override void Success(LogEvent diagnostics)
	{
		((QosEventBase)substrateSearchQosEvent).SetResult((QosErrorType)0, string.Empty, 0, diagnostics.ToString());
		((QosEventBase)substrateSearchQosEvent).LatencyMs = Convert.ToInt32(diagnostics.QueryEnd2EndLatency);
	}

	internal override void Failure(LogEvent diagnostics, Exception exception)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ErrorMetadata errorMetadata = ExceptionHelper.BuildErrorMetadata(exception, diagnostics);
		((QosEventBase)substrateSearchQosEvent).SetResult(errorMetadata.ErrorType, errorMetadata.ErrorCode, 0, diagnostics.ToString());
		((QosEventBase)substrateSearchQosEvent).LatencyMs = Convert.ToInt32(diagnostics.QueryEnd2EndLatency);
	}

	internal override void Failure(LogEvent diagnostics, ErrorClassification errorClassification)
	{
		throw new NotImplementedException();
	}

	internal override void LogEvent()
	{
		Logger.LogEvent(substrateSearchQosEvent);
	}
}
