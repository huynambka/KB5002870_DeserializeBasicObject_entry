using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CC9 RID: 7369
	internal class ConfigServiceAssetInfo : AssetInfo
	{
		// Token: 0x170058D0 RID: 22736
		// (get) Token: 0x06012434 RID: 74804 RVA: 0x0070304F File Offset: 0x0070124F
		// (set) Token: 0x06012435 RID: 74805 RVA: 0x00703057 File Offset: 0x00701257
		public string Name { get; set; }

		// Token: 0x170058D1 RID: 22737
		// (get) Token: 0x06012436 RID: 74806 RVA: 0x00703060 File Offset: 0x00701260
		// (set) Token: 0x06012437 RID: 74807 RVA: 0x00703068 File Offset: 0x00701268
		public string Url { get; set; }

		// Token: 0x06012438 RID: 74808 RVA: 0x00703071 File Offset: 0x00701271
		public ConfigServiceAssetInfo()
		{
		}

		// Token: 0x06012439 RID: 74809 RVA: 0x0070307C File Offset: 0x0070127C
		public ConfigServiceAssetInfo(XElement element)
			: base(element)
		{
			this.Name = (string)element.Attribute(OfficeProxy.OfficeNamespace + "name");
			XElement xelement = element.Element(OfficeProxy.OfficeNamespace + "url");
			if (xelement != null)
			{
				this.Url = xelement.Value;
			}
		}
	}
}
