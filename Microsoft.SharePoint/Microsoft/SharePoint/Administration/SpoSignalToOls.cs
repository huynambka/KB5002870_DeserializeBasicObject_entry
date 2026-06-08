using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000078 RID: 120
	public class SpoSignalToOls : SPSimpleUsageEvent
	{
		// Token: 0x0600040D RID: 1037 RVA: 0x0007B114 File Offset: 0x00079314
		public SpoSignalToOls(Guid pOlsCorrelationId, string pSignalActionType, bool pSignalSuccessfullySent, double pAppTokenDispatchTime, double pSignalConversionTime, double pAppTokenWaitTime, double pMintTokenCreationTime, double pPostTime, double pTotalTime, int pNumberOfAttempts, string pErrorCode, bool pLogicalIdConstructedInSpo, bool pTokenReadFromCache, string pHttpStatusCode, string pOlsServerName, string pTenantId, double pActionToBatchTime, double pBatchToSignalTime, double pTotalTimeUserView, string pSiteId, string pEntitySet, Guid pCorrelationId, string pActorId, string pUserAgent, string pListId, string pWebId, string pUniqueId)
		{
			this.OlsCorrelationId = pOlsCorrelationId;
			this.SignalActionType = pSignalActionType;
			this.SignalSuccessfullySent = pSignalSuccessfullySent;
			this.AppTokenDispatchTime = pAppTokenDispatchTime;
			this.SignalConversionTime = pSignalConversionTime;
			this.AppTokenWaitTime = pAppTokenWaitTime;
			this.MintTokenCreationTime = pMintTokenCreationTime;
			this.PostTime = pPostTime;
			this.TotalTime = pTotalTime;
			this.NumberOfAttempts = pNumberOfAttempts;
			this.ErrorCode = pErrorCode;
			this.LogicalIdConstructedInSpo = pLogicalIdConstructedInSpo;
			this.TokenReadFromCache = pTokenReadFromCache;
			this.HttpStatusCode = pHttpStatusCode;
			this.OlsServerName = pOlsServerName;
			this.TenantId = pTenantId;
			this.ActionToBatchTime = pActionToBatchTime;
			this.BatchToSignalTime = pBatchToSignalTime;
			this.TotalTimeUserView = pTotalTimeUserView;
			this.SiteId = pSiteId;
			this.EntitySet = pEntitySet;
			this.CorrelationId = pCorrelationId;
			this.ActorId = pActorId;
			this.UserAgent = pUserAgent;
			this.ListId = pListId;
			this.WebId = pWebId;
			this.UniqueId = pUniqueId;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0007B1FC File Offset: 0x000793FC
		internal SpoSignalToOls()
		{
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0007B204 File Offset: 0x00079404
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "OlsCorrelationId", this.OlsCorrelationId },
					{ "SignalActionType", this.SignalActionType },
					{ "SignalSuccessfullySent", this.SignalSuccessfullySent },
					{ "AppTokenDispatchTime", this.AppTokenDispatchTime },
					{ "SignalConversionTime", this.SignalConversionTime },
					{ "AppTokenWaitTime", this.AppTokenWaitTime },
					{ "MintTokenCreationTime", this.MintTokenCreationTime },
					{ "PostTime", this.PostTime },
					{ "TotalTime", this.TotalTime },
					{ "NumberOfAttempts", this.NumberOfAttempts },
					{ "ErrorCode", this.ErrorCode },
					{ "LogicalIdConstructedInSpo", this.LogicalIdConstructedInSpo },
					{ "TokenReadFromCache", this.TokenReadFromCache },
					{ "HttpStatusCode", this.HttpStatusCode },
					{ "OlsServerName", this.OlsServerName },
					{ "TenantId", this.TenantId },
					{ "ActionToBatchTime", this.ActionToBatchTime },
					{ "BatchToSignalTime", this.BatchToSignalTime },
					{ "TotalTimeUserView", this.TotalTimeUserView },
					{ "SiteId", this.SiteId },
					{ "EntitySet", this.EntitySet },
					{ "CorrelationId", this.CorrelationId },
					{ "ActorId", this.ActorId },
					{ "UserAgent", this.UserAgent },
					{ "ListId", this.ListId },
					{ "WebId", this.WebId },
					{ "UniqueId", this.UniqueId }
				};
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0007B42E File Offset: 0x0007962E
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SpoSignalToOls", this.PropertyDictionary);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0007B440 File Offset: 0x00079640
		public static void WriteLog(Guid pOlsCorrelationId, string pSignalActionType, bool pSignalSuccessfullySent, double pAppTokenDispatchTime, double pSignalConversionTime, double pAppTokenWaitTime, double pMintTokenCreationTime, double pPostTime, double pTotalTime, int pNumberOfAttempts, string pErrorCode, bool pLogicalIdConstructedInSpo, bool pTokenReadFromCache, string pHttpStatusCode, string pOlsServerName, string pTenantId, double pActionToBatchTime, double pBatchToSignalTime, double pTotalTimeUserView, string pSiteId, string pEntitySet, Guid pCorrelationId, string pActorId, string pUserAgent, string pListId, string pWebId, string pUniqueId)
		{
			SPSimpleUsageEventLog.WriteLog("SpoSignalToOls", new Dictionary<string, object>
			{
				{ "OlsCorrelationId", pOlsCorrelationId },
				{ "SignalActionType", pSignalActionType },
				{ "SignalSuccessfullySent", pSignalSuccessfullySent },
				{ "AppTokenDispatchTime", pAppTokenDispatchTime },
				{ "SignalConversionTime", pSignalConversionTime },
				{ "AppTokenWaitTime", pAppTokenWaitTime },
				{ "MintTokenCreationTime", pMintTokenCreationTime },
				{ "PostTime", pPostTime },
				{ "TotalTime", pTotalTime },
				{ "NumberOfAttempts", pNumberOfAttempts },
				{ "ErrorCode", pErrorCode },
				{ "LogicalIdConstructedInSpo", pLogicalIdConstructedInSpo },
				{ "TokenReadFromCache", pTokenReadFromCache },
				{ "HttpStatusCode", pHttpStatusCode },
				{ "OlsServerName", pOlsServerName },
				{ "TenantId", pTenantId },
				{ "ActionToBatchTime", pActionToBatchTime },
				{ "BatchToSignalTime", pBatchToSignalTime },
				{ "TotalTimeUserView", pTotalTimeUserView },
				{ "SiteId", pSiteId },
				{ "EntitySet", pEntitySet },
				{ "CorrelationId", pCorrelationId },
				{ "ActorId", pActorId },
				{ "UserAgent", pUserAgent },
				{ "ListId", pListId },
				{ "WebId", pWebId },
				{ "UniqueId", pUniqueId }
			});
		}

		// Token: 0x040002B3 RID: 691
		internal Guid OlsCorrelationId;

		// Token: 0x040002B4 RID: 692
		internal string SignalActionType;

		// Token: 0x040002B5 RID: 693
		internal bool SignalSuccessfullySent;

		// Token: 0x040002B6 RID: 694
		internal double AppTokenDispatchTime;

		// Token: 0x040002B7 RID: 695
		internal double SignalConversionTime;

		// Token: 0x040002B8 RID: 696
		internal double AppTokenWaitTime;

		// Token: 0x040002B9 RID: 697
		internal double MintTokenCreationTime;

		// Token: 0x040002BA RID: 698
		internal double PostTime;

		// Token: 0x040002BB RID: 699
		internal double TotalTime;

		// Token: 0x040002BC RID: 700
		internal int NumberOfAttempts;

		// Token: 0x040002BD RID: 701
		internal string ErrorCode;

		// Token: 0x040002BE RID: 702
		internal bool LogicalIdConstructedInSpo;

		// Token: 0x040002BF RID: 703
		internal bool TokenReadFromCache;

		// Token: 0x040002C0 RID: 704
		internal string HttpStatusCode;

		// Token: 0x040002C1 RID: 705
		internal string OlsServerName;

		// Token: 0x040002C2 RID: 706
		internal string TenantId;

		// Token: 0x040002C3 RID: 707
		internal double ActionToBatchTime;

		// Token: 0x040002C4 RID: 708
		internal double BatchToSignalTime;

		// Token: 0x040002C5 RID: 709
		internal double TotalTimeUserView;

		// Token: 0x040002C6 RID: 710
		internal string SiteId;

		// Token: 0x040002C7 RID: 711
		internal string EntitySet;

		// Token: 0x040002C8 RID: 712
		internal Guid CorrelationId;

		// Token: 0x040002C9 RID: 713
		internal string ActorId;

		// Token: 0x040002CA RID: 714
		internal string UserAgent;

		// Token: 0x040002CB RID: 715
		internal string ListId;

		// Token: 0x040002CC RID: 716
		internal string WebId;

		// Token: 0x040002CD RID: 717
		internal string UniqueId;
	}
}
