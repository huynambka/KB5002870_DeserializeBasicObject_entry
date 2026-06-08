using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Administration.SPUploadManagement
{
	// Token: 0x020002CA RID: 714
	public static class XMLNullCheckExtensionMethods
	{
		// Token: 0x06002363 RID: 9059 RVA: 0x001E8560 File Offset: 0x001E6760
		public static string AttributeValueOrEmpty(this XElement element, string attributeName)
		{
			XAttribute xattribute = null;
			if (element != null)
			{
				xattribute = element.Attribute(attributeName);
			}
			if (xattribute != null)
			{
				return xattribute.Value;
			}
			return string.Empty;
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x001E858E File Offset: 0x001E678E
		public static string ElementValueOrEmpty(this XElement element)
		{
			if (element != null)
			{
				return element.Value;
			}
			return string.Empty;
		}
	}
}
