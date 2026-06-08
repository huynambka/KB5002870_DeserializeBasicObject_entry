using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities.Geneva;

internal static class GenevaLogger
{
	internal static ULSCat GetULSCat()
	{
		return ULSCat.msoulscat_WSS_General;
	}

	internal static void LogEvent(SPOperationId operationId, Guid siteSubscriptionId, int? count = null, string errorInfo = null, string errorCode = null, string callerId = null, SPOperationId parentOperation = SPOperationId.Unknown, EventType eventType = EventType.IncomingRequest, QosErrorType errorType = (QosErrorType)0, SPLogLevel level = SPLogLevel.Information, Guid? correlationId = null)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (operationId == SPOperationId.Unknown)
		{
			return;
		}
		try
		{
			GenevaTag genevaTag = new GenevaTag(operationId);
			if (genevaTag.Operation == SPOperationId.Unknown || genevaTag.Feature == SPFeatureId.Unknown || genevaTag.Component == SPComponentId.Unknown)
			{
				ULS.SendTraceTag(0u, GetULSCat(), ULSTraceLevel.Verbose, "No valid Ids for {0}. Skipped logging.", operationId);
				return;
			}
			switch (eventType)
			{
			case EventType.IncomingRequest:
				LogIncomingEvent(genevaTag.Operation, genevaTag.Feature, genevaTag.Component, errorInfo ?? string.Empty, siteSubscriptionId, count, errorCode, callerId, SPPropertyId.SharePoint, errorType, level, trackDuration: false, correlationId);
				return;
			case EventType.OutgoingRequest:
				LogOutgoingEvent(genevaTag.Operation, genevaTag.Feature, genevaTag.Component, errorInfo ?? string.Empty, siteSubscriptionId, count, errorCode, callerId, parentOperation, errorType, level, trackDuration: false, correlationId);
				return;
			}
			ULS.SendTraceTag(0u, GetULSCat(), ULSTraceLevel.Unexpected, "Can't support eventType {0} for {1}", eventType, genevaTag.Operation);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, GetULSCat(), ULSTraceLevel.Unexpected, "Log {0} failed for {1}", operationId, ex);
		}
	}

	internal static void LogIncomingEvent(SPOperationId operation, SPFeatureId feature, SPComponentId component, string errorInfo, Guid siteSubscriptionId, int? duration = null, string errorCode = null, string callerId = null, SPPropertyId callerProperty = SPPropertyId.SharePoint, QosErrorType errorType = (QosErrorType)1, SPLogLevel level = SPLogLevel.Warning, bool trackDuration = false, Guid? correlationId = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)operation), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)component), NullableEnum.op_Implicit((Enum)feature), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)callerProperty), trackDuration, callerId, siteSubscriptionId, correlationId ?? ULS.CorrelationGetVisibleID());
			if (duration.HasValue)
			{
				((QosEventBase)val).LatencyMs = duration.Value;
			}
			((QosEventBase)val).SetResult(errorType, errorCode ?? null, 0, errorInfo);
			SPLogger.LogEvent(val, level, "LogIncomingEvent", "d:\\dbs\\el\\zlt\\dev\\otools\\inc\\sts\\stsom\\MultiGeo\\Core\\Common\\GenevaWrapper.cs", 214);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, GetULSCat(), ULSTraceLevel.Unexpected, "Log LogIncomingEvent failed for {0}.", ex);
		}
	}

	internal static void LogOutgoingEvent(SPOperationId targetOperation, SPFeatureId feature, SPComponentId component, string errorInfo, Guid siteSubscriptionId, int? duration = null, string errorCode = null, string callerId = null, SPOperationId parentOperation = SPOperationId.Unknown, QosErrorType errorType = (QosErrorType)1, SPLogLevel level = SPLogLevel.Warning, bool trackDuration = false, Guid? correlationId = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			OutgoingRequestQosEvent val = new OutgoingRequestQosEvent(NullableEnum.op_Implicit((Enum)targetOperation), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)component), NullableEnum.op_Implicit((Enum)feature), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)parentOperation), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), trackDuration, callerId, siteSubscriptionId, correlationId ?? ULS.CorrelationGetVisibleID());
			if (duration.HasValue)
			{
				((QosEventBase)val).LatencyMs = duration.Value;
			}
			((QosEventBase)val).SetResult(errorType, errorCode ?? null, 0, errorInfo);
			SPLogger.LogEvent(val, level, "LogOutgoingEvent", "d:\\dbs\\el\\zlt\\dev\\otools\\inc\\sts\\stsom\\MultiGeo\\Core\\Common\\GenevaWrapper.cs", 271);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, GetULSCat(), ULSTraceLevel.Unexpected, "Log qosoutgoing event failed for {0}.", ex);
		}
	}
}
