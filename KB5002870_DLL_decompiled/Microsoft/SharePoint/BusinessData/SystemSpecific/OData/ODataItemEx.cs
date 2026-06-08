using System.Collections.Generic;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal abstract class ODataItemEx
{
	private List<ODataItemEx> m_childItems;

	public ODataItem ThisItem { get; protected set; }

	public ODataNavigationLink NavigationLink { get; internal set; }

	public IEnumerable<ODataItemEx> ChildItems => m_childItems;

	internal abstract PayloadKind Kind { get; }

	public ODataItemEx(ODataItem item)
	{
		ThisItem = item;
		m_childItems = new List<ODataItemEx>();
	}

	internal void AddChildItem(ODataItemEx item)
	{
		m_childItems.Add(item);
	}

	internal void RemoveChildItem(ODataItemEx item)
	{
		m_childItems.Remove(item);
	}
}
