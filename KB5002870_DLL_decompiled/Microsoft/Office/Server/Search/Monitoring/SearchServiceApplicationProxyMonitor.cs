using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class SearchServiceApplicationProxyMonitor
{
	private readonly IncomingRequestQosEvent qosEvent;

	internal SearchServiceApplicationProxyMonitor(SearchServiceLogEvent logEvent)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		NullableEnum val = NullableEnum.op_Implicit((Enum)TransferToServiceProxyOperation(logEvent.OperationType));
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)SPComponentId.Search);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)SPFeatureId.Search_ServiceApplicationProxy);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)SPPropertyId.Search);
		NullableEnum val6 = NullableEnum.op_Implicit((Enum)null);
		string clientType = logEvent.ClientType;
		qosEvent = new IncomingRequestQosEvent(val, val2, val3, val4, val5, val6, true, clientType, logEvent.SiteSubscriptionId, ULS.CorrelationGetVisibleID());
	}

	internal void Success(SearchServiceLogEvent logEvent)
	{
		if (logEvent.IsPartial || logEvent.IsFallbackQuery)
		{
			((QosEventBase)qosEvent).SetResult((QosErrorType)1, "Partial", 0, logEvent.ToString());
		}
		else
		{
			((QosEventBase)qosEvent).SetResult((QosErrorType)0, string.Empty, 0, logEvent.ToString());
		}
		((QosEventBase)qosEvent).LatencyMs = Convert.ToInt32(logEvent.SSAProxyLatency);
	}

	internal void Failure(SearchServiceLogEvent logEvent, Exception e)
	{
		logEvent.Exception = e.GetType().ToString();
		logEvent.ExceptionMessage = e.Message;
		((QosEventBase)qosEvent).SetResult((QosErrorType)2, logEvent.Exception, 0, logEvent.ToString());
		((QosEventBase)qosEvent).LatencyMs = Convert.ToInt32(logEvent.SSAProxyLatency);
	}

	internal void LogEvent()
	{
		SearchCilLogger.LogEvent(qosEvent);
	}

	private static SPOperationId TransferToServiceProxyOperation(SearchServiceProxyOperation operationType)
	{
		return operationType switch
		{
			SearchServiceProxyOperation.MultiGeoSearch => SPOperationId.Search_ServiceApplicationProxy_MultiGeo, 
			SearchServiceProxyOperation.PersonalRelevanceContext => SPOperationId.Search_ServiceApplicationProxy_PersonalRelevance, 
			SearchServiceProxyOperation.SpHomeSearch => SPOperationId.Search_ServiceApplicationProxy_SPHome, 
			SearchServiceProxyOperation.TenantShardSearch => SPOperationId.Search_ServiceApplicationProxy_TenantShard, 
			SearchServiceProxyOperation.SubstrateSearch => SPOperationId.Search_ServiceApplicationProxy_Substrate, 
			SearchServiceProxyOperation.Local => SPOperationId.Search_ServiceApplicationProxy_Local, 
			SearchServiceProxyOperation.M2N => SPOperationId.Search_ServiceApplicationProxy_M2N, 
			_ => throw new NotSupportedException(operationType.ToString()), 
		};
	}
}
