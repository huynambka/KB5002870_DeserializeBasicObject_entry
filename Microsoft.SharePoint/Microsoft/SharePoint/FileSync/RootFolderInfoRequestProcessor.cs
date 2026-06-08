using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033F6 RID: 13302
	internal class RootFolderInfoRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A04A RID: 41034
		// (get) Token: 0x0601F13F RID: 127295 RVA: 0x00AB2751 File Offset: 0x00AB0951
		public override RequestType RequestType
		{
			get
			{
				return RequestType.RootFolderInfo;
			}
		}

		// Token: 0x0601F140 RID: 127296 RVA: 0x00AB2754 File Offset: 0x00AB0954
		public RootFolderInfoRequestProcessor(bool foldersOnly)
		{
			this.m_foldersOnly = foldersOnly;
		}

		// Token: 0x0601F141 RID: 127297 RVA: 0x00AB2764 File Offset: 0x00AB0964
		protected override SyncResponseContext ProcessSyncRequest()
		{
			ISyncResponseBuilder<SyncQueryResults> syncResponseBuilder = new RootFolderInfoResponseBuilder();
			Web3sPageKnowledge web3sPageKnowledge = new Web3sPageKnowledge(base.RequestValidator.PageIndex, base.RequestValidator.PageSize);
			ISyncView syncView = SyncViews.GetSyncView(base.RequestValidator.SyncViewType);
			SyncRecordQuery syncRecordQuery = new SyncRecordQuery(syncView, null, this.m_foldersOnly);
			syncRecordQuery.Depth = base.RequestValidator.ItemDepth;
			syncRecordQuery.PageKnowledge = web3sPageKnowledge;
			syncRecordQuery.ExcludeChildren = !base.RequestContext.IsMacBetaClient;
			SyncQueryResults syncQueryResults = base.DataRetriever.ExecuteQuery(syncRecordQuery);
			if (base.RequestContext.QueryStrings.Count == 0)
			{
				this.CheckSyncRestrictions(syncQueryResults, base.RequestContext);
			}
			if (syncQueryResults == null)
			{
				throw new ClientSyncInternalServerErrorException("Root folder info response data is null");
			}
			return syncResponseBuilder.BuildResponse(syncQueryResults);
		}

		// Token: 0x0601F142 RID: 127298 RVA: 0x00AB2823 File Offset: 0x00AB0A23
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new RootFolderInfoRequestValidator();
		}

		// Token: 0x0601F143 RID: 127299 RVA: 0x00AB282C File Offset: 0x00AB0A2C
		private void CheckSyncRestrictions(SyncQueryResults result, SyncRequestContext syncRequestContext)
		{
			if (syncRequestContext != null)
			{
				SyncRestrictions syncRestrictions = SyncRestrictions.GetSyncRestrictions(base.DataRetriever.List, syncRequestContext.ClientInfo, SyncRestrictedFeatureCheckType.NonRealTime, true);
				if (syncRestrictions.Exception != null)
				{
					throw syncRestrictions.Exception;
				}
				result.SyncRestrictions = syncRestrictions.ReadOnlyFeatures;
				if (syncRequestContext.SyncRestrictions != null)
				{
					result.SyncRestrictions |= syncRequestContext.SyncRestrictions.ReadOnlyFeatures;
				}
			}
		}

		// Token: 0x040199EA RID: 104938
		private bool m_foldersOnly;
	}
}
