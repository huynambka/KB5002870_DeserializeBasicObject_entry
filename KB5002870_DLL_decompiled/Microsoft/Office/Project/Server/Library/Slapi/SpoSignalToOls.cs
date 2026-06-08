using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SpoSignalToOls : SPSimpleUsageEvent
{
	internal Guid OlsCorrelationId;

	internal string SignalActionType;

	internal bool SignalSuccessfullySent;

	internal double AppTokenDispatchTime;

	internal double SignalConversionTime;

	internal double AppTokenWaitTime;

	internal double MintTokenCreationTime;

	internal double PostTime;

	internal double TotalTime;

	internal int NumberOfAttempts;

	internal string ErrorCode;

	internal bool LogicalIdConstructedInSpo;

	internal bool TokenReadFromCache;

	internal string HttpStatusCode;

	internal string OlsServerName;

	internal string TenantId;

	internal double ActionToBatchTime;

	internal double BatchToSignalTime;

	internal double TotalTimeUserView;

	internal string SiteId;

	internal string EntitySet;

	internal Guid CorrelationId;

	internal string ActorId;

	internal string UserAgent;

	internal string ListId;

	internal string WebId;

	internal string UniqueId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("OlsCorrelationId", OlsCorrelationId);
			dictionary.Add("SignalActionType", SignalActionType);
			dictionary.Add("SignalSuccessfullySent", SignalSuccessfullySent);
			dictionary.Add("AppTokenDispatchTime", AppTokenDispatchTime);
			dictionary.Add("SignalConversionTime", SignalConversionTime);
			dictionary.Add("AppTokenWaitTime", AppTokenWaitTime);
			dictionary.Add("MintTokenCreationTime", MintTokenCreationTime);
			dictionary.Add("PostTime", PostTime);
			dictionary.Add("TotalTime", TotalTime);
			dictionary.Add("NumberOfAttempts", NumberOfAttempts);
			dictionary.Add("ErrorCode", ErrorCode);
			dictionary.Add("LogicalIdConstructedInSpo", LogicalIdConstructedInSpo);
			dictionary.Add("TokenReadFromCache", TokenReadFromCache);
			dictionary.Add("HttpStatusCode", HttpStatusCode);
			dictionary.Add("OlsServerName", OlsServerName);
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("ActionToBatchTime", ActionToBatchTime);
			dictionary.Add("BatchToSignalTime", BatchToSignalTime);
			dictionary.Add("TotalTimeUserView", TotalTimeUserView);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("EntitySet", EntitySet);
			dictionary.Add("CorrelationId", CorrelationId);
			dictionary.Add("ActorId", ActorId);
			dictionary.Add("UserAgent", UserAgent);
			dictionary.Add("ListId", ListId);
			dictionary.Add("WebId", WebId);
			dictionary.Add("UniqueId", UniqueId);
			return dictionary;
		}
	}

	public SpoSignalToOls(Guid pOlsCorrelationId, string pSignalActionType, bool pSignalSuccessfullySent, double pAppTokenDispatchTime, double pSignalConversionTime, double pAppTokenWaitTime, double pMintTokenCreationTime, double pPostTime, double pTotalTime, int pNumberOfAttempts, string pErrorCode, bool pLogicalIdConstructedInSpo, bool pTokenReadFromCache, string pHttpStatusCode, string pOlsServerName, string pTenantId, double pActionToBatchTime, double pBatchToSignalTime, double pTotalTimeUserView, string pSiteId, string pEntitySet, Guid pCorrelationId, string pActorId, string pUserAgent, string pListId, string pWebId, string pUniqueId)
	{
		OlsCorrelationId = pOlsCorrelationId;
		SignalActionType = pSignalActionType;
		SignalSuccessfullySent = pSignalSuccessfullySent;
		AppTokenDispatchTime = pAppTokenDispatchTime;
		SignalConversionTime = pSignalConversionTime;
		AppTokenWaitTime = pAppTokenWaitTime;
		MintTokenCreationTime = pMintTokenCreationTime;
		PostTime = pPostTime;
		TotalTime = pTotalTime;
		NumberOfAttempts = pNumberOfAttempts;
		ErrorCode = pErrorCode;
		LogicalIdConstructedInSpo = pLogicalIdConstructedInSpo;
		TokenReadFromCache = pTokenReadFromCache;
		HttpStatusCode = pHttpStatusCode;
		OlsServerName = pOlsServerName;
		TenantId = pTenantId;
		ActionToBatchTime = pActionToBatchTime;
		BatchToSignalTime = pBatchToSignalTime;
		TotalTimeUserView = pTotalTimeUserView;
		SiteId = pSiteId;
		EntitySet = pEntitySet;
		CorrelationId = pCorrelationId;
		ActorId = pActorId;
		UserAgent = pUserAgent;
		ListId = pListId;
		WebId = pWebId;
		UniqueId = pUniqueId;
	}

	internal SpoSignalToOls()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SpoSignalToOls", PropertyDictionary);
	}

	public static void WriteLog(Guid pOlsCorrelationId, string pSignalActionType, bool pSignalSuccessfullySent, double pAppTokenDispatchTime, double pSignalConversionTime, double pAppTokenWaitTime, double pMintTokenCreationTime, double pPostTime, double pTotalTime, int pNumberOfAttempts, string pErrorCode, bool pLogicalIdConstructedInSpo, bool pTokenReadFromCache, string pHttpStatusCode, string pOlsServerName, string pTenantId, double pActionToBatchTime, double pBatchToSignalTime, double pTotalTimeUserView, string pSiteId, string pEntitySet, Guid pCorrelationId, string pActorId, string pUserAgent, string pListId, string pWebId, string pUniqueId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("OlsCorrelationId", pOlsCorrelationId);
		dictionary.Add("SignalActionType", pSignalActionType);
		dictionary.Add("SignalSuccessfullySent", pSignalSuccessfullySent);
		dictionary.Add("AppTokenDispatchTime", pAppTokenDispatchTime);
		dictionary.Add("SignalConversionTime", pSignalConversionTime);
		dictionary.Add("AppTokenWaitTime", pAppTokenWaitTime);
		dictionary.Add("MintTokenCreationTime", pMintTokenCreationTime);
		dictionary.Add("PostTime", pPostTime);
		dictionary.Add("TotalTime", pTotalTime);
		dictionary.Add("NumberOfAttempts", pNumberOfAttempts);
		dictionary.Add("ErrorCode", pErrorCode);
		dictionary.Add("LogicalIdConstructedInSpo", pLogicalIdConstructedInSpo);
		dictionary.Add("TokenReadFromCache", pTokenReadFromCache);
		dictionary.Add("HttpStatusCode", pHttpStatusCode);
		dictionary.Add("OlsServerName", pOlsServerName);
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("ActionToBatchTime", pActionToBatchTime);
		dictionary.Add("BatchToSignalTime", pBatchToSignalTime);
		dictionary.Add("TotalTimeUserView", pTotalTimeUserView);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("EntitySet", pEntitySet);
		dictionary.Add("CorrelationId", pCorrelationId);
		dictionary.Add("ActorId", pActorId);
		dictionary.Add("UserAgent", pUserAgent);
		dictionary.Add("ListId", pListId);
		dictionary.Add("WebId", pWebId);
		dictionary.Add("UniqueId", pUniqueId);
		SPSimpleUsageEventLog.WriteLog("SpoSignalToOls", dictionary);
	}
}
