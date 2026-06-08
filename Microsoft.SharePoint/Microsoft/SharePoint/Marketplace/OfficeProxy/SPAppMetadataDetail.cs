using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001C9F RID: 7327
	internal class SPAppMetadataDetail : SPStorefrontData
	{
		// Token: 0x1700583D RID: 22589
		// (get) Token: 0x0601221A RID: 74266 RVA: 0x006F8052 File Offset: 0x006F6252
		// (set) Token: 0x0601221B RID: 74267 RVA: 0x006F8064 File Offset: 0x006F6264
		public SPAppMetadata BasicDetails
		{
			get
			{
				return SPStorefrontData.ToSPStorefrontData<SPAppMetadata>(base.GetPropertyValue("BasicDetails"));
			}
			set
			{
				base.SetPropertyValue("BasicDetails", value);
			}
		}

		// Token: 0x1700583E RID: 22590
		// (get) Token: 0x0601221C RID: 74268 RVA: 0x006F8072 File Offset: 0x006F6272
		// (set) Token: 0x0601221D RID: 74269 RVA: 0x006F8084 File Offset: 0x006F6284
		public string Description
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Description"));
			}
			set
			{
				base.SetPropertyValue("Description", value);
			}
		}

		// Token: 0x1700583F RID: 22591
		// (get) Token: 0x0601221E RID: 74270 RVA: 0x006F8092 File Offset: 0x006F6292
		// (set) Token: 0x0601221F RID: 74271 RVA: 0x006F80A4 File Offset: 0x006F62A4
		public List<string> ImageUrls
		{
			get
			{
				return (List<string>)base.GetPropertyValue("ImageUrls");
			}
			set
			{
				base.SetPropertyValue("ImageUrls", value);
			}
		}

		// Token: 0x17005840 RID: 22592
		// (get) Token: 0x06012220 RID: 74272 RVA: 0x006F80B2 File Offset: 0x006F62B2
		// (set) Token: 0x06012221 RID: 74273 RVA: 0x006F80C4 File Offset: 0x006F62C4
		public string VideoUrl
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("VideoUrl"));
			}
			set
			{
				base.SetPropertyValue("VideoUrl", value);
			}
		}

		// Token: 0x17005841 RID: 22593
		// (get) Token: 0x06012222 RID: 74274 RVA: 0x006F80D2 File Offset: 0x006F62D2
		// (set) Token: 0x06012223 RID: 74275 RVA: 0x006F80E4 File Offset: 0x006F62E4
		public int Downloads
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("Downloads"));
			}
			set
			{
				base.SetPropertyValue("Downloads", value);
			}
		}

		// Token: 0x17005842 RID: 22594
		// (get) Token: 0x06012224 RID: 74276 RVA: 0x006F80F7 File Offset: 0x006F62F7
		// (set) Token: 0x06012225 RID: 74277 RVA: 0x006F8109 File Offset: 0x006F6309
		public string PriceContract
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("PriceContract"));
			}
			set
			{
				base.SetPropertyValue("PriceContract", value);
			}
		}

		// Token: 0x17005843 RID: 22595
		// (get) Token: 0x06012226 RID: 74278 RVA: 0x006F8117 File Offset: 0x006F6317
		// (set) Token: 0x06012227 RID: 74279 RVA: 0x006F8129 File Offset: 0x006F6329
		public string PriceValue
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("PriceValue"));
			}
			set
			{
				base.SetPropertyValue("PriceValue", value);
			}
		}

		// Token: 0x17005844 RID: 22596
		// (get) Token: 0x06012228 RID: 74280 RVA: 0x006F8137 File Offset: 0x006F6337
		// (set) Token: 0x06012229 RID: 74281 RVA: 0x006F8149 File Offset: 0x006F6349
		public string PricePercentOff
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("PricePercentOff"));
			}
			set
			{
				base.SetPropertyValue("PricePercentOff", value);
			}
		}

		// Token: 0x17005845 RID: 22597
		// (get) Token: 0x0601222A RID: 74282 RVA: 0x006F8157 File Offset: 0x006F6357
		// (set) Token: 0x0601222B RID: 74283 RVA: 0x006F8169 File Offset: 0x006F6369
		public int PriceModel
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("PriceModel"));
			}
			set
			{
				base.SetPropertyValue("PriceModel", value);
			}
		}

		// Token: 0x17005846 RID: 22598
		// (get) Token: 0x0601222C RID: 74284 RVA: 0x006F817C File Offset: 0x006F637C
		// (set) Token: 0x0601222D RID: 74285 RVA: 0x006F8189 File Offset: 0x006F6389
		public Guid ProductId
		{
			get
			{
				return this.BasicDetails.ProductId;
			}
			set
			{
				this.BasicDetails.ProductId = value;
			}
		}

		// Token: 0x17005847 RID: 22599
		// (get) Token: 0x0601222E RID: 74286 RVA: 0x006F8197 File Offset: 0x006F6397
		// (set) Token: 0x0601222F RID: 74287 RVA: 0x006F81A9 File Offset: 0x006F63A9
		public int Trial
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("Trial"));
			}
			set
			{
				base.SetPropertyValue("Trial", value);
			}
		}

		// Token: 0x17005848 RID: 22600
		// (get) Token: 0x06012230 RID: 74288 RVA: 0x006F81BC File Offset: 0x006F63BC
		// (set) Token: 0x06012231 RID: 74289 RVA: 0x006F81CE File Offset: 0x006F63CE
		public int TrialUsers
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("TrialUsers"));
			}
			set
			{
				base.SetPropertyValue("TrialUsers", value);
			}
		}

		// Token: 0x17005849 RID: 22601
		// (get) Token: 0x06012232 RID: 74290 RVA: 0x006F81E1 File Offset: 0x006F63E1
		// (set) Token: 0x06012233 RID: 74291 RVA: 0x006F81F3 File Offset: 0x006F63F3
		public int TrialLength
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("TrialLength"));
			}
			set
			{
				base.SetPropertyValue("TrialLength", value);
			}
		}

		// Token: 0x1700584A RID: 22602
		// (get) Token: 0x06012234 RID: 74292 RVA: 0x006F8206 File Offset: 0x006F6406
		// (set) Token: 0x06012235 RID: 74293 RVA: 0x006F8218 File Offset: 0x006F6418
		public int State
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("State"));
			}
			set
			{
				base.SetPropertyValue("State", value);
			}
		}

		// Token: 0x1700584B RID: 22603
		// (get) Token: 0x06012236 RID: 74294 RVA: 0x006F822B File Offset: 0x006F642B
		// (set) Token: 0x06012237 RID: 74295 RVA: 0x006F823D File Offset: 0x006F643D
		public bool Tax
		{
			get
			{
				return SPStorefrontData.ToBool(base.GetPropertyValue("Tax"));
			}
			set
			{
				base.SetBoolPropertyValue("Tax", value);
			}
		}

		// Token: 0x1700584C RID: 22604
		// (get) Token: 0x06012238 RID: 74296 RVA: 0x006F824B File Offset: 0x006F644B
		// (set) Token: 0x06012239 RID: 74297 RVA: 0x006F825D File Offset: 0x006F645D
		public bool IsSupportedMarket
		{
			get
			{
				return SPStorefrontData.ToBool(base.GetPropertyValue("IsSupportedMarket"));
			}
			set
			{
				base.SetBoolPropertyValue("IsSupportedMarket", value);
			}
		}

		// Token: 0x1700584D RID: 22605
		// (get) Token: 0x0601223A RID: 74298 RVA: 0x006F826B File Offset: 0x006F646B
		// (set) Token: 0x0601223B RID: 74299 RVA: 0x006F8278 File Offset: 0x006F6478
		public OfficeLicense License
		{
			get
			{
				return this.BasicDetails.License;
			}
			set
			{
				this.BasicDetails.License = value;
			}
		}

		// Token: 0x1700584E RID: 22606
		// (get) Token: 0x0601223C RID: 74300 RVA: 0x006F8286 File Offset: 0x006F6486
		// (set) Token: 0x0601223D RID: 74301 RVA: 0x006F8298 File Offset: 0x006F6498
		public OfficeLicense ManageableLicense
		{
			get
			{
				return SPStorefrontData.ToSPStorefrontData<OfficeLicense>(base.GetPropertyValue("ManageableLicense"));
			}
			set
			{
				base.SetPropertyValue("ManageableLicense", value);
			}
		}

		// Token: 0x1700584F RID: 22607
		// (get) Token: 0x0601223E RID: 74302 RVA: 0x006F82A6 File Offset: 0x006F64A6
		// (set) Token: 0x0601223F RID: 74303 RVA: 0x006F82B3 File Offset: 0x006F64B3
		public SPAppInstanceMetadata Instance
		{
			get
			{
				return this.BasicDetails.Instance;
			}
			set
			{
				this.BasicDetails.Instance = value;
			}
		}

		// Token: 0x17005850 RID: 22608
		// (get) Token: 0x06012240 RID: 74304 RVA: 0x006F82C1 File Offset: 0x006F64C1
		// (set) Token: 0x06012241 RID: 74305 RVA: 0x006F82D3 File Offset: 0x006F64D3
		public string PublisherUrl
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("PublisherUrl"));
			}
			set
			{
				base.SetPropertyValue("PublisherUrl", value);
			}
		}

		// Token: 0x17005851 RID: 22609
		// (get) Token: 0x06012242 RID: 74306 RVA: 0x006F82E1 File Offset: 0x006F64E1
		// (set) Token: 0x06012243 RID: 74307 RVA: 0x006F82F3 File Offset: 0x006F64F3
		public string ReleasedDate
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("ReleasedDate"));
			}
			set
			{
				base.SetPropertyValue("ReleasedDate", value);
			}
		}

		// Token: 0x17005852 RID: 22610
		// (get) Token: 0x06012244 RID: 74308 RVA: 0x006F8301 File Offset: 0x006F6501
		// (set) Token: 0x06012245 RID: 74309 RVA: 0x006F8313 File Offset: 0x006F6513
		public string SupportUrl
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("SupportUrl"));
			}
			set
			{
				base.SetPropertyValue("SupportUrl", value);
			}
		}

		// Token: 0x17005853 RID: 22611
		// (get) Token: 0x06012246 RID: 74310 RVA: 0x006F8321 File Offset: 0x006F6521
		// (set) Token: 0x06012247 RID: 74311 RVA: 0x006F8333 File Offset: 0x006F6533
		public string eulaUrl
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("EulaUrl"));
			}
			set
			{
				base.SetPropertyValue("EulaUrl", value);
			}
		}

		// Token: 0x17005854 RID: 22612
		// (get) Token: 0x06012248 RID: 74312 RVA: 0x006F8341 File Offset: 0x006F6541
		// (set) Token: 0x06012249 RID: 74313 RVA: 0x006F8353 File Offset: 0x006F6553
		public string PrivacyUrl
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("PrivacyUrl"));
			}
			set
			{
				base.SetPropertyValue("PrivacyUrl", value);
			}
		}

		// Token: 0x17005855 RID: 22613
		// (get) Token: 0x0601224A RID: 74314 RVA: 0x006F8361 File Offset: 0x006F6561
		// (set) Token: 0x0601224B RID: 74315 RVA: 0x006F8373 File Offset: 0x006F6573
		public bool UpgradeAvailable
		{
			get
			{
				return SPStorefrontData.ToBool(base.GetPropertyValue("UpgradeAvailable"));
			}
			set
			{
				base.SetBoolPropertyValue("UpgradeAvailable", value);
			}
		}

		// Token: 0x17005856 RID: 22614
		// (get) Token: 0x0601224C RID: 74316 RVA: 0x006F8381 File Offset: 0x006F6581
		// (set) Token: 0x0601224D RID: 74317 RVA: 0x006F8393 File Offset: 0x006F6593
		public int SubType
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("SubType"));
			}
			set
			{
				base.SetPropertyValue("SubType", value);
			}
		}

		// Token: 0x17005857 RID: 22615
		// (get) Token: 0x0601224E RID: 74318 RVA: 0x006F83A6 File Offset: 0x006F65A6
		// (set) Token: 0x0601224F RID: 74319 RVA: 0x006F83B8 File Offset: 0x006F65B8
		public string SiteLicensePrice
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("SiteLicensePrice"));
			}
			set
			{
				base.SetPropertyValue("SiteLicensePrice", value);
			}
		}

		// Token: 0x17005858 RID: 22616
		// (get) Token: 0x06012250 RID: 74320 RVA: 0x006F83C6 File Offset: 0x006F65C6
		// (set) Token: 0x06012251 RID: 74321 RVA: 0x006F83D8 File Offset: 0x006F65D8
		public string UnsafeVersion
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("UnsafeVersion"));
			}
			set
			{
				base.SetPropertyValue("UnsafeVersion", value);
			}
		}

		// Token: 0x17005859 RID: 22617
		// (get) Token: 0x06012252 RID: 74322 RVA: 0x006F83E6 File Offset: 0x006F65E6
		// (set) Token: 0x06012253 RID: 74323 RVA: 0x006F83F8 File Offset: 0x006F65F8
		public int SiteLicenseSeats
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("SiteLicenseSeats"));
			}
			set
			{
				base.SetPropertyValue("SiteLicenseSeats", value);
			}
		}

		// Token: 0x1700585A RID: 22618
		// (get) Token: 0x06012254 RID: 74324 RVA: 0x006F840B File Offset: 0x006F660B
		// (set) Token: 0x06012255 RID: 74325 RVA: 0x006F841D File Offset: 0x006F661D
		public string SupportedLocaleNames
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("SupportedLocaleNames"));
			}
			set
			{
				base.SetPropertyValue("SupportedLocaleNames", value);
			}
		}

		// Token: 0x06012256 RID: 74326 RVA: 0x006F842B File Offset: 0x006F662B
		public SPAppMetadataDetail(Dictionary<string, object> appProperties)
			: base(appProperties)
		{
		}

		// Token: 0x06012257 RID: 74327 RVA: 0x006F8434 File Offset: 0x006F6634
		public SPAppMetadataDetail()
		{
		}

		// Token: 0x06012258 RID: 74328 RVA: 0x006F843C File Offset: 0x006F663C
		public static SPAppMetadataDetail Create(SPWeb web, TemplateAssetInfo asset)
		{
			return new SPAppMetadataDetail(new Dictionary<string, object>())
			{
				BasicDetails = SPAppMetadata.Create(asset),
				Description = asset.FullDescription,
				Downloads = asset.TotalDownloads,
				PriceContract = asset.PriceContract,
				PriceValue = asset.PriceValue,
				PricePercentOff = asset.PricePercentOff,
				PriceModel = asset.PriceModel,
				ProductId = asset.ProductId,
				Trial = asset.Trial,
				TrialUsers = asset.TrialUsers,
				TrialLength = asset.TrialLength,
				State = asset.State,
				Tax = asset.Tax,
				IsSupportedMarket = asset.IsSupportedMarket,
				VideoUrl = asset.VideoUrl,
				ImageUrls = asset.ImageUrls.ToList<string>(),
				PublisherUrl = asset.ProviderUrl,
				ReleasedDate = SPUtility.FormatDate(web, asset.Created, SPDateFormat.MonthYearOnly),
				SupportUrl = asset.SupportUrl,
				eulaUrl = asset.EULA,
				PrivacyUrl = asset.PrivacyUrl,
				SubType = asset.SubType,
				SiteLicensePrice = asset.SiteLicensePrice,
				UnsafeVersion = asset.UnsafeVersion,
				Fingerprint = (string.IsNullOrEmpty(asset.FingerprintString) ? null : Convert.FromBase64String(asset.FingerprintString)),
				SiteLicenseSeats = asset.SiteLicenseSeats,
				SupportedLocaleNames = SPAppMetadataDetail.GetSupportedLocaleNames(asset.SupportedLocales)
			};
		}

		// Token: 0x06012259 RID: 74329 RVA: 0x006F85C4 File Offset: 0x006F67C4
		public static string GetSupportedLocaleNames(ReadOnlyCollection<int> supportedLocaleIds)
		{
			if (supportedLocaleIds != null && supportedLocaleIds.Count<int>() > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				foreach (int num in supportedLocaleIds)
				{
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(num);
					if (flag)
					{
						stringBuilder.Append(cultureInfo.NativeName);
						flag = false;
					}
					else
					{
						stringBuilder.AppendFormat(CultureInfo.CurrentUICulture, ", {0}", new object[] { cultureInfo.NativeName });
					}
				}
				return stringBuilder.ToString();
			}
			return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_Storefront_SupportedLocalesNotSpecified", new object[0]);
		}

		// Token: 0x0601225A RID: 74330 RVA: 0x006F868C File Offset: 0x006F688C
		public void CheckUpgradeAvailable(SPAppInstance instance)
		{
			bool flag = (this.License != null && this.License.HasData()) || this.BasicDetails.Catalog == SPAppMetadataCatalogType.Corporate || (!SPKillSwitch.IsActivated(SPAppMetadataDetail.SiteCollectionAppCatalogKillSwithGuid, "12/19/2017", "Site Collection App upgrade") && this.BasicDetails.Catalog == SPAppMetadataCatalogType.SiteCollectionCorporate);
			if ((this.BasicDetails.Catalog == SPAppMetadataCatalogType.Corporate && instance.App.Source != SPAppSource.CorporateCatalog) || (this.BasicDetails.Catalog == SPAppMetadataCatalogType.OfficeOnline && instance.App.Source != SPAppSource.Marketplace) || (!SPKillSwitch.IsActivated(SPAppMetadataDetail.SiteCollectionAppCatalogKillSwithGuid, "12/19/2017", "Site Collection App upgrade") && this.BasicDetails.Catalog == SPAppMetadataCatalogType.SiteCollectionCorporate && instance.App.Source != SPAppSource.SiteCollectionCorporateCatalog))
			{
				this.UpgradeAvailable = false;
				return;
			}
			if (instance.AsyncDownloadApp == null)
			{
				if (instance == null || !flag || instance.Status != SPAppInstanceStatus.Installed || !(instance.App.Version < this.BasicDetails.VersionObject) || this.License.IsTokenExpired)
				{
					this.UpgradeAvailable = false;
					return;
				}
				this.UpgradeAvailable = true;
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps, null) && !string.IsNullOrEmpty(this.BasicDetails.PreRequisites))
				{
					SPAppPrerequisiteCollection spappPrerequisiteCollection = new SPAppPrerequisiteCollection(this.BasicDetails.PreRequisites);
					if (spappPrerequisiteCollection.Exists((SPAppPrerequisite prereq) => prereq.Type == AppPrerequisiteType.AutoProvisioning))
					{
						this.UpgradeAvailable = false;
						return;
					}
				}
			}
			else
			{
				this.UpgradeAvailable = instance.AsyncDownloadApp.IsDownloadInvalidated;
			}
		}

		// Token: 0x0601225B RID: 74331 RVA: 0x006F8820 File Offset: 0x006F6A20
		public static string GetTakedownUrl(string assetId, string contentMarket)
		{
			StringBuilder goToOfficeUrl = StorefrontUrl.GetGoToOfficeUrl(OfficeServiceUrlType.Takedown, contentMarket);
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "ai", assetId);
			return goToOfficeUrl.ToString();
		}

		// Token: 0x0601225C RID: 74332 RVA: 0x006F8848 File Offset: 0x006F6A48
		public static string GetFailedPaymentUrl(string assetId, string contentMarket)
		{
			StringBuilder goToOfficeUrl = StorefrontUrl.GetGoToOfficeUrl(OfficeServiceUrlType.FailedPayment, contentMarket);
			StorefrontUrl.AddKeyValueQueryString(goToOfficeUrl, "SPDeployID", "1");
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "ai", assetId);
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "cburl", StorefrontUrl.GetOfficeCallbackUrl());
			return goToOfficeUrl.ToString();
		}

		// Token: 0x0601225D RID: 74333 RVA: 0x006F8890 File Offset: 0x006F6A90
		public string GetReportAbuseUrl(string contentMarket)
		{
			StringBuilder goToOfficeUrl = StorefrontUrl.GetGoToOfficeUrl(OfficeServiceUrlType.ReportAbuse, contentMarket);
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "p1", this.BasicDetails.AssetId);
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "p2", this.BasicDetails.Title);
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "p3", this.BasicDetails.Publisher);
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "p4", this.SupportUrl);
			return goToOfficeUrl.ToString();
		}

		// Token: 0x0601225E RID: 74334 RVA: 0x006F8900 File Offset: 0x006F6B00
		public static string GetCancelSubscriptionUrl(string assetId, string contentMarket)
		{
			StringBuilder goToOfficeUrl = StorefrontUrl.GetGoToOfficeUrl(OfficeServiceUrlType.CancelSubscription, contentMarket);
			StorefrontUrl.AddKeyValueQueryString(goToOfficeUrl, "SPDeployID", "1");
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "ai", assetId);
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "cburl", StorefrontUrl.GetOfficeCallbackUrl());
			return goToOfficeUrl.ToString();
		}

		// Token: 0x0601225F RID: 74335 RVA: 0x006F8948 File Offset: 0x006F6B48
		public static string GetPurchaseUrl(string assetId, string priceValue, string seats, bool forSiteLicense, string purchaseType, string billingMarket, string contentMarket)
		{
			StringBuilder goToOfficeUrl = StorefrontUrl.GetGoToOfficeUrl(OfficeServiceUrlType.Purchase, contentMarket);
			StorefrontUrl.AddKeyValueQueryString(goToOfficeUrl, "SPDeployID", "1");
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "ai", assetId);
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "PT", purchaseType);
			if (forSiteLicense)
			{
				StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "sl", "1");
			}
			else
			{
				StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "Seats", seats);
			}
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "PV", priceValue);
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "PM", billingMarket);
			StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "callbackurl", StorefrontUrl.GetOfficeCallbackUrl());
			return goToOfficeUrl.ToString();
		}

		// Token: 0x06012260 RID: 74336 RVA: 0x006F89D8 File Offset: 0x006F6BD8
		public AppSubscriptionStatus GetSubscriptionStatus()
		{
			bool flag = !SPStorefrontData.ObjectIsNull(this.License) && this.License.HasData() && this.License.LicenseType != -1;
			if (!SPStorefrontData.ObjectIsNull(this.ManageableLicense) && this.ManageableLicense.HasData() && this.ManageableLicense.LicenseType != -1)
			{
				return this.ManageableLicense.SubscriptionStatus;
			}
			if (!flag)
			{
				return AppSubscriptionStatus.NotSubscription;
			}
			return this.License.SubscriptionStatus;
		}

		// Token: 0x0400BCF3 RID: 48371
		internal static Guid SiteCollectionAppCatalogKillSwithGuid = new Guid("458F69F2-EB2C-4D56-8B51-DFCFD545D67B");

		// Token: 0x0400BCF4 RID: 48372
		public byte[] Fingerprint;
	}
}
