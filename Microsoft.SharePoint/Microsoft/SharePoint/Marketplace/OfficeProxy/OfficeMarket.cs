using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CDD RID: 7389
	internal class OfficeMarket : SPStorefrontData
	{
		// Token: 0x170058F2 RID: 22770
		// (get) Token: 0x060124C2 RID: 74946 RVA: 0x00706BBB File Offset: 0x00704DBB
		// (set) Token: 0x060124C3 RID: 74947 RVA: 0x00706BCD File Offset: 0x00704DCD
		public string DisplayName
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("DisplayName"));
			}
			set
			{
				base.SetPropertyValue("DisplayName", value);
			}
		}

		// Token: 0x170058F3 RID: 22771
		// (get) Token: 0x060124C4 RID: 74948 RVA: 0x00706BDB File Offset: 0x00704DDB
		// (set) Token: 0x060124C5 RID: 74949 RVA: 0x00706BED File Offset: 0x00704DED
		public string Culture
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Culture"));
			}
			set
			{
				base.SetPropertyValue("Culture", value);
			}
		}

		// Token: 0x170058F4 RID: 22772
		// (get) Token: 0x060124C6 RID: 74950 RVA: 0x00706BFB File Offset: 0x00704DFB
		// (set) Token: 0x060124C7 RID: 74951 RVA: 0x00706C0D File Offset: 0x00704E0D
		public string CountryRegion
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("CountryRegion"));
			}
			set
			{
				base.SetPropertyValue("CountryRegion", value);
			}
		}

		// Token: 0x170058F5 RID: 22773
		// (get) Token: 0x060124C8 RID: 74952 RVA: 0x00706C1B File Offset: 0x00704E1B
		// (set) Token: 0x060124C9 RID: 74953 RVA: 0x00706C2D File Offset: 0x00704E2D
		public string Currency
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Currency"));
			}
			set
			{
				base.SetPropertyValue("Currency", value);
			}
		}

		// Token: 0x170058F6 RID: 22774
		// (get) Token: 0x060124CA RID: 74954 RVA: 0x00706C3B File Offset: 0x00704E3B
		// (set) Token: 0x060124CB RID: 74955 RVA: 0x00706C4D File Offset: 0x00704E4D
		public bool IsBillingMarket
		{
			get
			{
				return SPStorefrontData.ToBool(base.GetPropertyValue("IsBillingMarket"));
			}
			set
			{
				base.SetBoolPropertyValue("IsBillingMarket", value);
			}
		}

		// Token: 0x170058F7 RID: 22775
		// (get) Token: 0x060124CC RID: 74956 RVA: 0x00706C5B File Offset: 0x00704E5B
		// (set) Token: 0x060124CD RID: 74957 RVA: 0x00706C6D File Offset: 0x00704E6D
		public bool IsDefault
		{
			get
			{
				return SPStorefrontData.ToBool(base.GetPropertyValue("IsDefault"));
			}
			set
			{
				base.SetBoolPropertyValue("IsDefault", value);
			}
		}

		// Token: 0x060124CE RID: 74958 RVA: 0x00706C7B File Offset: 0x00704E7B
		public OfficeMarket(Dictionary<string, object> appProperties)
			: base(appProperties)
		{
		}

		// Token: 0x060124CF RID: 74959 RVA: 0x00706C84 File Offset: 0x00704E84
		public OfficeMarket()
		{
		}

		// Token: 0x060124D0 RID: 74960 RVA: 0x00706C8C File Offset: 0x00704E8C
		public static OfficeMarket Create(MarketAssetInfo asset)
		{
			OfficeMarket officeMarket = new OfficeMarket(new Dictionary<string, object>())
			{
				CountryRegion = asset.CountryRegion,
				Culture = asset.Culture,
				Currency = asset.Currency,
				IsBillingMarket = asset.IsBillingMarket
			};
			if (officeMarket.IsBillingMarket)
			{
				RegionInfo regionInfo = new RegionInfo(officeMarket.CountryRegion);
				officeMarket.DisplayName = regionInfo.ThreeLetterISORegionName + " " + officeMarket.Currency;
			}
			else
			{
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo(officeMarket.Culture);
				officeMarket.DisplayName = cultureInfo.NativeName;
			}
			return officeMarket;
		}
	}
}
