using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PDPListItemCache
{
	private Dictionary<string, SPListItem> urlToListItemMap;

	public static PDPListItemCache GetInstance(SPList pdpListObject)
	{
		return new PDPListItemCache(BuildMapOfSharePointItems(pdpListObject, "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>"));
	}

	private static Dictionary<string, SPListItem> BuildMapOfSharePointItems(SPList pdpListObject, string whereXml)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		Dictionary<string, SPListItem> dictionary = new Dictionary<string, SPListItem>();
		string text = null;
		int num = 0;
		do
		{
			SPQuery val = new SPQuery();
			val.RowLimit = 2000u;
			val.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ContentType\"/><FieldRef Name=\"PageType\"/><FieldRef Name=\"TitlePDP\" />";
			val.ViewAttributes = "Scope=\"Recursive\"";
			val.Query = whereXml;
			if (text != null)
			{
				val.ListItemCollectionPosition = new SPListItemCollectionPosition(text);
			}
			SPListItemCollection items = pdpListObject.GetItems(val);
			if (items != null)
			{
				if (items.ListItemCollectionPosition != null)
				{
					text = items.ListItemCollectionPosition.PagingInfo;
				}
				num = ((SPBaseCollection)items).Count;
				foreach (SPListItem item in (SPBaseCollection)items)
				{
					SPListItem val2 = item;
					dictionary.Add(val2.Name, val2);
				}
			}
			else
			{
				num = 0;
			}
		}
		while (num == 2000);
		return dictionary;
	}

	protected PDPListItemCache(Dictionary<string, SPListItem> cachedPdpUrls)
	{
		urlToListItemMap = cachedPdpUrls;
	}

	public SPListItem SPListItemFromPDPUrl(string pdpUrl)
	{
		if (!urlToListItemMap.ContainsKey(pdpUrl))
		{
			throw new ArgumentException("Could not find the PDP " + pdpUrl + ".");
		}
		return urlToListItemMap[pdpUrl];
	}
}
