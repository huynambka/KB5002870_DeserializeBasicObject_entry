using System;
using System.DirectoryServices;

namespace Microsoft.SharePoint.Utilities;

internal static class SPLDAP
{
	public static string EncodeLDAPFilterString(string search)
	{
		if (search == null || search.Length <= 0)
		{
			return string.Empty;
		}
		return EncodeLDAPFilterStringAllowingWildChar(search).Replace("*", "\\2a");
	}

	public static string EncodeLDAPFilterStringAllowingWildChar(string search)
	{
		if (search == null || search.Length <= 0)
		{
			return string.Empty;
		}
		return search.Replace("\\", "\\5c").Replace("/", "\\2f").Replace("(", "\\28")
			.Replace(")", "\\29")
			.Replace("\0", "\\00");
	}

	public static string GetStringProp(ResultPropertyCollection propertyCollection, string propertyName)
	{
		if (propertyCollection == null)
		{
			throw new ArgumentNullException("propertyCollection");
		}
		ResultPropertyValueCollection resultPropertyValueCollection = propertyCollection[propertyName];
		if (resultPropertyValueCollection != null && resultPropertyValueCollection.Count > 0)
		{
			return resultPropertyValueCollection[0] as string;
		}
		return string.Empty;
	}

	public static object GetObjectProp(ResultPropertyCollection propertyCollection, string propertyName)
	{
		if (propertyCollection == null)
		{
			throw new ArgumentNullException("propertyCollection");
		}
		ResultPropertyValueCollection resultPropertyValueCollection = propertyCollection[propertyName];
		if (resultPropertyValueCollection != null && resultPropertyValueCollection.Count > 0)
		{
			return resultPropertyValueCollection[0];
		}
		return null;
	}

	public static string GetStringPropInProxyAddress(ResultPropertyCollection propertyCollection, string propertyName)
	{
		ResultPropertyValueCollection resultPropertyValueCollection = propertyCollection["proxyAddresses"];
		if (resultPropertyValueCollection != null)
		{
			foreach (object item in resultPropertyValueCollection)
			{
				string text = item as string;
				if (!string.IsNullOrEmpty(text) && SPUtility.StsStartsWith(text, propertyName))
				{
					return text.Substring(propertyName.Length);
				}
			}
		}
		return null;
	}
}
