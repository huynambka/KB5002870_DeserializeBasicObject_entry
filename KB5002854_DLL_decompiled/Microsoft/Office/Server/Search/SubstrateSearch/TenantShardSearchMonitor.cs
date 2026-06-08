using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class TenantShardSearchMonitor : AbstractReliabilityMonitor
{
	private readonly IncomingRequestQosEvent tenantShardSearchQosEvent;

	private readonly OnBehalfOfRequestQosEvent xapQosEvent;

	private readonly OnBehalfOfRequestQosEvent apiQosEvent;

	internal TenantShardSearchMonitor(ScenarioContext scenarioContext)
		: base(scenarioContext)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		SPOperationId sPOperationId = GetSPOperationId();
		SPOperationId sPOperationId2 = TransferOperationToXapOperation(sPOperationId);
		SPOperationId sPOperationId3 = TransferOperationToApiOperation(sPOperationId);
		NullableEnum val = NullableEnum.op_Implicit((Enum)sPOperationId);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)SPComponentId.Search);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)SPFeatureId.Search_TenantShardSearch);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)SPPropertyId.Search);
		NullableEnum val6 = NullableEnum.op_Implicit((Enum)null);
		string clientType = scenarioContext.ClientType;
		tenantShardSearchQosEvent = new IncomingRequestQosEvent(val, val2, val3, val4, val5, val6, true, clientType, scenarioContext.SpSiteSubscriptionId, ULS.CorrelationGetVisibleID());
		NullableEnum val7 = NullableEnum.op_Implicit((Enum)sPOperationId2);
		NullableEnum val8 = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val9 = NullableEnum.op_Implicit((Enum)SPComponentId.Search);
		NullableEnum val10 = NullableEnum.op_Implicit((Enum)SPFeatureId.Search_TenantShardSearch);
		NullableEnum val11 = NullableEnum.op_Implicit((Enum)SPPropertyId.Search);
		NullableEnum val12 = NullableEnum.op_Implicit((Enum)SPPropertyId.SubstrateSearch);
		xapQosEvent = new OnBehalfOfRequestQosEvent(val7, val8, val9, val10, val11, NullableEnum.op_Implicit((Enum)sPOperationId), val12, true, (string)null, (string)null, (string)null, scenarioContext.SpSiteSubscriptionId, ULS.CorrelationGetVisibleID());
		NullableEnum val13 = NullableEnum.op_Implicit((Enum)sPOperationId3);
		NullableEnum val14 = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val15 = NullableEnum.op_Implicit((Enum)SPComponentId.Search);
		NullableEnum val16 = NullableEnum.op_Implicit((Enum)SPFeatureId.Search_TenantShardSearch);
		NullableEnum val17 = NullableEnum.op_Implicit((Enum)SPPropertyId.Search);
		NullableEnum val18 = NullableEnum.op_Implicit((Enum)SPPropertyId.SubstrateSearch);
		apiQosEvent = new OnBehalfOfRequestQosEvent(val13, val14, val15, val16, val17, NullableEnum.op_Implicit((Enum)sPOperationId), val18, true, (string)null, (string)null, (string)null, scenarioContext.SpSiteSubscriptionId, ULS.CorrelationGetVisibleID());
	}

	internal override void Success(LogEvent telemetry)
	{
		((QosEventBase)tenantShardSearchQosEvent).SetResult((QosErrorType)0, string.Empty, 0, telemetry.ToString());
		((QosEventBase)tenantShardSearchQosEvent).LatencyMs = Convert.ToInt32(telemetry.QueryEnd2EndLatency);
		((QosEventBase)xapQosEvent).SetResult((QosErrorType)0, string.Empty, 0, telemetry.ToString());
		((QosEventBase)xapQosEvent).LatencyMs = telemetry.MultiGeoXapEnd2EndLatency;
		((QosEventBase)apiQosEvent).SetResult((QosErrorType)0, string.Empty, 0, telemetry.ToString());
		((QosEventBase)apiQosEvent).LatencyMs = Convert.ToInt32(telemetry.MultiGeoHeaderEnd2EndLatency);
	}

	internal override void Failure(LogEvent telemetry, Exception e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		ErrorMetadata errorMetadata = ExceptionHelper.BuildErrorMetadata(e, telemetry);
		((QosEventBase)tenantShardSearchQosEvent).SetResult(errorMetadata.ErrorType, errorMetadata.ErrorCode, 0, telemetry.ToString());
		((QosEventBase)tenantShardSearchQosEvent).LatencyMs = Convert.ToInt32(telemetry.QueryEnd2EndLatency);
		((QosEventBase)xapQosEvent).SetResult(errorMetadata.ErrorType, errorMetadata.ErrorCode, 0, telemetry.ToString());
		((QosEventBase)xapQosEvent).LatencyMs = telemetry.MultiGeoXapEnd2EndLatency;
		((QosEventBase)apiQosEvent).SetResult((QosErrorType)0, string.Empty, 0, telemetry.ToString());
		((QosEventBase)apiQosEvent).LatencyMs = Convert.ToInt32(telemetry.MultiGeoHeaderEnd2EndLatency);
		telemetry.QueryDetailedErrorLevel = "Error";
		telemetry.QueryDetailedErrorCode = errorMetadata.ErrorCode;
		telemetry.QueryDetailedErrorToken = errorMetadata.DetailedErrorCode;
	}

	internal override void Failure(LogEvent diagnostics, ErrorClassification errorClassification)
	{
		throw new NotImplementedException();
	}

	internal override void LogEvent()
	{
		Logger.LogEvent(tenantShardSearchQosEvent);
		Logger.LogEvent(xapQosEvent);
		Logger.LogEvent(apiQosEvent);
	}

	private static SPOperationId TransferOperationToXapOperation(SPOperationId operation)
	{
		return operation switch
		{
			SPOperationId.Search_TenantShardSearch_FullExtendedEchoRequest => SPOperationId.Search_TenantShardSearch_XapFullExtendedEchoRequest, 
			SPOperationId.Search_TenantShardSearch_FullEchoRequest => SPOperationId.Search_TenantShardSearch_XapFullEchoRequest, 
			SPOperationId.Search_TenantShardSearch_ForwardedRequest => SPOperationId.Search_TenantShardSearch_XapForwardedRequest, 
			_ => SPOperationId.Search_TenantShardSearch_Default, 
		};
	}

	private static SPOperationId TransferOperationToApiOperation(SPOperationId operation)
	{
		return operation switch
		{
			SPOperationId.Search_TenantShardSearch_FullExtendedEchoRequest => SPOperationId.Search_TenantShardSearch_ApiFullExtendedEchoRequest, 
			SPOperationId.Search_TenantShardSearch_FullEchoRequest => SPOperationId.Search_TenantShardSearch_ApiFullEchoRequest, 
			SPOperationId.Search_TenantShardSearch_ForwardedRequest => SPOperationId.Search_TenantShardSearch_ApiForwardedRequest, 
			_ => SPOperationId.Search_TenantShardSearch_Default, 
		};
	}
}
