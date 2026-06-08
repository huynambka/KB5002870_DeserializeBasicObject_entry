using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal class SpoSignalToOlsSlapiLogger : ISpoSignalToOlsLogger
{
	public void Log(SpoSignalToOlsLoggerData data)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		SpoSignalToOls val = new SpoSignalToOls((data.OlsDebugInfo == null) ? Guid.Empty : data.OlsDebugInfo.OlsCorrelationId, data.SignalActionType, data.SignalSuccessfullySent, data.AppTokenDispatchTime, data.SignalConversionTime, data.AppTokenWaitTime, data.MintTokenCreationTime, data.PostTime, data.TotalTime, data.NumberOfAttempts, data.ErrorCode, data.LogicalIdConstructedInSpo, data.TokenReadFromCache, data.HttpStatusCode, (data.OlsDebugInfo == null) ? string.Empty : data.OlsDebugInfo.OlsMachineName, data.TenantId, data.FromUserActionToSignalBatchProcessingTime, data.FromSignalBatchProcessingToSignalProcessingTime, data.TotalTimeUserView, data.SiteId, data.EntitySet, data.CorrelationId, data.ActorId, data.UserAgent, data.ListId, data.WebId, data.UniqueId);
		SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
	}
}
