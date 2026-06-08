using System;
using System.Net;

namespace Microsoft.Office.Server.Search.Analytics;

internal class SpoToOlsResult
{
	internal enum ResultStatusCode
	{
		CanceledDueToMissingSignalData = 1,
		CanceledDueToUnsupportedSignal = 2,
		FailedToMapSignalToEntitySet = 3,
		FailedToMapSignalDataToEntitySetData = 4,
		FailedDueToNotEncodedClaim = 5,
		FailedDueToNullClaimProviderManager = 6,
		FailedDueToNotValidUserName = 7,
		FailedDueToInvalidResourceUrl = 8,
		FailedDueToNullResourceUrl = 9,
		FailedDueToUnsupportedGuestUser = 50,
		FailedDueToMaxConcurrentTasksThrottling = 10,
		Unspecified = 11,
		FailedDueToJsonSerializationException = 12,
		FailedDueToAppTokenRetrieval = 13,
		FailedDueToNullAppToken = 14,
		FailedDueToUnableToRetrieveOuterTokenAndPostResult = 15,
		FailedDueToCertificateNotFound = 16,
		FailedDueToUnableToCreateOuterToken = 17,
		FailedDueToNullHttpResponseMessage = 18,
		FailedDueToNullAppTokenInfo = 19,
		FailedDueToNullAppTokenTask = 20,
		FailedDueToUserNotFlightedForOfficeGraphApi = 30,
		FailedDueToUserNotFlightedForOfficeGraphStore = 31,
		FailedDueToProxyAddressNotFound = 32,
		FailedDueToSpoLogicalFileIdNotResolved = 33,
		FailedDueToHttpClientConnectionTimeout = 34,
		OlsForbidden = 40,
		OlsUnauthorized = 41,
		OlsBadRequest = 42,
		OlsNotFound = 43,
		OlsRequestTimeout = 44,
		OlsServiceUnavailable = 45,
		OlsInternalServerError = 46,
		OlsTooManyRequests = 47,
		FailedDueToUnexpectedException = 99,
		SuccessfullySentRequest = 100,
		SuccessfullyOlsThrottledDueToRecentSimilarAction = 101,
		SuccessfullySkippedActionOnNonExistingFile = 102,
		DevilFishUnavailable = 110,
		DevilFishConfiguration = 111
	}

	internal ResultStatusCode ResultCode { get; set; }

	internal HttpStatusCode HttpCode { get; set; }

	internal string ErrorCode { get; set; }

	internal string SignalActionType { get; set; }

	internal string EntitySet { get; set; }

	internal string PostData { get; set; }

	internal Guid TenantId { get; set; }

	internal Guid SiteId { get; set; }

	internal Guid ListId { get; set; }

	internal Guid WebId { get; set; }

	internal Guid UniqueId { get; set; }

	internal double TotalTime { get; set; }

	internal double TotalTimeUserView { get; set; }

	internal double AppTokenDispatchTime { get; set; }

	internal double SignalConversionTime { get; set; }

	internal double SchedulingTime { get; set; }

	internal double AppTokenWaitTime { get; set; }

	internal double PostTime { get; set; }

	internal double FromUserActionToSignalBatchProcessingTime { get; set; }

	internal double FromSignalBatchProcessingToSignalProcessingTime { get; set; }

	internal string ErrorMessage { get; set; }

	internal bool LogicalIdConstructedInSpo { get; set; }

	internal OlsDebuggingInfo OlsDebugInfo { get; set; }

	internal int NumberOfPostAttempts { get; set; }

	internal int NumberOfAppTokenRetrievalAttempts { get; set; }

	internal bool TokenReadFromCache { get; set; }

	internal string ActorId { get; set; }

	internal string ItemId { get; set; }

	internal DateTime ActionUserTime { get; set; }

	internal Guid SignalCorrelationId { get; set; }

	internal string ActionUserAgent { get; set; }

	internal SpoToOlsResult()
	{
	}

	internal SpoToOlsResult(AnalyticsSignal signal)
	{
		TenantId = signal.Actor.TenantId;
		SignalActionType = signal.Action.ActionType;
		ActorId = signal.Actor.Id;
		ItemId = signal.Item.Id;
		ActionUserTime = signal.Action.UserTime;
		ResultCode = ResultStatusCode.Unspecified;
		if (signal.Item.Properties != null)
		{
			SiteId = TryParseIdFromSignal(signal, "SiteId");
			ListId = TryParseIdFromSignal(signal, "ListId");
			WebId = TryParseIdFromSignal(signal, "WebId");
			UniqueId = TryParseIdFromSignal(signal, "UniqueId");
			SignalCorrelationId = TryParseIdFromSignal(signal, "CorrelationId");
		}
		else
		{
			SiteId = Guid.Empty;
			ListId = Guid.Empty;
			WebId = Guid.Empty;
			UniqueId = Guid.Empty;
			SignalCorrelationId = Guid.Empty;
		}
		if (signal.Action.Properties != null)
		{
			ActionUserAgent = (signal.Action.Properties.TryGetValue("UserAgent", out var value) ? value : string.Empty);
		}
	}

	private static Guid TryParseIdFromSignal(AnalyticsSignal signal, string propertyString)
	{
		if (signal.Item.Properties.TryGetValue(propertyString, out var value) && Guid.TryParse(value, out var result))
		{
			return result;
		}
		return Guid.Empty;
	}

	internal bool Succeeded()
	{
		if (ResultCode == ResultStatusCode.SuccessfullySentRequest)
		{
			if (HttpCode != HttpStatusCode.OK && HttpCode != HttpStatusCode.Created)
			{
				return HttpCode == HttpStatusCode.Accepted;
			}
			return true;
		}
		return false;
	}

	internal bool ThrottledDueToRecentSimilarAction()
	{
		return ResultCode == ResultStatusCode.SuccessfullyOlsThrottledDueToRecentSimilarAction;
	}

	internal bool SuccessfullyStoredOrThrottledDueToRecentSimilarAction()
	{
		if (!Succeeded())
		{
			return ThrottledDueToRecentSimilarAction();
		}
		return true;
	}

	internal string ToNonPIIString()
	{
		return string.Format("OLS=[RequestId={0} {1}] RESULT=[{2} {3} {4} {5}] TIME={6}ms (UserActionToBatch:{7} BatchToSignal:{8} Signal:{9} (retries:{10} logicalIdConstructed:{11} tokenFromCache:{12})] TID={13} {14}=>{15} CorrelationId={16} SiteId={17} UserAgent={18}", (OlsDebugInfo != null) ? OlsDebugInfo.OlsCorrelationId : Guid.Empty, (OlsDebugInfo != null) ? OlsDebugInfo.OlsMachineName : string.Empty, ErrorCode, ResultCode, HttpCode, (OlsDebugInfo != null && OlsDebugInfo.OlsErrorCode != OlsCustomErrorCode.Undefined) ? $"code={OlsDebugInfo.OlsErrorCode}" : string.Empty, TotalTimeUserView, FromUserActionToSignalBatchProcessingTime, FromSignalBatchProcessingToSignalProcessingTime, TotalTime, NumberOfPostAttempts, LogicalIdConstructedInSpo, TokenReadFromCache, TenantId, SignalActionType, EntitySet, SignalCorrelationId, SiteId, (ActionUserAgent != null) ? ActionUserAgent.Replace("/", string.Empty) : string.Empty);
	}

	public override string ToString()
	{
		return $"{ToNonPIIString()} <name>{ActorId}</name> <name>{ItemId}</name> <name>{PostData}</name> {ErrorMessage}";
	}
}
