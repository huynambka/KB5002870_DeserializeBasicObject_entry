using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class Web3sPageKnowledge : PagingKnowledgeBase
{
	private bool MoreData { get; set; }

	public override PagingKnowledgeType PageKnowledgeType => PagingKnowledgeType.Web3sPaging;

	public override bool HasMoreData => MoreData;

	public Web3sPageKnowledge()
		: this(0, 200)
	{
		base.IsFirstPage = true;
	}

	public Web3sPageKnowledge(int take)
		: this(0, take)
	{
	}

	public Web3sPageKnowledge(int skip, int take)
	{
		if (skip < 0 || take <= 0)
		{
			ULS.SendTraceTag(4485343u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Invalid PageToken: [skip:{0}] [take:{1}]", skip, take);
			throw new SyncBadRequestException("Invalid PageToken");
		}
		if (skip > 0)
		{
			base.IsFirstPage = false;
			base.PageKnowledge = string.Format(CultureInfo.InvariantCulture, "Paged=TRUE&p_SortBehavior=0&p_ID={0}", new object[1] { skip });
		}
		base.ChangeToken = null;
		base.MaxItemCount = take;
		ULS.SendTraceTag(4215841u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Web3sPageKnowledge Input: PageToken - skip:[{0}] take:[{1}] MaxItemCount:[{2}]", skip, take, base.MaxItemCount);
	}

	protected override int ClampMaxItemCount(int value)
	{
		return ClampMaxItemCount(value, 0, 1000, 200);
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
		if (listItemCollection.ListItemCollectionPosition != null)
		{
			MoreData = true;
		}
		base.ChangeToken = null;
		base.PageKnowledge = null;
		base.NumItemsReturned = listItemCollection.Count;
	}
}
