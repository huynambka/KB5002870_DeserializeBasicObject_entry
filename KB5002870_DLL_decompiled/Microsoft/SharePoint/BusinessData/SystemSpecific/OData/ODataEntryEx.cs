using System;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal sealed class ODataEntryEx : ODataItemEx
{
	public ODataEntry Entry
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			return (ODataEntry)base.ThisItem;
		}
		set
		{
			base.ThisItem = (ODataItem)(object)value;
		}
	}

	internal override PayloadKind Kind => PayloadKind.Entry;

	public ODataEntryEx(ODataEntry entry)
		: base((ODataItem)(object)entry)
	{
	}

	internal ODataItemEx GetChildItem(string navigationLinkTitle)
	{
		foreach (ODataItemEx childItem in base.ChildItems)
		{
			if (string.Compare(navigationLinkTitle, childItem.NavigationLink.Name, StringComparison.Ordinal) == 0)
			{
				return childItem;
			}
		}
		return null;
	}
}
