using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class OfficeMarket : SPStorefrontData
{
	public string DisplayName
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("DisplayName"));
		}
		set
		{
			SetPropertyValue("DisplayName", value);
		}
	}

	public string Culture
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

	public string CountryRegion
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

	public string Currency
	{
		get
		{
			return SPStorefrontData.ToStringIfNotNull(GetPropertyValue("Currency"));
		}
		set
		{
			SetPropertyValue("Currency", value);
		}
	}

	public bool IsBillingMarket
	{
		get
		{
			return SPStorefrontData.ToBool(GetPropertyValue("IsBillingMarket"));
		}
		set
		{
			SetBoolPropertyValue("IsBillingMarket", value);
		}
	}

	public bool IsDefault
	{
		get
		{
			return SPStorefrontData.ToBool(GetPropertyValue("IsDefault"));
		}
		set
		{
			SetBoolPropertyValue("IsDefault", value);
		}
	}

	public OfficeMarket(Dictionary<string, object> appProperties)
		: base(appProperties)
	{
	}

	public OfficeMarket()
	{
	}

	public static OfficeMarket Create(MarketAssetInfo asset)
	{
		OfficeMarket officeMarket = new OfficeMarket(new Dictionary<string, object>());
		officeMarket.CountryRegion = asset.CountryRegion;
		officeMarket.Culture = asset.Culture;
		officeMarket.Currency = asset.Currency;
		officeMarket.IsBillingMarket = asset.IsBillingMarket;
		OfficeMarket officeMarket2 = officeMarket;
		if (officeMarket2.IsBillingMarket)
		{
			RegionInfo regionInfo = new RegionInfo(officeMarket2.CountryRegion);
			officeMarket2.DisplayName = regionInfo.ThreeLetterISORegionName + " " + officeMarket2.Currency;
		}
		else
		{
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo(officeMarket2.Culture);
			officeMarket2.DisplayName = cultureInfo.NativeName;
		}
		return officeMarket2;
	}
}
