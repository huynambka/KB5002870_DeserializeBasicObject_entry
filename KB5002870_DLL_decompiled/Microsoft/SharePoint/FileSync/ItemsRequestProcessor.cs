using System;

namespace Microsoft.SharePoint.FileSync;

internal class ItemsRequestProcessor : SyncRequestProcessorBase
{
	private bool m_foldersOnly;

	public override RequestType RequestType => RequestType.Items;

	public ItemsRequestProcessor(bool isFoldersOnly)
	{
		m_foldersOnly = isFoldersOnly;
	}

	protected override SyncResponseContext ProcessSyncRequest()
	{
		ISyncResponseBuilder<SyncQueryResults> syncResponseBuilder = new ItemsResponseBuilder();
		string uriParameter = SyncUtils.GetUriParameter(UriParameterType.ResourceId, base.RequestContext.UriParameters);
		DirectResourcePointer resourcePtr = DirectResourcePointer.Parse(uriParameter);
		Web3sPageKnowledge pageKnowledge = new Web3sPageKnowledge(base.RequestValidator.PageIndex, base.RequestValidator.PageSize);
		SyncRecordQuery syncRecordQuery = new SyncRecordQuery(null, resourcePtr, m_foldersOnly);
		syncRecordQuery.View = SyncViews.GetSyncView(base.RequestValidator.SyncViewType);
		syncRecordQuery.PageKnowledge = pageKnowledge;
		syncRecordQuery.Depth = base.RequestValidator.ItemDepth;
		syncRecordQuery.ETagToMatch = base.RequestValidator.ETagToMatch;
		if (base.RequestContext.Headers.TryGetValue(HeaderType.XForceRecalculateHash, out var value) && string.Equals(value, "True", StringComparison.OrdinalIgnoreCase))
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

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new ItemsRequestValidator();
	}
}
