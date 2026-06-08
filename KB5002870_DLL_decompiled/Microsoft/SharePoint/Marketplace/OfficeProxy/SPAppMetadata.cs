using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class SPAppMetadata : SPStorefrontData
{
	private string permissionXML;

	private Version versionObject;

	public string AssetId
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("AssetId"));
		}
		set
		{
			SetPropertyValue("AssetId", value);
		}
	}

	public string ID
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("ID"));
		}
		set
		{
			SetPropertyValue("ID", value);
		}
	}

	public string Title
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Title"));
		}
		set
		{
			SetPropertyValue("Title", value);
		}
	}

	public string ShortDescription
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("ShortDescription"));
		}
		set
		{
			SetPropertyValue("ShortDescription", value);
		}
	}

	public string Publisher
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Publisher"));
		}
		set
		{
			SetPropertyValue("Publisher", value);
		}
	}

	public string Language
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Language"));
		}
		set
		{
			SetPropertyValue("Language", value);
		}
	}

	public string ThumbnailUrl
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("ThumbnailUrl"));
		}
		set
		{
			SetPropertyValue("ThumbnailUrl", value);
		}
	}

	public string FirstScreenshot
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("FirstScreenshot"));
		}
		set
		{
			SetPropertyValue("FirstScreenshot", value);
		}
	}

	public string Price
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Price"));
		}
		set
		{
			SetPropertyValue("Price", value);
		}
	}

	public int PriceType
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("PriceType"));
		}
		set
		{
			SetPropertyValue("PriceType", value);
		}
	}

	public string PricePromotion
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("PricePromotion"));
		}
		set
		{
			SetPropertyValue("PricePromotion", value);
		}
	}

	public int Rating
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("Rating"));
		}
		set
		{
			SetPropertyValue("Rating", value);
		}
	}

	public int Votes
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("Votes"));
		}
		set
		{
			SetPropertyValue("Votes", value);
		}
	}

	public string CategoryID
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("CategoryID"));
		}
		set
		{
			SetPropertyValue("CategoryID", value);
		}
	}

	public string PreRequisites
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("PreRequisites"));
		}
		set
		{
			SetPropertyValue("PreRequisites", value);
		}
	}

	public string LinkUrl
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("LinkUrl"));
		}
		set
		{
			SetPropertyValue("LinkUrl", value);
		}
	}

	public Guid ProductId
	{
		get
		{
			return SPStorefrontData.ToGuid(GetPropertyValue("ProductId"));
		}
		set
		{
			SetGuidPropertyValue("ProductId", value);
		}
	}

	public OfficeLicense License
	{
		get
		{
			return SPStorefrontData.ToSPStorefrontData<OfficeLicense>(GetPropertyValue("License"));
		}
		set
		{
			SetPropertyValue("License", value);
		}
	}

	public SPAppInstanceMetadata Instance
	{
		get
		{
			return SPStorefrontData.ToSPStorefrontData<SPAppInstanceMetadata>(GetPropertyValue("Instance"));
		}
		set
		{
			SetPropertyValue("Instance", value);
		}
	}

	public bool PrerequisitesMet
	{
		get
		{
			return SPStorefrontData.ToBoolWithDefault(GetPropertyValue("PrerequisitesMet"), defaultValue: true);
		}
		set
		{
			SetBoolPropertyValue("PrerequisitesMet", value);
		}
	}

	public string PrerequisitesCheckingMessage
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("PrerequisitesCheckingError"));
		}
		set
		{
			SetPropertyValue("PrerequisitesCheckingError", value);
		}
	}

	public bool NeedsTenantAdminInstallationApproval
	{
		get
		{
			return SPStorefrontData.ToBoolWithDefault(GetPropertyValue("NeedsTenantAdminInstallationApproval"), defaultValue: false);
		}
		set
		{
			SetBoolPropertyValue("NeedsTenantAdminInstallationApproval", value);
		}
	}

	public string BetaMessage
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("BetaMessage"));
		}
		set
		{
			SetPropertyValue("BetaMessage", value);
		}
	}

	public string Version
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Version"));
		}
		set
		{
			versionObject = new Version(value);
			SetPropertyValue("Version", value);
		}
	}

	public SPAppMetadataCatalogType Catalog
	{
		get
		{
			return SPStorefrontData.ToEnum<SPAppMetadataCatalogType>(GetPropertyValue("Catalog"));
		}
		set
		{
			int num = (int)value;
			SetPropertyValue("Catalog", num.ToString(CultureInfo.InvariantCulture));
		}
	}

	public SPAppRequestStatus RequestStatus
	{
		get
		{
			return SPStorefrontData.ToEnum<SPAppRequestStatus>(GetPropertyValue("RequestStatus"));
		}
		set
		{
			int num = (int)value;
			SetPropertyValue("RequestStatus", num.ToString(CultureInfo.InvariantCulture));
		}
	}

	public string RequestId
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("RequestId"));
		}
		set
		{
			SetPropertyValue("RequestId", value);
		}
	}

	internal bool IsClientSideSolution
	{
		get
		{
			return SPStorefrontData.ToBoolWithDefault(GetPropertyValue("IsClientSideSolution"), defaultValue: false);
		}
		set
		{
			SetPropertyValue("IsClientSideSolution", value);
		}
	}

	internal bool PackageDefaultSkipFeatureDeployment
	{
		get
		{
			return SPStorefrontData.ToBoolWithDefault(GetPropertyValue("PackageDefaultSkipFeatureDeployment"), defaultValue: false);
		}
		set
		{
			SetPropertyValue("PackageDefaultSkipFeatureDeployment", value);
		}
	}

	public string PermissionsXML
	{
		get
		{
			return permissionXML;
		}
		set
		{
			permissionXML = value;
		}
	}

	public ReadOnlyCollection<int> SupportedLocales { get; protected internal set; }

	public Version VersionObject => versionObject;

	internal bool IsDefaultLanguage { get; set; }

	public SPAppMetadata(Dictionary<string, object> appProperties)
		: base(appProperties)
	{
		object value = null;
		appProperties.TryGetValue("Version", out value);
		string text = value as string;
		if (!string.IsNullOrEmpty(text))
		{
			versionObject = new Version(text);
		}
	}

	public SPAppMetadata()
	{
	}

	public static SPAppMetadata Create(TemplateAssetInfo asset)
	{
		SPAppMetadata sPAppMetadata = new SPAppMetadata(new Dictionary<string, object>());
		sPAppMetadata.Title = asset.Title;
		sPAppMetadata.ThumbnailUrl = asset.ThumbnailImageUrl;
		sPAppMetadata.AssetId = asset.Id;
		sPAppMetadata.Publisher = asset.ProviderName;
		sPAppMetadata.ShortDescription = asset.Description;
		sPAppMetadata.Price = asset.Price;
		sPAppMetadata.PriceType = asset.PriceType;
		sPAppMetadata.PricePromotion = asset.PricePromotion;
		sPAppMetadata.Rating = asset.Rating;
		sPAppMetadata.Votes = asset.TotalRatingVotes;
		sPAppMetadata.Version = asset.Version;
		sPAppMetadata.Catalog = SPAppMetadataCatalogType.OfficeOnline;
		sPAppMetadata.PermissionsXML = asset.Permissions;
		sPAppMetadata.CategoryID = string.Join(",", asset.Categories.Select((CategoryAssetInfo category) => category.Title).ToArray());
		sPAppMetadata.PreRequisites = asset.Prerequisites;
		sPAppMetadata.FirstScreenshot = asset.FirstScreenshotUrl;
		sPAppMetadata.SupportedLocales = asset.SupportedLocales;
		return sPAppMetadata;
	}
}
