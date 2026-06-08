using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CDE RID: 7390
	internal class OfficeLicense : SPStorefrontData
	{
		// Token: 0x170058F8 RID: 22776
		// (get) Token: 0x060124D1 RID: 74961 RVA: 0x00706D21 File Offset: 0x00704F21
		// (set) Token: 0x060124D2 RID: 74962 RVA: 0x00706D33 File Offset: 0x00704F33
		public string Id
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("ID"));
			}
			set
			{
				base.SetPropertyValue("ID", value);
			}
		}

		// Token: 0x170058F9 RID: 22777
		// (get) Token: 0x060124D3 RID: 74963 RVA: 0x00706D41 File Offset: 0x00704F41
		// (set) Token: 0x060124D4 RID: 74964 RVA: 0x00706D53 File Offset: 0x00704F53
		public string PurchaserId
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("PurchaserId"));
			}
			set
			{
				base.SetPropertyValue("PurchaserId", value);
			}
		}

		// Token: 0x170058FA RID: 22778
		// (get) Token: 0x060124D5 RID: 74965 RVA: 0x00706D61 File Offset: 0x00704F61
		// (set) Token: 0x060124D6 RID: 74966 RVA: 0x00706D74 File Offset: 0x00704F74
		public int LicenseType
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNullWithDefault(base.GetPropertyValue("LicenseType"), -1);
			}
			set
			{
				base.SetPropertyValue("LicenseType", value);
			}
		}

		// Token: 0x170058FB RID: 22779
		// (get) Token: 0x060124D7 RID: 74967 RVA: 0x00706D87 File Offset: 0x00704F87
		// (set) Token: 0x060124D8 RID: 74968 RVA: 0x00706D99 File Offset: 0x00704F99
		public int MaxUserCount
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("MaxUserCount"));
			}
			set
			{
				base.SetPropertyValue("MaxUserCount", value);
			}
		}

		// Token: 0x170058FC RID: 22780
		// (get) Token: 0x060124D9 RID: 74969 RVA: 0x00706DAC File Offset: 0x00704FAC
		// (set) Token: 0x060124DA RID: 74970 RVA: 0x00706DBE File Offset: 0x00704FBE
		public int RemainingDays
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("RemainingDays"));
			}
			set
			{
				base.SetPropertyValue("RemainingDays", value);
			}
		}

		// Token: 0x170058FD RID: 22781
		// (get) Token: 0x060124DB RID: 74971 RVA: 0x00706DD1 File Offset: 0x00704FD1
		// (set) Token: 0x060124DC RID: 74972 RVA: 0x00706DE3 File Offset: 0x00704FE3
		public bool IsExpired
		{
			get
			{
				return SPStorefrontData.ToBool(base.GetPropertyValue("IsExpired"));
			}
			set
			{
				base.SetBoolPropertyValue("IsExpired", value);
			}
		}

		// Token: 0x170058FE RID: 22782
		// (get) Token: 0x060124DD RID: 74973 RVA: 0x00706DF1 File Offset: 0x00704FF1
		// (set) Token: 0x060124DE RID: 74974 RVA: 0x00706E03 File Offset: 0x00705003
		public bool IsTokenExpired
		{
			get
			{
				return SPStorefrontData.ToBool(base.GetPropertyValue("IsTokenExpired"));
			}
			set
			{
				base.SetBoolPropertyValue("IsTokenExpired", value);
			}
		}

		// Token: 0x170058FF RID: 22783
		// (get) Token: 0x060124DF RID: 74975 RVA: 0x00706E11 File Offset: 0x00705011
		// (set) Token: 0x060124E0 RID: 74976 RVA: 0x00706E23 File Offset: 0x00705023
		public string BillingMarket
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

		// Token: 0x17005900 RID: 22784
		// (get) Token: 0x060124E1 RID: 74977 RVA: 0x00706E31 File Offset: 0x00705031
		// (set) Token: 0x060124E2 RID: 74978 RVA: 0x00706E43 File Offset: 0x00705043
		public string ContentMarket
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

		// Token: 0x17005901 RID: 22785
		// (get) Token: 0x060124E3 RID: 74979 RVA: 0x00706E51 File Offset: 0x00705051
		// (set) Token: 0x060124E4 RID: 74980 RVA: 0x00706E64 File Offset: 0x00705064
		public AppSubscriptionStatus SubscriptionStatus
		{
			get
			{
				return SPStorefrontData.ToEnum<AppSubscriptionStatus>(base.GetPropertyValue("SubscriptionStatus"));
			}
			set
			{
				int num = (int)value;
				base.SetPropertyValue("SubscriptionStatus", num.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17005902 RID: 22786
		// (get) Token: 0x060124E6 RID: 74982 RVA: 0x00706E93 File Offset: 0x00705093
		// (set) Token: 0x060124E5 RID: 74981 RVA: 0x00706E8A File Offset: 0x0070508A
		public DateTime AppearanceDate
		{
			get
			{
				return this.appearanceDate;
			}
			set
			{
				this.appearanceDate = value;
			}
		}

		// Token: 0x060124E7 RID: 74983 RVA: 0x00706E9B File Offset: 0x0070509B
		public OfficeLicense(Dictionary<string, object> appProperties)
			: base(appProperties)
		{
		}

		// Token: 0x060124E8 RID: 74984 RVA: 0x00706EAF File Offset: 0x007050AF
		public OfficeLicense()
		{
		}

		// Token: 0x060124E9 RID: 74985 RVA: 0x00706EC4 File Offset: 0x007050C4
		public static OfficeLicense Create(SPAppLicense license)
		{
			return new OfficeLicense(new Dictionary<string, object>())
			{
				LicenseType = (int)license.LicenseType,
				MaxUserCount = license.MaxUserCount,
				RemainingDays = (license.IsUnlimitedTime ? (-1000) : license.RemainingDays),
				IsExpired = license.IsLicenseExpired,
				PurchaserId = license.PurchaserIdentity,
				IsTokenExpired = license.IsTokenExpired,
				SubscriptionStatus = license.SubscriptionStatus
			};
		}

		// Token: 0x0400BECE RID: 48846
		public const int NoLicense = -1;

		// Token: 0x0400BECF RID: 48847
		private DateTime appearanceDate = DateTime.MinValue;
	}
}
