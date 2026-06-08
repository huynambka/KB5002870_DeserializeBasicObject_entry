using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

internal struct ContentItem
{
	public int InternalId;

	public Guid ItemGuid;

	public string RelativeUrl;

	public bool IsLinkToDoc;

	public SPListItem Item;

	public ContentItem(int id, Guid guid, string url, bool isLinkToDoc, SPListItem item)
	{
		InternalId = id;
		ItemGuid = guid;
		RelativeUrl = url;
		IsLinkToDoc = isLinkToDoc;
		Item = item;
	}
}
