using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class SearchExecutorMonitor
{
	private readonly IncomingRequestQosEvent qosEvent;

	internal SearchExecutorMonitor(SPOperationId operation, Guid siteSubscriptionId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		NullableEnum val = NullableEnum.op_Implicit((Enum)operation);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)SPComponentId.Search);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)SPFeatureId.Search_Executor);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)SPPropertyId.Search);
		NullableEnum val6 = NullableEnum.op_Implicit((Enum)null);
		string empty = string.Empty;
		qosEvent = new IncomingRequestQosEvent(val, val2, val3, val4, val5, val6, true, empty, siteSubscriptionId, ULS.CorrelationGetVisibleID());
	}

	internal void Success(long latency)
	{
		((QosEventBase)qosEvent).SetResult((QosErrorType)0, string.Empty, 0, (string)null);
		((QosEventBase)qosEvent).LatencyMs = (int)latency;
		LogEvent();
	}

	internal void Failure(long latency, Exception e)
	{
		string text = string.Empty;
		if (e != null)
		{
			text = e.GetType().ToString();
		}
		((QosEventBase)qosEvent).SetResult((QosErrorType)2, text, 0, (string)null);
		((QosEventBase)qosEvent).LatencyMs = (int)latency;
		LogEvent();
	}

	private void LogEvent()
	{
		SearchCilLogger.LogEvent(qosEvent);
	}
}
