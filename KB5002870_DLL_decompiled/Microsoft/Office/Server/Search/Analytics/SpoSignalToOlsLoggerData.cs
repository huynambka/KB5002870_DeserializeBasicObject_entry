using System;

namespace Microsoft.Office.Server.Search.Analytics;

internal class SpoSignalToOlsLoggerData
{
	internal OlsDebuggingInfo OlsDebugInfo { get; set; }

	internal string SignalActionType { get; set; }

	internal bool SignalSuccessfullySent { get; set; }

	internal double FromUserActionToSignalBatchProcessingTime { get; set; }

	internal double FromSignalBatchProcessingToSignalProcessingTime { get; set; }

	internal double AppTokenDispatchTime { get; set; }

	internal double SignalConversionTime { get; set; }

	internal double AppTokenWaitTime { get; set; }

	internal double MintTokenCreationTime { get; set; }

	internal double PostTime { get; set; }

	internal double TotalTime { get; set; }

	internal double TotalTimeUserView { get; set; }

	internal int NumberOfAttempts { get; set; }

	internal string ErrorCode { get; set; }

	internal bool LogicalIdConstructedInSpo { get; set; }

	internal bool TokenReadFromCache { get; set; }

	internal string HttpStatusCode { get; set; }

	internal string TenantId { get; set; }

	internal string SiteId { get; set; }

	internal string ListId { get; set; }

	internal string WebId { get; set; }

	internal string UniqueId { get; set; }

	internal string EntitySet { get; set; }

	internal Guid CorrelationId { get; set; }

	internal string ActorId { get; set; }

	internal string UserAgent { get; set; }

	internal void CleanLogEntryData()
	{
		OlsDebugInfo = new OlsDebuggingInfo();
		SignalActionType = string.Empty;
		SignalSuccessfullySent = false;
		AppTokenDispatchTime = 0.0;
		SignalConversionTime = 0.0;
		AppTokenWaitTime = 0.0;
		MintTokenCreationTime = 0.0;
		PostTime = 0.0;
		TotalTime = 0.0;
		NumberOfAttempts = 0;
		ErrorCode = string.Empty;
		LogicalIdConstructedInSpo = false;
		TokenReadFromCache = false;
		HttpStatusCode = string.Empty;
		TenantId = string.Empty;
		FromUserActionToSignalBatchProcessingTime = 0.0;
		FromSignalBatchProcessingToSignalProcessingTime = 0.0;
		TotalTimeUserView = 0.0;
		SiteId = string.Empty;
		ListId = string.Empty;
		WebId = string.Empty;
		UniqueId = string.Empty;
		EntitySet = string.Empty;
		CorrelationId = Guid.Empty;
		ActorId = string.Empty;
		UserAgent = string.Empty;
	}
}
