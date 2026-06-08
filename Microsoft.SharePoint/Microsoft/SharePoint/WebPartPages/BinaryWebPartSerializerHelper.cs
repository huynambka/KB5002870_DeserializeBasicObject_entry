using System;
using System.Collections;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200300A RID: 12298
	internal class BinaryWebPartSerializerHelper
	{
		// Token: 0x0601DC79 RID: 121977 RVA: 0x00A4A508 File Offset: 0x00A48708
		internal static object UpdateLinks(object value, BinaryWebPartSerializerHelper.GetNextLinkMethod getNextLink)
		{
			IList list = value as IList;
			if (list == null)
			{
				value = BinaryWebPartSerializerHelper.UpdateStringOrUriLinks(value, getNextLink);
			}
			else
			{
				for (int i = 0; i < list.Count; i++)
				{
					list[i] = BinaryWebPartSerializerHelper.UpdateStringOrUriLinks(list[i], getNextLink);
				}
			}
			return value;
		}

		// Token: 0x0601DC7A RID: 121978 RVA: 0x00A4A550 File Offset: 0x00A48750
		private static object UpdateStringOrUriLinks(object value, BinaryWebPartSerializerHelper.GetNextLinkMethod getNextLink)
		{
			if (value != null)
			{
				string text = value as string;
				if (text != null)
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

		// Token: 0x0601DC7B RID: 121979 RVA: 0x00A4A590 File Offset: 0x00A48790
		internal static object ExtractLinks(string propertyName, object value, bool fixup, bool convertServerLinksToRelative, SPWebPartManager webPartManager, ref ArrayList extractedLinks)
		{
			if (fixup || convertServerLinksToRelative)
			{
				IList list = value as IList;
				if (list == null)
				{
					value = BinaryWebPartSerializerHelper.ExtractStringOrUriLinks(propertyName, value, fixup, convertServerLinksToRelative, webPartManager, ref extractedLinks);
				}
				else
				{
					for (int i = 0; i < list.Count; i++)
					{
						list[i] = BinaryWebPartSerializerHelper.ExtractStringOrUriLinks(propertyName, list[i], fixup, convertServerLinksToRelative, webPartManager, ref extractedLinks);
					}
				}
			}
			return value;
		}

		// Token: 0x0601DC7C RID: 121980 RVA: 0x00A4A5EC File Offset: 0x00A487EC
		private static object ExtractStringOrUriLinks(string propertyName, object value, bool fixup, bool convertServerLinksToRelative, SPWebPartManager webPartManager, ref ArrayList extractedLinks)
		{
			if (value == null)
			{
				return null;
			}
			string text = value as string;
			Uri uri = null;
			bool flag = false;
			string text2;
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
					string text4 = null;
					if (!flag && !string.IsNullOrEmpty(text2))
					{
						string text5;
						Utility.SplitAtQueryString(text2, out text4, out text5);
						text4 = Utility.CanonicalizeFullOrRelativeUrl(text4, true);
						text2 = ((text5 == null) ? text4 : (text4 + text5));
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

		// Token: 0x0200300B RID: 12299
		// (Invoke) Token: 0x0601DC7F RID: 121983
		internal delegate string GetNextLinkMethod();
	}
}
