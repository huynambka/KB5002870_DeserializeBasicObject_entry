using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CC3 RID: 7363
	internal class AssetInfo
	{
		// Token: 0x17005895 RID: 22677
		// (get) Token: 0x060123AF RID: 74671 RVA: 0x00701C33 File Offset: 0x006FFE33
		// (set) Token: 0x060123B0 RID: 74672 RVA: 0x00701C3B File Offset: 0x006FFE3B
		public string Id { get; set; }

		// Token: 0x17005896 RID: 22678
		// (get) Token: 0x060123B1 RID: 74673 RVA: 0x00701C44 File Offset: 0x006FFE44
		// (set) Token: 0x060123B2 RID: 74674 RVA: 0x00701C4C File Offset: 0x006FFE4C
		public string Title { get; set; }

		// Token: 0x060123B3 RID: 74675 RVA: 0x00701C55 File Offset: 0x006FFE55
		public AssetInfo()
		{
		}

		// Token: 0x060123B4 RID: 74676 RVA: 0x00701C60 File Offset: 0x006FFE60
		public AssetInfo(XElement element)
		{
			this.Id = (string)element.Attribute(OfficeProxy.OfficeNamespace + "assetid");
			this.Title = (string)element.Attribute(OfficeProxy.OfficeNamespace + "title");
		}

		// Token: 0x060123B5 RID: 74677 RVA: 0x00701CB4 File Offset: 0x006FFEB4
		public static bool TryParseVersion(XElement element, string attributeName, out Version version, out string versionString)
		{
			if (element == null)
			{
				version = null;
				versionString = string.Empty;
				return false;
			}
			bool flag = true;
			version = null;
			versionString = (string)element.Attribute(OfficeProxy.OfficeNamespace + attributeName);
			if (!string.IsNullOrEmpty(versionString))
			{
				flag = Version.TryParse(versionString, out version);
			}
			return flag;
		}
	}
}
