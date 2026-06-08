using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003482 RID: 13442
	internal class FullEnumerationQueryExecutor : QueryExecutorBase
	{
		// Token: 0x0601F5DA RID: 128474 RVA: 0x00AC4E24 File Offset: 0x00AC3024
		public override SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext)
		{
			SyncQueryResults syncQueryResults = new SyncQueryResults();
			SyncKnowledge syncKnowledge = new SyncKnowledge();
			bool flag = false;
			if (syncRequestContext != null)
			{
				SyncRestrictions syncRestrictions = SyncRestrictions.GetSyncRestrictions(list, syncRequestContext.ClientInfo, SyncRestrictedFeatureCheckType.NonRealTime, true);
				if (syncRestrictions.Exception != null)
				{
					throw syncRestrictions.Exception;
				}
				syncQueryResults.SyncRestrictions = syncRestrictions.ReadOnlyFeatures;
				if (syncRequestContext.SyncRestrictions != null)
				{
					syncQueryResults.SyncRestrictions |= syncRequestContext.SyncRestrictions.ReadOnlyFeatures;
				}
				if (syncQueryResults.SyncRestrictions.HasFlag(SyncRestrictedFeatures.RequiredColumn))
				{
					syncKnowledge.Flags |= SyncKnowledgeFlags.HasRequiredColumn;
				}
				syncKnowledge.Flags |= SyncKnowledgeFlags.RequiredColumnIsSet;
				if (list.ParentWeb.Site.ReadOnlyMode)
				{
					syncKnowledge.Flags |= SyncKnowledgeFlags.SiteReadOnlyMode;
				}
				if (query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.ParsableFileEnumeration))
				{
					flag = true;
					syncKnowledge.Flags |= SyncKnowledgeFlags.ParsableFileEnumeration;
				}
				syncQueryResults.EmitPermissions = syncRequestContext.EmitPermissions;
				syncQueryResults.EmitIrm = syncRequestContext.EmitIrm;
				if (syncRequestContext.IrmSettings != null)
				{
					syncQueryResults.IrmState = new IrmState(list, syncRequestContext.IrmSettings);
				}
				if (syncRequestContext.EmitPermissions)
				{
					syncKnowledge.ExternalSecurityStateToken = syncRequestContext.CurrentExternalSecurityStateToken;
					if (!string.IsNullOrEmpty(query.PageKnowledge.PageKnowledge) || flag)
					{
						if (query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.SiteReadOnlyMode) != syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.SiteReadOnlyMode))
						{
							ULS.SendTraceTag(23438371U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SiteReadOnlyMode has changed Client={0} Server={1}", new object[]
							{
								query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.SiteReadOnlyMode),
								syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.SiteReadOnlyMode)
							});
							SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.SiteReadOnlyMode, "SiteReadOnlyMode has changed");
						}
						if (query.SyncKnowledge.ExternalSecurityStateToken != syncKnowledge.ExternalSecurityStateToken)
						{
							ULS.SendTraceTag(19673551U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "ExternalSecurityStateToken does not match Client={0} Server={1}", new object[]
							{
								query.SyncKnowledge.ExternalSecurityStateToken,
								syncKnowledge.ExternalSecurityStateToken
							});
							SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.SecurityStateTokenMismatch, "External security state token does not match");
						}
					}
				}
			}
			SyncRecord syncRecord = new SyncRecord(list, false);
			syncRecord.AttachToResult(syncQueryResults);
			syncQueryResults.RootRecord = syncRecord;
			ULS.SendTraceTag(3762074U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Executing full enumeration list query. View={0}", new object[] { query.View.Name });
			IEnumerable<SyncRecordBase> enumerable = SyncQueryHelper.ExecuteFullListQueryWithPaging(list, query.PageKnowledge, query.View, syncRequestContext, flag);
			ULS.SendTraceTag(4018266U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Getting missing parent records");
			IEnumerable<SyncRecordBase> missingParentRecords = base.GetMissingParentRecords(list, syncRecord, enumerable, query.View, syncQueryResults.EmitPermissions, syncRequestContext);
			IEnumerable<SyncRecordBase> enumerable2 = enumerable.Concat<SyncRecordBase>(missingParentRecords);
			foreach (SyncRecordBase syncRecordBase in enumerable2)
			{
				SyncRecord syncRecord2 = (SyncRecord)syncRecordBase;
				syncRecord2.AttachToResult(syncQueryResults);
			}
			syncQueryResults.SyncToken = new SyncToken(query.PageKnowledge, syncKnowledge);
			syncQueryResults.SyncStatus = (flag ? SyncStatus.Incremental : SyncStatus.FullData);
			return syncQueryResults;
		}
	}
}
