using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001C9C RID: 7324
	internal class SPAppMetadata : SPStorefrontData
	{
		// Token: 0x1700580E RID: 22542
		// (get) Token: 0x060121B0 RID: 74160 RVA: 0x006F6771 File Offset: 0x006F4971
		// (set) Token: 0x060121B1 RID: 74161 RVA: 0x006F6783 File Offset: 0x006F4983
		public string AssetId
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("AssetId"));
			}
			set
			{
				base.SetPropertyValue("AssetId", value);
			}
		}

		// Token: 0x1700580F RID: 22543
		// (get) Token: 0x060121B2 RID: 74162 RVA: 0x006F6791 File Offset: 0x006F4991
		// (set) Token: 0x060121B3 RID: 74163 RVA: 0x006F67A3 File Offset: 0x006F49A3
		public string ID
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

		// Token: 0x17005810 RID: 22544
		// (get) Token: 0x060121B4 RID: 74164 RVA: 0x006F67B1 File Offset: 0x006F49B1
		// (set) Token: 0x060121B5 RID: 74165 RVA: 0x006F67C3 File Offset: 0x006F49C3
		public string Title
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Title"));
			}
			set
			{
				base.SetPropertyValue("Title", value);
			}
		}

		// Token: 0x17005811 RID: 22545
		// (get) Token: 0x060121B6 RID: 74166 RVA: 0x006F67D1 File Offset: 0x006F49D1
		// (set) Token: 0x060121B7 RID: 74167 RVA: 0x006F67E3 File Offset: 0x006F49E3
		public string ShortDescription
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("ShortDescription"));
			}
			set
			{
				base.SetPropertyValue("ShortDescription", value);
			}
		}

		// Token: 0x17005812 RID: 22546
		// (get) Token: 0x060121B8 RID: 74168 RVA: 0x006F67F1 File Offset: 0x006F49F1
		// (set) Token: 0x060121B9 RID: 74169 RVA: 0x006F6803 File Offset: 0x006F4A03
		public string Publisher
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Publisher"));
			}
			set
			{
				base.SetPropertyValue("Publisher", value);
			}
		}

		// Token: 0x17005813 RID: 22547
		// (get) Token: 0x060121BA RID: 74170 RVA: 0x006F6811 File Offset: 0x006F4A11
		// (set) Token: 0x060121BB RID: 74171 RVA: 0x006F6823 File Offset: 0x006F4A23
		public string Language
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Language"));
			}
			set
			{
				base.SetPropertyValue("Language", value);
			}
		}

		// Token: 0x17005814 RID: 22548
		// (get) Token: 0x060121BC RID: 74172 RVA: 0x006F6834 File Offset: 0x006F4A34
		// (set) Token: 0x060121BD RID: 74173 RVA: 0x006F6853 File Offset: 0x006F4A53
		public string ThumbnailUrl
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("ThumbnailUrl"));
			}
			set
			{
				base.SetPropertyValue("ThumbnailUrl", value);
			}
		}

		// Token: 0x17005815 RID: 22549
		// (get) Token: 0x060121BE RID: 74174 RVA: 0x006F6864 File Offset: 0x006F4A64
		// (set) Token: 0x060121BF RID: 74175 RVA: 0x006F6883 File Offset: 0x006F4A83
		public string FirstScreenshot
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("FirstScreenshot"));
			}
			set
			{
				base.SetPropertyValue("FirstScreenshot", value);
			}
		}

		// Token: 0x17005816 RID: 22550
		// (get) Token: 0x060121C0 RID: 74176 RVA: 0x006F6891 File Offset: 0x006F4A91
		// (set) Token: 0x060121C1 RID: 74177 RVA: 0x006F68A3 File Offset: 0x006F4AA3
		public string Price
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Price"));
			}
			set
			{
				base.SetPropertyValue("Price", value);
			}
		}

		// Token: 0x17005817 RID: 22551
		// (get) Token: 0x060121C2 RID: 74178 RVA: 0x006F68B1 File Offset: 0x006F4AB1
		// (set) Token: 0x060121C3 RID: 74179 RVA: 0x006F68C3 File Offset: 0x006F4AC3
		public int PriceType
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("PriceType"));
			}
			set
			{
				base.SetPropertyValue("PriceType", value);
			}
		}

		// Token: 0x17005818 RID: 22552
		// (get) Token: 0x060121C4 RID: 74180 RVA: 0x006F68D6 File Offset: 0x006F4AD6
		// (set) Token: 0x060121C5 RID: 74181 RVA: 0x006F68E8 File Offset: 0x006F4AE8
		public string PricePromotion
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("PricePromotion"));
			}
			set
			{
				base.SetPropertyValue("PricePromotion", value);
			}
		}

		// Token: 0x17005819 RID: 22553
		// (get) Token: 0x060121C6 RID: 74182 RVA: 0x006F68F6 File Offset: 0x006F4AF6
		// (set) Token: 0x060121C7 RID: 74183 RVA: 0x006F6908 File Offset: 0x006F4B08
		public int Rating
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("Rating"));
			}
			set
			{
				base.SetPropertyValue("Rating", value);
			}
		}

		// Token: 0x1700581A RID: 22554
		// (get) Token: 0x060121C8 RID: 74184 RVA: 0x006F691B File Offset: 0x006F4B1B
		// (set) Token: 0x060121C9 RID: 74185 RVA: 0x006F692D File Offset: 0x006F4B2D
		public int Votes
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("Votes"));
			}
			set
			{
				base.SetPropertyValue("Votes", value);
			}
		}

		// Token: 0x1700581B RID: 22555
		// (get) Token: 0x060121CA RID: 74186 RVA: 0x006F6940 File Offset: 0x006F4B40
		// (set) Token: 0x060121CB RID: 74187 RVA: 0x006F6952 File Offset: 0x006F4B52
		public string CategoryID
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("CategoryID"));
			}
			set
			{
				base.SetPropertyValue("CategoryID", value);
			}
		}

		// Token: 0x1700581C RID: 22556
		// (get) Token: 0x060121CC RID: 74188 RVA: 0x006F6960 File Offset: 0x006F4B60
		// (set) Token: 0x060121CD RID: 74189 RVA: 0x006F6972 File Offset: 0x006F4B72
		public string PreRequisites
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("PreRequisites"));
			}
			set
			{
				base.SetPropertyValue("PreRequisites", value);
			}
		}

		// Token: 0x1700581D RID: 22557
		// (get) Token: 0x060121CE RID: 74190 RVA: 0x006F6980 File Offset: 0x006F4B80
		// (set) Token: 0x060121CF RID: 74191 RVA: 0x006F6992 File Offset: 0x006F4B92
		public string LinkUrl
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("LinkUrl"));
			}
			set
			{
				base.SetPropertyValue("LinkUrl", value);
			}
		}

		// Token: 0x1700581E RID: 22558
		// (get) Token: 0x060121D0 RID: 74192 RVA: 0x006F69A0 File Offset: 0x006F4BA0
		// (set) Token: 0x060121D1 RID: 74193 RVA: 0x006F69B2 File Offset: 0x006F4BB2
		public Guid ProductId
		{
			get
			{
				return SPStorefrontData.ToGuid(base.GetPropertyValue("ProductId"));
			}
			set
			{
				base.SetGuidPropertyValue("ProductId", value);
			}
		}

		// Token: 0x1700581F RID: 22559
		// (get) Token: 0x060121D2 RID: 74194 RVA: 0x006F69C0 File Offset: 0x006F4BC0
		// (set) Token: 0x060121D3 RID: 74195 RVA: 0x006F69D2 File Offset: 0x006F4BD2
		public OfficeLicense License
		{
			get
			{
				return SPStorefrontData.ToSPStorefrontData<OfficeLicense>(base.GetPropertyValue("License"));
			}
			set
			{
				base.SetPropertyValue("License", value);
			}
		}

		// Token: 0x17005820 RID: 22560
		// (get) Token: 0x060121D4 RID: 74196 RVA: 0x006F69E0 File Offset: 0x006F4BE0
		// (set) Token: 0x060121D5 RID: 74197 RVA: 0x006F69F2 File Offset: 0x006F4BF2
		public SPAppInstanceMetadata Instance
		{
			get
			{
				return SPStorefrontData.ToSPStorefrontData<SPAppInstanceMetadata>(base.GetPropertyValue("Instance"));
			}
			set
			{
				base.SetPropertyValue("Instance", value);
			}
		}

		// Token: 0x17005821 RID: 22561
		// (get) Token: 0x060121D6 RID: 74198 RVA: 0x006F6A00 File Offset: 0x006F4C00
		// (set) Token: 0x060121D7 RID: 74199 RVA: 0x006F6A13 File Offset: 0x006F4C13
		public bool PrerequisitesMet
		{
			get
			{
				return SPStorefrontData.ToBoolWithDefault(base.GetPropertyValue("PrerequisitesMet"), true);
			}
			set
			{
				base.SetBoolPropertyValue("PrerequisitesMet", value);
			}
		}

		// Token: 0x17005822 RID: 22562
		// (get) Token: 0x060121D8 RID: 74200 RVA: 0x006F6A21 File Offset: 0x006F4C21
		// (set) Token: 0x060121D9 RID: 74201 RVA: 0x006F6A33 File Offset: 0x006F4C33
		public string PrerequisitesCheckingMessage
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("PrerequisitesCheckingError"));
			}
			set
			{
				base.SetPropertyValue("PrerequisitesCheckingError", value);
			}
		}

		// Token: 0x17005823 RID: 22563
		// (get) Token: 0x060121DA RID: 74202 RVA: 0x006F6A41 File Offset: 0x006F4C41
		// (set) Token: 0x060121DB RID: 74203 RVA: 0x006F6A54 File Offset: 0x006F4C54
		public bool NeedsTenantAdminInstallationApproval
		{
			get
			{
				return SPStorefrontData.ToBoolWithDefault(base.GetPropertyValue("NeedsTenantAdminInstallationApproval"), false);
			}
			set
			{
				base.SetBoolPropertyValue("NeedsTenantAdminInstallationApproval", value);
			}
		}

		// Token: 0x17005824 RID: 22564
		// (get) Token: 0x060121DC RID: 74204 RVA: 0x006F6A62 File Offset: 0x006F4C62
		// (set) Token: 0x060121DD RID: 74205 RVA: 0x006F6A74 File Offset: 0x006F4C74
		public string BetaMessage
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("BetaMessage"));
			}
			set
			{
				base.SetPropertyValue("BetaMessage", value);
			}
		}

		// Token: 0x17005825 RID: 22565
		// (get) Token: 0x060121DE RID: 74206 RVA: 0x006F6A82 File Offset: 0x006F4C82
		// (set) Token: 0x060121DF RID: 74207 RVA: 0x006F6A94 File Offset: 0x006F4C94
		public string Version
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Version"));
			}
			set
			{
				this.versionObject = new Version(value);
				base.SetPropertyValue("Version", value);
			}
		}

		// Token: 0x17005826 RID: 22566
		// (get) Token: 0x060121E0 RID: 74208 RVA: 0x006F6AAE File Offset: 0x006F4CAE
		// (set) Token: 0x060121E1 RID: 74209 RVA: 0x006F6AC0 File Offset: 0x006F4CC0
		public SPAppMetadataCatalogType Catalog
		{
			get
			{
				return SPStorefrontData.ToEnum<SPAppMetadataCatalogType>(base.GetPropertyValue("Catalog"));
			}
			set
			{
				int num = (int)value;
				base.SetPropertyValue("Catalog", num.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17005827 RID: 22567
		// (get) Token: 0x060121E2 RID: 74210 RVA: 0x006F6AE6 File Offset: 0x006F4CE6
		// (set) Token: 0x060121E3 RID: 74211 RVA: 0x006F6AF8 File Offset: 0x006F4CF8
		public SPAppRequestStatus RequestStatus
		{
			get
			{
				return SPStorefrontData.ToEnum<SPAppRequestStatus>(base.GetPropertyValue("RequestStatus"));
			}
			set
			{
				int num = (int)value;
				base.SetPropertyValue("RequestStatus", num.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17005828 RID: 22568
		// (get) Token: 0x060121E4 RID: 74212 RVA: 0x006F6B1E File Offset: 0x006F4D1E
		// (set) Token: 0x060121E5 RID: 74213 RVA: 0x006F6B30 File Offset: 0x006F4D30
		public string RequestId
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("RequestId"));
			}
			set
			{
				base.SetPropertyValue("RequestId", value);
			}
		}

		// Token: 0x17005829 RID: 22569
		// (get) Token: 0x060121E6 RID: 74214 RVA: 0x006F6B3E File Offset: 0x006F4D3E
		// (set) Token: 0x060121E7 RID: 74215 RVA: 0x006F6B51 File Offset: 0x006F4D51
		internal bool IsClientSideSolution
		{
			get
			{
				return SPStorefrontData.ToBoolWithDefault(base.GetPropertyValue("IsClientSideSolution"), false);
			}
			set
			{
				base.SetPropertyValue("IsClientSideSolution", value);
			}
		}

		// Token: 0x1700582A RID: 22570
		// (get) Token: 0x060121E8 RID: 74216 RVA: 0x006F6B64 File Offset: 0x006F4D64
		// (set) Token: 0x060121E9 RID: 74217 RVA: 0x006F6B77 File Offset: 0x006F4D77
		internal bool PackageDefaultSkipFeatureDeployment
		{
			get
			{
				return SPStorefrontData.ToBoolWithDefault(base.GetPropertyValue("PackageDefaultSkipFeatureDeployment"), false);
			}
			set
			{
				base.SetPropertyValue("PackageDefaultSkipFeatureDeployment", value);
			}
		}

		// Token: 0x1700582B RID: 22571
		// (get) Token: 0x060121EB RID: 74219 RVA: 0x006F6B93 File Offset: 0x006F4D93
		// (set) Token: 0x060121EA RID: 74218 RVA: 0x006F6B8A File Offset: 0x006F4D8A
		public string PermissionsXML
		{
			get
			{
				return this.permissionXML;
			}
			set
			{
				this.permissionXML = value;
			}
		}

		// Token: 0x1700582C RID: 22572
		// (get) Token: 0x060121EC RID: 74220 RVA: 0x006F6B9B File Offset: 0x006F4D9B
		// (set) Token: 0x060121ED RID: 74221 RVA: 0x006F6BA3 File Offset: 0x006F4DA3
		public ReadOnlyCollection<int> SupportedLocales { get; protected internal set; }

		// Token: 0x1700582D RID: 22573
		// (get) Token: 0x060121EE RID: 74222 RVA: 0x006F6BAC File Offset: 0x006F4DAC
		public Version VersionObject
		{
			get
			{
				return this.versionObject;
			}
		}

		// Token: 0x1700582E RID: 22574
		// (get) Token: 0x060121EF RID: 74223 RVA: 0x006F6BB4 File Offset: 0x006F4DB4
		// (set) Token: 0x060121F0 RID: 74224 RVA: 0x006F6BBC File Offset: 0x006F4DBC
		internal bool IsDefaultLanguage { get; set; }

		// Token: 0x060121F1 RID: 74225 RVA: 0x006F6BC8 File Offset: 0x006F4DC8
		public SPAppMetadata(Dictionary<string, object> appProperties)
			: base(appProperties)
		{
			object obj = null;
			appProperties.TryGetValue("Version", out obj);
			string text = obj as string;
			if (!string.IsNullOrEmpty(text))
			{
				this.versionObject = new Version(text);
			}
		}

		// Token: 0x060121F2 RID: 74226 RVA: 0x006F6C07 File Offset: 0x006F4E07
		public SPAppMetadata()
		{
		}

		// Token: 0x060121F3 RID: 74227 RVA: 0x006F6C18 File Offset: 0x006F4E18
		public static SPAppMetadata Create(TemplateAssetInfo asset)
		{
			SPAppMetadata spappMetadata = new SPAppMetadata(new Dictionary<string, object>());
			spappMetadata.Title = asset.Title;
			spappMetadata.ThumbnailUrl = asset.ThumbnailImageUrl;
			spappMetadata.AssetId = asset.Id;
			spappMetadata.Publisher = asset.ProviderName;
			spappMetadata.ShortDescription = asset.Description;
			spappMetadata.Price = asset.Price;
			spappMetadata.PriceType = asset.PriceType;
			spappMetadata.PricePromotion = asset.PricePromotion;
			spappMetadata.Rating = asset.Rating;
			spappMetadata.Votes = asset.TotalRatingVotes;
			spappMetadata.Version = asset.Version;
			spappMetadata.Catalog = SPAppMetadataCatalogType.OfficeOnline;
			spappMetadata.PermissionsXML = asset.Permissions;
			spappMetadata.CategoryID = string.Join(",", asset.Categories.Select<CategoryAssetInfo, string>((CategoryAssetInfo category) => category.Title).ToArray<string>());
			spappMetadata.PreRequisites = asset.Prerequisites;
			spappMetadata.FirstScreenshot = asset.FirstScreenshotUrl;
			spappMetadata.SupportedLocales = asset.SupportedLocales;
			return spappMetadata;
		}

		// Token: 0x0400BCE3 RID: 48355
		private string permissionXML;

		// Token: 0x0400BCE4 RID: 48356
		private Version versionObject;
	}
}
