using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CC8 RID: 7368
	internal class MarketAssetInfo : AssetInfo
	{
		// Token: 0x170058CC RID: 22732
		// (get) Token: 0x0601242A RID: 74794 RVA: 0x00702F87 File Offset: 0x00701187
		// (set) Token: 0x0601242B RID: 74795 RVA: 0x00702F8F File Offset: 0x0070118F
		public string Culture { get; set; }

		// Token: 0x170058CD RID: 22733
		// (get) Token: 0x0601242C RID: 74796 RVA: 0x00702F98 File Offset: 0x00701198
		// (set) Token: 0x0601242D RID: 74797 RVA: 0x00702FA0 File Offset: 0x007011A0
		public string CountryRegion { get; set; }

		// Token: 0x170058CE RID: 22734
		// (get) Token: 0x0601242E RID: 74798 RVA: 0x00702FA9 File Offset: 0x007011A9
		// (set) Token: 0x0601242F RID: 74799 RVA: 0x00702FB1 File Offset: 0x007011B1
		public string Currency { get; set; }

		// Token: 0x170058CF RID: 22735
		// (get) Token: 0x06012430 RID: 74800 RVA: 0x00702FBA File Offset: 0x007011BA
		// (set) Token: 0x06012431 RID: 74801 RVA: 0x00702FC2 File Offset: 0x007011C2
		public bool IsBillingMarket { get; set; }

		// Token: 0x06012432 RID: 74802 RVA: 0x00702FCB File Offset: 0x007011CB
		public MarketAssetInfo()
		{
		}

		// Token: 0x06012433 RID: 74803 RVA: 0x00702FD4 File Offset: 0x007011D4
		public MarketAssetInfo(XElement element, bool isBillingMarket)
			: base(element)
		{
			this.IsBillingMarket = isBillingMarket;
			this.Culture = (string)element.Attribute(OfficeProxy.OfficeNamespace + "cm");
			this.CountryRegion = (string)element.Attribute(OfficeProxy.OfficeNamespace + "pm");
			this.Currency = (string)element.Attribute(OfficeProxy.OfficeNamespace + "curr");
		}
	}
}
