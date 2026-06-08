using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class HttpRequestMonitor : AbstractReliabilityMonitor
{
	private readonly OutgoingRequestQosEvent httpWebRequestQoS;

	internal HttpRequestMonitor(ScenarioContext context)
		: base(context)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		SPOperationId sPOperationId = GetSPOperationId();
		SPFeatureId sPFeatureId = GetSPFeatureId();
		NullableEnum val = NullableEnum.op_Implicit((Enum)sPOperationId);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)SPComponentId.Search);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)sPFeatureId);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)SPPropertyId.Search);
		NullableEnum val6 = NullableEnum.op_Implicit((Enum)SPPropertyId.SubstrateSearch);
		NullableEnum val7 = NullableEnum.op_Implicit((Enum)sPOperationId);
		string clientType = scenarioContext.ClientType;
		httpWebRequestQoS = new OutgoingRequestQosEvent(val, val2, val3, val4, val5, val7, val6, true, clientType, scenarioContext.SpSiteSubscriptionId, ULS.CorrelationGetVisibleID());
	}

	internal override void Success(LogEvent telemetry)
	{
		((QosEventBase)httpWebRequestQoS).SetResult((QosErrorType)0, string.Empty, 0, telemetry.ToString());
		((QosEventBase)httpWebRequestQoS).LatencyMs = Convert.ToInt32(telemetry.HttpLatency);
	}

	internal override void Failure(LogEvent telemetry, Exception exception)
	{
		((QosEventBase)httpWebRequestQoS).SetResult((QosErrorType)2, telemetry.HttpWebExceptionErrorDetail, 0, telemetry.ToString());
		((QosEventBase)httpWebRequestQoS).LatencyMs = Convert.ToInt32(telemetry.HttpLatency);
	}

	internal override void Failure(LogEvent diagnostics, ErrorClassification errorClassification)
	{
		throw new NotImplementedException();
	}

	internal override void LogEvent()
	{
		Logger.LogEvent(httpWebRequestQoS);
	}
}
