using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics;

internal class SpoSignalToOlsLogSession
{
	internal readonly ISpoSignalToOlsLogger Logger;

	internal SpoSignalToOlsLoggerData LogEntryData { get; set; }

	internal SpoSignalToOlsLogSession(ISpoSignalToOlsLogger logger)
	{
		LogEntryData = new SpoSignalToOlsLoggerData
		{
			OlsDebugInfo = new OlsDebuggingInfo(),
			SignalActionType = string.Empty,
			SignalSuccessfullySent = false,
			AppTokenDispatchTime = 0.0,
			SignalConversionTime = 0.0,
			AppTokenWaitTime = 0.0,
			MintTokenCreationTime = 0.0,
			PostTime = 0.0,
			TotalTime = 0.0,
			NumberOfAttempts = 0,
			ErrorCode = string.Empty,
			LogicalIdConstructedInSpo = false,
			TokenReadFromCache = false,
			HttpStatusCode = string.Empty,
			TenantId = string.Empty,
			FromUserActionToSignalBatchProcessingTime = 0.0,
			FromSignalBatchProcessingToSignalProcessingTime = 0.0,
			TotalTimeUserView = 0.0,
			SiteId = string.Empty,
			ListId = string.Empty,
			WebId = string.Empty,
			UniqueId = string.Empty,
			EntitySet = string.Empty,
			CorrelationId = Guid.Empty,
			ActorId = string.Empty,
			UserAgent = string.Empty
		};
		Logger = logger;
	}

	internal SpoSignalToOlsLoggerData CreateLog(SpoToOlsResult result)
	{
		SpoSignalToOlsLoggerData spoSignalToOlsLoggerData = new SpoSignalToOlsLoggerData();
		if (result.Succeeded())
		{
			spoSignalToOlsLoggerData.SignalSuccessfullySent = true;
		}
		else
		{
			spoSignalToOlsLoggerData.SignalSuccessfullySent = false;
			spoSignalToOlsLoggerData.ErrorCode = result.ErrorCode ?? result.ResultCode.ToString();
		}
		spoSignalToOlsLoggerData.HttpStatusCode = ((result.ResultCode == SpoToOlsResult.ResultStatusCode.FailedDueToAppTokenRetrieval) ? result.ErrorMessage : result.HttpCode.ToString());
		spoSignalToOlsLoggerData.OlsDebugInfo = result.OlsDebugInfo;
		spoSignalToOlsLoggerData.SignalActionType = result.SignalActionType;
		spoSignalToOlsLoggerData.EntitySet = result.EntitySet;
		spoSignalToOlsLoggerData.CorrelationId = result.SignalCorrelationId;
		spoSignalToOlsLoggerData.ActorId = AnalyticsUtils.GenerateUserHash(result.ActorId);
		spoSignalToOlsLoggerData.UserAgent = result.ActionUserAgent;
		spoSignalToOlsLoggerData.AppTokenDispatchTime = result.AppTokenDispatchTime;
		spoSignalToOlsLoggerData.AppTokenWaitTime = result.AppTokenWaitTime;
		spoSignalToOlsLoggerData.SignalConversionTime = result.SignalConversionTime;
		spoSignalToOlsLoggerData.MintTokenCreationTime = 0.0;
		spoSignalToOlsLoggerData.PostTime = result.PostTime;
		spoSignalToOlsLoggerData.TotalTime = result.TotalTime;
		spoSignalToOlsLoggerData.NumberOfAttempts = result.NumberOfPostAttempts;
		spoSignalToOlsLoggerData.LogicalIdConstructedInSpo = result.LogicalIdConstructedInSpo;
		spoSignalToOlsLoggerData.TokenReadFromCache = result.TokenReadFromCache;
		spoSignalToOlsLoggerData.FromUserActionToSignalBatchProcessingTime = result.FromUserActionToSignalBatchProcessingTime;
		spoSignalToOlsLoggerData.FromSignalBatchProcessingToSignalProcessingTime = result.FromSignalBatchProcessingToSignalProcessingTime;
		spoSignalToOlsLoggerData.TenantId = result.TenantId.ToString();
		spoSignalToOlsLoggerData.SiteId = result.SiteId.ToString();
		spoSignalToOlsLoggerData.ListId = result.ListId.ToString();
		spoSignalToOlsLoggerData.WebId = result.WebId.ToString();
		spoSignalToOlsLoggerData.UniqueId = result.WebId.ToString();
		spoSignalToOlsLoggerData.TotalTimeUserView = ((result.TotalTimeUserView < 1.0) ? (result.FromUserActionToSignalBatchProcessingTime + result.FromSignalBatchProcessingToSignalProcessingTime + result.TotalTime) : result.TotalTimeUserView);
		return spoSignalToOlsLoggerData;
	}

	public bool Log(IEnumerable<SpoToOlsResult> spoToOlsResults)
	{
		try
		{
			if (spoToOlsResults == null)
			{
				return false;
			}
			foreach (SpoToOlsResult spoToOlsResult in spoToOlsResults)
			{
				LogEntryData = CreateLog(spoToOlsResult);
				Logger.Log(LogEntryData);
				LogEntryData.CleanLogEntryData();
			}
			return true;
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(17044811u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "[S2O] SLAPI Logs - Exception occured while logging Message: {0}", ex3.ToString());
		}
		return false;
	}
}
