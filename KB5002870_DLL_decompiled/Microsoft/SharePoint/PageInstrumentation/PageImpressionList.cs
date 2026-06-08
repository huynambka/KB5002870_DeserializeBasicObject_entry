using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.PageInstrumentation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PageImpressionList
{
	public const string PageCorrelationIdFieldName = "piPC";

	private PageImpressionManager piMgr;

	private List<PageImpressionListItem> listItems;

	public int PageImpressionListIndex { get; protected set; }

	public Guid Id { get; protected set; }

	public int FirstItemIndex { get; set; }

	public string ListType { get; set; }

	public Guid ViewId { get; set; }

	public string SortField { get; set; }

	public string SortDirection { get; set; }

	public List<PageImpressionListItem> Items
	{
		get
		{
			if (listItems == null)
			{
				listItems = new List<PageImpressionListItem>();
			}
			return listItems;
		}
	}

	internal bool TrackReferenceMapping { get; set; }

	internal PageImpressionList(PageImpressionManager mgr, Guid listId, int listIndex)
	{
		piMgr = mgr;
		PageImpressionListIndex = listIndex;
		Id = listId;
		ViewId = Guid.Empty;
	}

	public PageImpressionListItem AddListItem()
	{
		PageImpressionListItem pageImpressionListItem = piMgr.CreateListItem(PageImpressionListIndex, Items.Count);
		Items.Add(pageImpressionListItem);
		return pageImpressionListItem;
	}
}
