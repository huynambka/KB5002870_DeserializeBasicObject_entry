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

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class SPAppMetadataDetail : SPStorefrontData
{
	internal static Guid SiteCollectionAppCatalogKillSwithGuid = new Guid("458F69F2-EB2C-4D56-8B51-DFCFD545D67B");

	public byte[] Fingerprint;

	public SPAppMetadata BasicDetails
	{
		get
		{
			return SPStorefrontData.ToSPStorefrontData<SPAppMetadata>(GetPropertyValue("BasicDetails"));
		}
		set
		{
			SetPropertyValue("BasicDetails", value);
		}
	}

	public string Description
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Description"));
		}
		set
		{
			SetPropertyValue("Description", value);
		}
	}

	public List<string> ImageUrls
	{
		get
		{
			return (List<string>)GetPropertyValue("ImageUrls");
		}
		set
		{
			SetPropertyValue("ImageUrls", value);
		}
	}

	public string VideoUrl
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("VideoUrl"));
		}
		set
		{
			SetPropertyValue("VideoUrl", value);
		}
	}

	public int Downloads
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("Downloads"));
		}
		set
		{
			SetPropertyValue("Downloads", value);
		}
	}

	public string PriceContract
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("PriceContract"));
		}
		set
		{
			SetPropertyValue("PriceContract", value);
		}
	}

	public string PriceValue
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("PriceValue"));
		}
		set
		{
			SetPropertyValue("PriceValue", value);
		}
	}

	public string PricePercentOff
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("PricePercentOff"));
		}
		set
		{
			SetPropertyValue("PricePercentOff", value);
		}
	}

	public int PriceModel
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("PriceModel"));
		}
		set
		{
			SetPropertyValue("PriceModel", value);
		}
	}

	public Guid ProductId
	{
		get
		{
			return BasicDetails.ProductId;
		}
		set
		{
			BasicDetails.ProductId = value;
		}
	}

	public int Trial
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("Trial"));
		}
		set
		{
			SetPropertyValue("Trial", value);
		}
	}

	public int TrialUsers
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("TrialUsers"));
		}
		set
		{
			SetPropertyValue("TrialUsers", value);
		}
	}

	public int TrialLength
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("TrialLength"));
		}
		set
		{
			SetPropertyValue("TrialLength", value);
		}
	}

	public int State
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("State"));
		}
		set
		{
			SetPropertyValue("State", value);
		}
	}

	public bool Tax
	{
		get
		{
			return SPStorefrontData.ToBool(GetPropertyValue("Tax"));
		}
		set
		{
			SetBoolPropertyValue("Tax", value);
		}
	}

	public bool IsSupportedMarket
	{
		get
		{
			return SPStorefrontData.ToBool(GetPropertyValue("IsSupportedMarket"));
		}
		set
		{
			SetBoolPropertyValue("IsSupportedMarket", value);
		}
	}

	public OfficeLicense License
	{
		get
		{
			return BasicDetails.License;
		}
		set
		{
			BasicDetails.License = value;
		}
	}

	public OfficeLicense ManageableLicense
	{
		get
		{
			return SPStorefrontData.ToSPStorefrontData<OfficeLicense>(GetPropertyValue("ManageableLicense"));
		}
		set
		{
			SetPropertyValue("ManageableLicense", value);
		}
	}

	public SPAppInstanceMetadata Instance
	{
		get
		{
			return BasicDetails.Instance;
		}
		set
		{
			BasicDetails.Instance = value;
		}
	}

	public string PublisherUrl
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("PublisherUrl"));
		}
		set
		{
			SetPropertyValue("PublisherUrl", value);
		}
	}

	public string ReleasedDate
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("ReleasedDate"));
		}
		set
		{
			SetPropertyValue("ReleasedDate", value);
		}
	}

	public string SupportUrl
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("SupportUrl"));
		}
		set
		{
			SetPropertyValue("SupportUrl", value);
		}
	}

	public string eulaUrl
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("EulaUrl"));
		}
		set
		{
			SetPropertyValue("EulaUrl", value);
		}
	}

	public string PrivacyUrl
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("PrivacyUrl"));
		}
		set
		{
			SetPropertyValue("PrivacyUrl", value);
		}
	}

	public bool UpgradeAvailable
	{
		get
		{
			return SPStorefrontData.ToBool(GetPropertyValue("UpgradeAvailable"));
		}
		set
		{
			SetBoolPropertyValue("UpgradeAvailable", value);
		}
	}

	public int SubType
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("SubType"));
		}
		set
		{
			SetPropertyValue("SubType", value);
		}
	}

	public string SiteLicensePrice
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("SiteLicensePrice"));
		}
		set
		{
			SetPropertyValue("SiteLicensePrice", value);
		}
	}

	public string UnsafeVersion
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("UnsafeVersion"));
		}
		set
		{
			SetPropertyValue("UnsafeVersion", value);
		}
	}

	public int SiteLicenseSeats
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("SiteLicenseSeats"));
		}
		set
		{
			SetPropertyValue("SiteLicenseSeats", value);
		}
	}

	public string SupportedLocaleNames
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("SupportedLocaleNames"));
		}
		set
		{
			SetPropertyValue("SupportedLocaleNames", value);
		}
	}

	public SPAppMetadataDetail(Dictionary<string, object> appProperties)
		: base(appProperties)
	{
	}

	public SPAppMetadataDetail()
	{
	}

	public static SPAppMetadataDetail Create(SPWeb web, TemplateAssetInfo asset)
	{
		SPAppMetadataDetail sPAppMetadataDetail = new SPAppMetadataDetail(new Dictionary<string, object>());
		sPAppMetadataDetail.BasicDetails = SPAppMetadata.Create(asset);
		sPAppMetadataDetail.Description = asset.FullDescription;
		sPAppMetadataDetail.Downloads = asset.TotalDownloads;
		sPAppMetadataDetail.PriceContract = asset.PriceContract;
		sPAppMetadataDetail.PriceValue = asset.PriceValue;
		sPAppMetadataDetail.PricePercentOff = asset.PricePercentOff;
		sPAppMetadataDetail.PriceModel = asset.PriceModel;
		sPAppMetadataDetail.ProductId = asset.ProductId;
		sPAppMetadataDetail.Trial = asset.Trial;
		sPAppMetadataDetail.TrialUsers = asset.TrialUsers;
		sPAppMetadataDetail.TrialLength = asset.TrialLength;
		sPAppMetadataDetail.State = asset.State;
		sPAppMetadataDetail.Tax = asset.Tax;
		sPAppMetadataDetail.IsSupportedMarket = asset.IsSupportedMarket;
		sPAppMetadataDetail.VideoUrl = asset.VideoUrl;
		sPAppMetadataDetail.ImageUrls = asset.ImageUrls.ToList();
		sPAppMetadataDetail.PublisherUrl = asset.ProviderUrl;
		sPAppMetadataDetail.ReleasedDate = SPUtility.FormatDate(web, asset.Created, SPDateFormat.MonthYearOnly);
		sPAppMetadataDetail.SupportUrl = asset.SupportUrl;
		sPAppMetadataDetail.eulaUrl = asset.EULA;
		sPAppMetadataDetail.PrivacyUrl = asset.PrivacyUrl;
		sPAppMetadataDetail.SubType = asset.SubType;
		sPAppMetadataDetail.SiteLicensePrice = asset.SiteLicensePrice;
		sPAppMetadataDetail.UnsafeVersion = asset.UnsafeVersion;
		sPAppMetadataDetail.Fingerprint = (string.IsNullOrEmpty(asset.FingerprintString) ? null : Convert.FromBase64String(asset.FingerprintString));
		sPAppMetadataDetail.SiteLicenseSeats = asset.SiteLicenseSeats;
		sPAppMetadataDetail.SupportedLocaleNames = GetSupportedLocaleNames(asset.SupportedLocales);
		return sPAppMetadataDetail;
	}

	public static string GetSupportedLocaleNames(ReadOnlyCollection<int> supportedLocaleIds)
	{
		if (supportedLocaleIds != null && supportedLocaleIds.Count() > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (int supportedLocaleId in supportedLocaleIds)
			{
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo(supportedLocaleId);
				if (flag)
				{
					stringBuilder.Append(cultureInfo.NativeName);
					flag = false;
				}
				else
				{
					stringBuilder.AppendFormat(CultureInfo.CurrentUICulture, ", {0}", new object[1] { cultureInfo.NativeName });
				}
			}
			return stringBuilder.ToString();
		}
		return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_Storefront_SupportedLocalesNotSpecified");
	}

	public void CheckUpgradeAvailable(SPAppInstance instance)
	{
		bool flag = (License != null && License.HasData()) || BasicDetails.Catalog == SPAppMetadataCatalogType.Corporate || (!SPKillSwitch.IsActivated(SiteCollectionAppCatalogKillSwithGuid, "12/19/2017", "Site Collection App upgrade") && BasicDetails.Catalog == SPAppMetadataCatalogType.SiteCollectionCorporate);
		if ((BasicDetails.Catalog == SPAppMetadataCatalogType.Corporate && instance.App.Source != SPAppSource.CorporateCatalog) || (BasicDetails.Catalog == SPAppMetadataCatalogType.OfficeOnline && instance.App.Source != SPAppSource.Marketplace) || (!SPKillSwitch.IsActivated(SiteCollectionAppCatalogKillSwithGuid, "12/19/2017", "Site Collection App upgrade") && BasicDetails.Catalog == SPAppMetadataCatalogType.SiteCollectionCorporate && instance.App.Source != SPAppSource.SiteCollectionCorporateCatalog))
		{
			UpgradeAvailable = false;
		}
		else if (instance.AsyncDownloadApp == null)
		{
			if (instance != null && flag && instance.Status == SPAppInstanceStatus.Installed && instance.App.Version < BasicDetails.VersionObject && !License.IsTokenExpired)
			{
				UpgradeAvailable = true;
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps) && !string.IsNullOrEmpty(BasicDetails.PreRequisites))
				{
					SPAppPrerequisiteCollection sPAppPrerequisiteCollection = new SPAppPrerequisiteCollection(BasicDetails.PreRequisites);
					if (sPAppPrerequisiteCollection.Exists((SPAppPrerequisite prereq) => prereq.Type == AppPrerequisiteType.AutoProvisioning))
					{
						UpgradeAvailable = false;
					}
				}
			}
			else
			{
				UpgradeAvailable = false;
			}
		}
		else
		{
			UpgradeAvailable = instance.AsyncDownloadApp.IsDownloadInvalidated;
		}
	}

	public static string GetTakedownUrl(string assetId, string contentMarket)
	{
		StringBuilder goToOfficeUrl = StorefrontUrl.GetGoToOfficeUrl(OfficeServiceUrlType.Takedown, contentMarket);
		StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "ai", assetId);
		return goToOfficeUrl.ToString();
	}

	public static string GetFailedPaymentUrl(string assetId, string contentMarket)
	{
		StringBuilder goToOfficeUrl = StorefrontUrl.GetGoToOfficeUrl(OfficeServiceUrlType.FailedPayment, contentMarket);
		StorefrontUrl.AddKeyValueQueryString(goToOfficeUrl, "SPDeployID", "1");
		StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "ai", assetId);
		StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "cburl", StorefrontUrl.GetOfficeCallbackUrl());
		return goToOfficeUrl.ToString();
	}

	public string GetReportAbuseUrl(string contentMarket)
	{
		StringBuilder goToOfficeUrl = StorefrontUrl.GetGoToOfficeUrl(OfficeServiceUrlType.ReportAbuse, contentMarket);
		StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "p1", BasicDetails.AssetId);
		StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "p2", BasicDetails.Title);
		StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "p3", BasicDetails.Publisher);
		StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "p4", SupportUrl);
		return goToOfficeUrl.ToString();
	}

	public static string GetCancelSubscriptionUrl(string assetId, string contentMarket)
	{
		StringBuilder goToOfficeUrl = StorefrontUrl.GetGoToOfficeUrl(OfficeServiceUrlType.CancelSubscription, contentMarket);
		StorefrontUrl.AddKeyValueQueryString(goToOfficeUrl, "SPDeployID", "1");
		StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "ai", assetId);
		StorefrontUrl.AddForwardKeyValueQueryString(goToOfficeUrl, "cburl", StorefrontUrl.GetOfficeCallbackUrl());
		return goToOfficeUrl.ToString();
	}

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

	public AppSubscriptionStatus GetSubscriptionStatus()
	{
		bool flag = !SPStorefrontData.ObjectIsNull(License) && License.HasData() && License.LicenseType != -1;
		if (SPStorefrontData.ObjectIsNull(ManageableLicense) || !ManageableLicense.HasData() || ManageableLicense.LicenseType == -1)
		{
			if (!flag)
			{
				return AppSubscriptionStatus.NotSubscription;
			}
			return License.SubscriptionStatus;
		}
		return ManageableLicense.SubscriptionStatus;
	}
}
