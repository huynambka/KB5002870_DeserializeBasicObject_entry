using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033F7 RID: 13303
	internal class ItemsRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x0601F144 RID: 127300 RVA: 0x00AB2890 File Offset: 0x00AB0A90
		public ItemsRequestProcessor(bool isFoldersOnly)
		{
			this.m_foldersOnly = isFoldersOnly;
		}

		// Token: 0x1700A04B RID: 41035
		// (get) Token: 0x0601F145 RID: 127301 RVA: 0x00AB289F File Offset: 0x00AB0A9F
		public override RequestType RequestType
		{
			get
			{
				return RequestType.Items;
			}
		}

		// Token: 0x0601F146 RID: 127302 RVA: 0x00AB28A4 File Offset: 0x00AB0AA4
		protected override SyncResponseContext ProcessSyncRequest()
		{
			ISyncResponseBuilder<SyncQueryResults> syncResponseBuilder = new ItemsResponseBuilder();
			string uriParameter = SyncUtils.GetUriParameter(UriParameterType.ResourceId, base.RequestContext.UriParameters);
			DirectResourcePointer directResourcePointer = DirectResourcePointer.Parse(uriParameter);
			Web3sPageKnowledge web3sPageKnowledge = new Web3sPageKnowledge(base.RequestValidator.PageIndex, base.RequestValidator.PageSize);
			SyncRecordQuery syncRecordQuery = new SyncRecordQuery(null, directResourcePointer, this.m_foldersOnly);
			syncRecordQuery.View = SyncViews.GetSyncView(base.RequestValidator.SyncViewType);
			syncRecordQuery.PageKnowledge = web3sPageKnowledge;
			syncRecordQuery.Depth = base.RequestValidator.ItemDepth;
			syncRecordQuery.ETagToMatch = base.RequestValidator.ETagToMatch;
			string text;
			if (base.RequestContext.Headers.TryGetValue(HeaderType.XForceRecalculateHash, out text) && string.Equals(text, "True", StringComparison.OrdinalIgnoreCase))
			{
				syncRecordQuery.ForceRecalculateHash = true;
			}
			SyncQueryResults syncQueryResults = base.DataRetriever.ExecuteQuery(syncRecordQuery);
			if (syncQueryResults == null)
			{
				throw new ClientSyncInternalServerErrorException("Items response data is null");
			}
			return syncResponseBuilder.BuildResponse(syncQueryResults);
		}

		// Token: 0x0601F147 RID: 127303 RVA: 0x00AB2991 File Offset: 0x00AB0B91
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new ItemsRequestValidator();
		}

		// Token: 0x040199EB RID: 104939
		private bool m_foldersOnly;
	}
}
