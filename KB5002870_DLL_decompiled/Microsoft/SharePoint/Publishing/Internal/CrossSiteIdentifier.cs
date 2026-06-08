using System;
using System.Text;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class CrossSiteIdentifier
{
	private const string IdSeparator = "|";

	private Guid siteId;

	private Guid webId;

	private Guid itemId;

	public Guid SiteId
	{
		get
		{
			return siteId;
		}
		set
		{
			siteId = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return webId;
		}
		set
		{
			webId = value;
		}
	}

	public Guid ItemId
	{
		get
		{
			return itemId;
		}
		set
		{
			itemId = value;
		}
	}

	public CrossSiteIdentifier()
	{
		SiteId = default(Guid);
		WebId = default(Guid);
		ItemId = default(Guid);
	}

	public CrossSiteIdentifier(Guid site, Guid web, Guid item)
	{
		SiteId = site;
		WebId = web;
		ItemId = item;
	}

	public bool InitializeFromPropertiesOfItem(SPListItem item, string propertyName)
	{
		bool result = false;
		string text = (string)item.Properties[propertyName];
		if (!string.IsNullOrEmpty(text))
		{
			result = ParseString(text);
		}
		return result;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(siteId.ToString());
		stringBuilder.Append("|");
		stringBuilder.Append(webId.ToString());
		stringBuilder.Append("|");
		stringBuilder.Append(itemId.ToString());
		return stringBuilder.ToString();
	}

	public bool ParseString(string s)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(s))
		{
			string[] array = s.Split("|".ToCharArray(), 3);
			if (array.Length == 3)
			{
				try
				{
					siteId = new Guid(array[0]);
					webId = new Guid(array[1]);
					itemId = new Guid(array[2]);
					result = true;
				}
				catch (FormatException)
				{
				}
			}
		}
		return result;
	}
}
