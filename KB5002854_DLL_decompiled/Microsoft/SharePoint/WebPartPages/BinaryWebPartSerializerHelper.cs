using System;
using System.Collections;

namespace Microsoft.SharePoint.WebPartPages;

internal class BinaryWebPartSerializerHelper
{
	internal delegate string GetNextLinkMethod();

	internal static object UpdateLinks(object value, GetNextLinkMethod getNextLink)
	{
		if (!(value is IList list))
		{
			value = UpdateStringOrUriLinks(value, getNextLink);
		}
		else
		{
			for (int i = 0; i < list.Count; i++)
			{
				list[i] = UpdateStringOrUriLinks(list[i], getNextLink);
			}
		}
		return value;
	}

	private static object UpdateStringOrUriLinks(object value, GetNextLinkMethod getNextLink)
	{
		if (value != null)
		{
			if (value is string)
			{
				return getNextLink();
			}
			Uri uri = value as Uri;
			if (null != uri)
			{
				return new Uri(getNextLink(), UriKind.RelativeOrAbsolute);
			}
		}
		return value;
	}

	internal static object ExtractLinks(string propertyName, object value, bool fixup, bool convertServerLinksToRelative, SPWebPartManager webPartManager, ref ArrayList extractedLinks)
	{
		if (fixup || convertServerLinksToRelative)
		{
			if (!(value is IList list))
			{
				value = ExtractStringOrUriLinks(propertyName, value, fixup, convertServerLinksToRelative, webPartManager, ref extractedLinks);
			}
			else
			{
				for (int i = 0; i < list.Count; i++)
				{
					list[i] = ExtractStringOrUriLinks(propertyName, list[i], fixup, convertServerLinksToRelative, webPartManager, ref extractedLinks);
				}
			}
		}
		return value;
	}

	private static object ExtractStringOrUriLinks(string propertyName, object value, bool fixup, bool convertServerLinksToRelative, SPWebPartManager webPartManager, ref ArrayList extractedLinks)
	{
		if (value == null)
		{
			return null;
		}
		string text = value as string;
		string text2 = null;
		Uri uri = null;
		bool flag = false;
		if (text == null)
		{
			uri = value as Uri;
			if (null == uri)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidManagedLink") + propertyName);
			}
			text2 = uri.ToString();
			flag = true;
		}
		else
		{
			text2 = text;
		}
		if (text2 != null)
		{
			if (convertServerLinksToRelative && webPartManager != null && webPartManager.Web != null)
			{
				string text3 = Utility.ConvertServerLinksToRelative(text2, webPartManager.Web);
				if (text3 != null)
				{
					text2 = text3;
					flag = true;
					if (null != uri)
					{
						value = new Uri(text3, UriKind.Relative);
					}
				}
			}
			if (fixup)
			{
				string url = null;
				if (!flag && !string.IsNullOrEmpty(text2))
				{
					Utility.SplitAtQueryString(text2, out url, out var queryString);
					url = Utility.CanonicalizeFullOrRelativeUrl(url, includeQueryString: true);
					text2 = ((queryString == null) ? url : (url + queryString));
				}
				if (!string.IsNullOrEmpty(text2))
				{
					extractedLinks.Add(text2);
				}
			}
		}
		if (text != null)
		{
			return text2;
		}
		return value;
	}
}
