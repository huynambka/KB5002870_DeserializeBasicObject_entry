using System;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities.Geneva
{
	// Token: 0x020020B9 RID: 8377
	internal static class GenevaLogger
	{
		// Token: 0x06014916 RID: 84246 RVA: 0x007F59B8 File Offset: 0x007F3BB8
		internal static ULSCat GetULSCat()
		{
			return ULSCat.msoulscat_WSS_General;
		}

		// Token: 0x06014917 RID: 84247 RVA: 0x007F59C0 File Offset: 0x007F3BC0
		internal static void LogEvent(SPOperationId operationId, Guid siteSubscriptionId, int? count = null, string errorInfo = null, string errorCode = null, string callerId = null, SPOperationId parentOperation = SPOperationId.Unknown, EventType eventType = EventType.IncomingRequest, QosErrorType errorType = QosErrorType.Success, SPLogLevel level = SPLogLevel.Information, Guid? correlationId = null)
		{
			if (operationId == SPOperationId.Unknown)
			{
				return;
			}
			try
			{
				GenevaTag genevaTag = new GenevaTag(operationId);
				if (genevaTag.Operation == SPOperationId.Unknown || genevaTag.Feature == SPFeatureId.Unknown || genevaTag.Component == SPComponentId.Unknown)
				{
					ULS.SendTraceTag(0U, GenevaLogger.GetULSCat(), ULSTraceLevel.Verbose, "No valid Ids for {0}. Skipped logging.", new object[] { operationId });
				}
				else
				{
					switch (eventType)
					{
					case EventType.IncomingRequest:
						GenevaLogger.LogIncomingEvent(genevaTag.Operation, genevaTag.Feature, genevaTag.Component, errorInfo ?? string.Empty, siteSubscriptionId, count, errorCode, callerId, SPPropertyId.SharePoint, errorType, level, false, correlationId);
						break;
					case EventType.OutgoingRequest:
						GenevaLogger.LogOutgoingEvent(genevaTag.Operation, genevaTag.Feature, genevaTag.Component, errorInfo ?? string.Empty, siteSubscriptionId, count, errorCode, callerId, parentOperation, errorType, level, false, correlationId);
						break;
					default:
						ULS.SendTraceTag(0U, GenevaLogger.GetULSCat(), ULSTraceLevel.Unexpected, "Can't support eventType {0} for {1}", new object[] { eventType, genevaTag.Operation });
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0U, GenevaLogger.GetULSCat(), ULSTraceLevel.Unexpected, "Log {0} failed for {1}", new object[] { operationId, ex });
			}
		}

		// Token: 0x06014918 RID: 84248 RVA: 0x007F5B04 File Offset: 0x007F3D04
		internal static void LogIncomingEvent(SPOperationId operation, SPFeatureId feature, SPComponentId component, string errorInfo, Guid siteSubscriptionId, int? duration = null, string errorCode = null, string callerId = null, SPPropertyId callerProperty = SPPropertyId.SharePoint, QosErrorType errorType = QosErrorType.ExpectedFailure, SPLogLevel level = SPLogLevel.Warning, bool trackDuration = false, Guid? correlationId = null)
		{
			try
			{
				IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(operation, SPScenarioId.SharePoint, component, feature, SPPropertyId.SharePoint, callerProperty, trackDuration, callerId, siteSubscriptionId, correlationId ?? ULS.CorrelationGetVisibleID());
				if (duration != null)
				{
					incomingRequestQosEvent.LatencyMs = duration.Value;
				}
				incomingRequestQosEvent.SetResult(errorType, errorCode ?? null, 0, errorInfo);
				SPLogger.LogEvent(incomingRequestQosEvent, level, "LogIncomingEvent", "d:\\dbs\\el\\zlt\\dev\\otools\\inc\\sts\\stsom\\MultiGeo\\Core\\Common\\GenevaWrapper.cs", 214);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0U, GenevaLogger.GetULSCat(), ULSTraceLevel.Unexpected, "Log LogIncomingEvent failed for {0}.", new object[] { ex });
			}
		}

		// Token: 0x06014919 RID: 84249 RVA: 0x007F5BEC File Offset: 0x007F3DEC
		internal static void LogOutgoingEvent(SPOperationId targetOperation, SPFeatureId feature, SPComponentId component, string errorInfo, Guid siteSubscriptionId, int? duration = null, string errorCode = null, string callerId = null, SPOperationId parentOperation = SPOperationId.Unknown, QosErrorType errorType = QosErrorType.ExpectedFailure, SPLogLevel level = SPLogLevel.Warning, bool trackDuration = false, Guid? correlationId = null)
		{
			try
			{
				OutgoingRequestQosEvent outgoingRequestQosEvent = new OutgoingRequestQosEvent(targetOperation, SPScenarioId.SharePoint, component, feature, SPPropertyId.SharePoint, parentOperation, SPPropertyId.SharePoint, trackDuration, callerId, siteSubscriptionId, correlationId ?? ULS.CorrelationGetVisibleID());
				if (duration != null)
				{
					outgoingRequestQosEvent.LatencyMs = duration.Value;
				}
				outgoingRequestQosEvent.SetResult(errorType, errorCode ?? null, 0, errorInfo);
				SPLogger.LogEvent(outgoingRequestQosEvent, level, "LogOutgoingEvent", "d:\\dbs\\el\\zlt\\dev\\otools\\inc\\sts\\stsom\\MultiGeo\\Core\\Common\\GenevaWrapper.cs", 271);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0U, GenevaLogger.GetULSCat(), ULSTraceLevel.Unexpected, "Log qosoutgoing event failed for {0}.", new object[] { ex });
			}
		}
	}
}
