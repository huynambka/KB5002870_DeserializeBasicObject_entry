using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal sealed class SyncPageKnowledge : PagingKnowledgeBase
{
	internal SPChangeToken ChangeTokenBeforeRead { get; private set; }

	public override PagingKnowledgeType PageKnowledgeType => PagingKnowledgeType.SyncPaging;

	public SyncPageKnowledge()
		: this(null, null, 200)
	{
		base.IsFirstPage = true;
	}

	public SyncPageKnowledge(int maxItemCount)
		: this(null, null, maxItemCount)
	{
	}

	public SyncPageKnowledge(SPChangeToken changeToken, int maxItemCount)
		: this(changeToken, null, maxItemCount)
	{
	}

	public SyncPageKnowledge(SPChangeToken changeToken, string pageToken, int maxItemCount)
	{
		base.IsFirstPage = false;
		base.ChangeToken = changeToken;
		base.PageKnowledge = pageToken;
		base.MaxItemCount = maxItemCount;
		ULS.SendTraceTag(4215843u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncPageKnowledge Input: PageToken - PageKnowledgeType:[{0}] ChangeToken:[{1}] PageKnowledge:[{2}] MaxItemCount:[{3}]", PageKnowledgeType, base.ChangeToken, base.PageKnowledge, base.MaxItemCount);
	}

	public override void AddPageKnowledgeToQuery(SPQuery query)
	{
		SPListItemCollectionPosition listItemCollectionPosition = null;
		if (!string.IsNullOrEmpty(base.PageKnowledge))
		{
			listItemCollectionPosition = new SPListItemCollectionPosition(base.PageKnowledge);
		}
		query.ListItemCollectionPosition = listItemCollectionPosition;
		query.RowLimit = Convert.ToUInt32(base.MaxItemCount);
	}

	public override void ExtractPageKnowledgeFromResults(SPListItemCollection listItemCollection)
	{
		string pageKnowledge = null;
		if (listItemCollection.ListItemCollectionPosition != null)
		{
			pageKnowledge = listItemCollection.ListItemCollectionPosition.PagingInfo;
		}
		if (base.ChangeToken == null)
		{
			base.ChangeToken = ChangeTokenBeforeRead;
		}
		base.PageKnowledge = pageKnowledge;
		base.NumItemsReturned = listItemCollection.Count;
	}

	public override void InitializePageKnowledge(SPList list)
	{
		if (list == null)
		{
			throw new SyncArgumentNullException("list");
		}
		ChangeTokenBeforeRead = list.CurrentChangeToken;
	}
}
