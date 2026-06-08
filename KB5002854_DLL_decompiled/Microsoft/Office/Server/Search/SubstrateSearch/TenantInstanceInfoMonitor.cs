using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class TenantInstanceInfoMonitor : AbstractReliabilityMonitor
{
	private readonly OutgoingRequestQosEvent outgoingQosRequest;

	internal TenantInstanceInfoMonitor(ScenarioContext context)
		: base(context)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		NullableEnum val = NullableEnum.op_Implicit((Enum)SPOperationId.Search_MultiGeo_TenantInstanceInfo);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)SPComponentId.Search);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)SPFeatureId.Search_MultiGeo);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)SPPropertyId.Search);
		NullableEnum val6 = NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint);
		NullableEnum val7 = NullableEnum.op_Implicit((Enum)SPOperationId.Search_MultiGeo_SSAProxyClientE2E);
		string clientType = context.ClientType;
		outgoingQosRequest = new OutgoingRequestQosEvent(val, val2, val3, val4, val5, val7, val6, false, clientType, context.SpSiteSubscriptionId, ULS.CorrelationGetVisibleID());
	}

	internal override void Success(LogEvent diagnostics)
	{
		((QosEventBase)outgoingQosRequest).SetResult((QosErrorType)0, ErrorClassification.Success.ToString(), 0, (string)null);
		((QosEventBase)outgoingQosRequest).LatencyMs = Convert.ToInt32(diagnostics.TenantPortalsFetchLatency);
	}

	internal override void Failure(LogEvent diagnostics, Exception e)
	{
		throw new NotImplementedException();
	}

	internal override void Failure(LogEvent diagnostics, ErrorClassification errorClassification)
	{
		((QosEventBase)outgoingQosRequest).SetResult((QosErrorType)2, errorClassification.ToString(), 0, (string)null);
		((QosEventBase)outgoingQosRequest).LatencyMs = Convert.ToInt32(diagnostics.TenantPortalsFetchLatency);
	}

	internal override void LogEvent()
	{
		Logger.LogEvent(outgoingQosRequest);
	}
}
