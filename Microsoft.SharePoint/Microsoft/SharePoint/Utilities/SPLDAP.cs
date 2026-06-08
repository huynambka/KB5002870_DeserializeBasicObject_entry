using System;
using System.DirectoryServices;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200206A RID: 8298
	internal static class SPLDAP
	{
		// Token: 0x0601465F RID: 83551 RVA: 0x007E4466 File Offset: 0x007E2666
		public static string EncodeLDAPFilterString(string search)
		{
			if (search == null || search.Length <= 0)
			{
				return string.Empty;
			}
			return SPLDAP.EncodeLDAPFilterStringAllowingWildChar(search).Replace("*", "\\2a");
		}

		// Token: 0x06014660 RID: 83552 RVA: 0x007E4490 File Offset: 0x007E2690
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

		// Token: 0x06014661 RID: 83553 RVA: 0x007E44FC File Offset: 0x007E26FC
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

		// Token: 0x06014662 RID: 83554 RVA: 0x007E4540 File Offset: 0x007E2740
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

		// Token: 0x06014663 RID: 83555 RVA: 0x007E4578 File Offset: 0x007E2778
		public static string GetStringPropInProxyAddress(ResultPropertyCollection propertyCollection, string propertyName)
		{
			ResultPropertyValueCollection resultPropertyValueCollection = propertyCollection["proxyAddresses"];
			if (resultPropertyValueCollection != null)
			{
				foreach (object obj in resultPropertyValueCollection)
				{
					string text = obj as string;
					if (!string.IsNullOrEmpty(text) && SPUtility.StsStartsWith(text, propertyName))
					{
						return text.Substring(propertyName.Length);
					}
				}
			}
			return null;
		}
	}
}
