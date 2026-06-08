using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class OfficeLicense : SPStorefrontData
{
	public const int NoLicense = -1;

	private DateTime appearanceDate = DateTime.MinValue;

	public string Id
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

	public string PurchaserId
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("PurchaserId"));
		}
		set
		{
			SetPropertyValue("PurchaserId", value);
		}
	}

	public int LicenseType
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNullWithDefault(GetPropertyValue("LicenseType"), -1);
		}
		set
		{
			SetPropertyValue("LicenseType", value);
		}
	}

	public int MaxUserCount
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("MaxUserCount"));
		}
		set
		{
			SetPropertyValue("MaxUserCount", value);
		}
	}

	public int RemainingDays
	{
		get
		{
			return SPStorefrontData.ToIntIfNotNull(GetPropertyValue("RemainingDays"));
		}
		set
		{
			SetPropertyValue("RemainingDays", value);
		}
	}

	public bool IsExpired
	{
		get
		{
			return SPStorefrontData.ToBool(GetPropertyValue("IsExpired"));
		}
		set
		{
			SetBoolPropertyValue("IsExpired", value);
		}
	}

	public bool IsTokenExpired
	{
		get
		{
			return SPStorefrontData.ToBool(GetPropertyValue("IsTokenExpired"));
		}
		set
		{
			SetBoolPropertyValue("IsTokenExpired", value);
		}
	}

	public string BillingMarket
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("CountryRegion"));
		}
		set
		{
			SetPropertyValue("CountryRegion", value);
		}
	}

	public string ContentMarket
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Culture"));
		}
		set
		{
			SetPropertyValue("Culture", value);
		}
	}

	public AppSubscriptionStatus SubscriptionStatus
	{
		get
		{
			return SPStorefrontData.ToEnum<AppSubscriptionStatus>(GetPropertyValue("SubscriptionStatus"));
		}
		set
		{
			int num = (int)value;
			SetPropertyValue("SubscriptionStatus", num.ToString(CultureInfo.InvariantCulture));
		}
	}

	public DateTime AppearanceDate
	{
		get
		{
			return appearanceDate;
		}
		set
		{
			appearanceDate = value;
		}
	}

	public OfficeLicense(Dictionary<string, object> appProperties)
		: base(appProperties)
	{
	}

	public OfficeLicense()
	{
	}

	public static OfficeLicense Create(SPAppLicense license)
	{
		OfficeLicense officeLicense = new OfficeLicense(new Dictionary<string, object>());
		officeLicense.LicenseType = (int)license.LicenseType;
		officeLicense.MaxUserCount = license.MaxUserCount;
		officeLicense.RemainingDays = (license.IsUnlimitedTime ? (-1000) : license.RemainingDays);
		officeLicense.IsExpired = license.IsLicenseExpired;
		officeLicense.PurchaserId = license.PurchaserIdentity;
		officeLicense.IsTokenExpired = license.IsTokenExpired;
		officeLicense.SubscriptionStatus = license.SubscriptionStatus;
		return officeLicense;
	}
}
