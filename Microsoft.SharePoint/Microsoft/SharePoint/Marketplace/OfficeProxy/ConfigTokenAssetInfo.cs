using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CCA RID: 7370
	internal class ConfigTokenAssetInfo : AssetInfo
	{
		// Token: 0x170058D2 RID: 22738
		// (get) Token: 0x0601243A RID: 74810 RVA: 0x007030D5 File Offset: 0x007012D5
		// (set) Token: 0x0601243B RID: 74811 RVA: 0x007030DD File Offset: 0x007012DD
		public string Name { get; set; }

		// Token: 0x170058D3 RID: 22739
		// (get) Token: 0x0601243C RID: 74812 RVA: 0x007030E6 File Offset: 0x007012E6
		// (set) Token: 0x0601243D RID: 74813 RVA: 0x007030EE File Offset: 0x007012EE
		public string Value { get; set; }

		// Token: 0x0601243E RID: 74814 RVA: 0x007030F7 File Offset: 0x007012F7
		public ConfigTokenAssetInfo()
		{
		}

		// Token: 0x0601243F RID: 74815 RVA: 0x007030FF File Offset: 0x007012FF
		public ConfigTokenAssetInfo(XElement element)
			: base(element)
		{
			this.Name = (string)element.Attribute(OfficeProxy.OfficeNamespace + "name");
			this.Value = element.Value;
		}
	}
}
