using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class EstsAuthenticationMonitor : AbstractReliabilityMonitor
{
	private readonly OutgoingRequestQosEvent outgoingQosRequest;

	internal EstsAuthenticationMonitor(ScenarioContext context)
		: base(context)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		SPFeatureId sPFeatureId = GetSPFeatureId();
		SPOperationId sPOperationId = GetSPOperationId();
		SPOperationId estsOperationFromFeature = GetEstsOperationFromFeature(sPFeatureId);
		NullableEnum val = NullableEnum.op_Implicit((Enum)estsOperationFromFeature);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)SPComponentId.Search);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)sPFeatureId);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)SPPropertyId.Search);
		NullableEnum val6 = NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint);
		NullableEnum val7 = NullableEnum.op_Implicit((Enum)sPOperationId);
		string clientType = context.ClientType;
		outgoingQosRequest = new OutgoingRequestQosEvent(val, val2, val3, val4, val5, val7, val6, false, clientType, context.SpSiteSubscriptionId, ULS.CorrelationGetVisibleID());
	}

	internal override void Success(LogEvent diagnostics)
	{
		((QosEventBase)outgoingQosRequest).SetResult((QosErrorType)0, ErrorClassification.Success.ToString(), 0, (string)null);
		((QosEventBase)outgoingQosRequest).LatencyMs = Convert.ToInt32(diagnostics.AuthTokenLatency);
	}

	internal override void Failure(LogEvent diagnostics, Exception e)
	{
		throw new NotImplementedException();
	}

	internal override void Failure(LogEvent diagnostics, ErrorClassification errorClassification)
	{
		((QosEventBase)outgoingQosRequest).SetResult((QosErrorType)2, errorClassification.ToString(), 0, (string)null);
		((QosEventBase)outgoingQosRequest).LatencyMs = Convert.ToInt32(diagnostics.AuthTokenLatency);
	}

	internal override void LogEvent()
	{
		Logger.LogEvent(outgoingQosRequest);
	}

	private static SPOperationId GetEstsOperationFromFeature(SPFeatureId feature)
	{
		return feature switch
		{
			SPFeatureId.Search_MultiGeo => SPOperationId.Search_MultiGeo_EstsAuth, 
			SPFeatureId.Search_SubstrateSearch => SPOperationId.Search_SubstrateSearch_EstsAuth, 
			SPFeatureId.Search_TenantShardSearch => SPOperationId.Search_TenantShardSearch_EstsAuth, 
			SPFeatureId.Search_SpHomeSearch => SPOperationId.Search_SpHomeSearch_EstsAuth, 
			_ => SPOperationId.Search_Default_Default, 
		};
	}
}
