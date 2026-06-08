namespace Microsoft.SharePoint.FileSync;

internal class RootFolderInfoRequestProcessor : SyncRequestProcessorBase
{
	private bool m_foldersOnly;

	public override RequestType RequestType => RequestType.RootFolderInfo;

	public RootFolderInfoRequestProcessor(bool foldersOnly)
	{
		m_foldersOnly = foldersOnly;
	}

	protected override SyncResponseContext ProcessSyncRequest()
	{
		ISyncResponseBuilder<SyncQueryResults> syncResponseBuilder = new RootFolderInfoResponseBuilder();
		Web3sPageKnowledge pageKnowledge = new Web3sPageKnowledge(base.RequestValidator.PageIndex, base.RequestValidator.PageSize);
		ISyncView syncView = SyncViews.GetSyncView(base.RequestValidator.SyncViewType);
		SyncRecordQuery syncRecordQuery = new SyncRecordQuery(syncView, null, m_foldersOnly);
		syncRecordQuery.Depth = base.RequestValidator.ItemDepth;
		syncRecordQuery.PageKnowledge = pageKnowledge;
		syncRecordQuery.ExcludeChildren = !base.RequestContext.IsMacBetaClient;
		SyncQueryResults syncQueryResults = base.DataRetriever.ExecuteQuery(syncRecordQuery);
		if (base.RequestContext.QueryStrings.Count == 0)
		{
			CheckSyncRestrictions(syncQueryResults, base.RequestContext);
		}
		if (syncQueryResults == null)
		{
			throw new ClientSyncInternalServerErrorException("Root folder info response data is null");
		}
		return syncResponseBuilder.BuildResponse(syncQueryResults);
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new RootFolderInfoRequestValidator();
	}

	private void CheckSyncRestrictions(SyncQueryResults result, SyncRequestContext syncRequestContext)
	{
		if (syncRequestContext != null)
		{
			SyncRestrictions syncRestrictions = SyncRestrictions.GetSyncRestrictions(base.DataRetriever.List, syncRequestContext.ClientInfo, SyncRestrictedFeatureCheckType.NonRealTime, includeException: true);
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
}
