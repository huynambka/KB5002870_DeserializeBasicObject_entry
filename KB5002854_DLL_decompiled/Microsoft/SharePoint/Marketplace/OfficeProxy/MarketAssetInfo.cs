using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class MarketAssetInfo : AssetInfo
{
	public string Culture { get; set; }

	public string CountryRegion { get; set; }

	public string Currency { get; set; }

	public bool IsBillingMarket { get; set; }

	public MarketAssetInfo()
	{
	}

	public MarketAssetInfo(XElement element, bool isBillingMarket)
		: base(element)
	{
		IsBillingMarket = isBillingMarket;
		Culture = (string)element.Attribute(OfficeProxy.OfficeNamespace + "cm");
		CountryRegion = (string)element.Attribute(OfficeProxy.OfficeNamespace + "pm");
		Currency = (string)element.Attribute(OfficeProxy.OfficeNamespace + "curr");
	}
}
