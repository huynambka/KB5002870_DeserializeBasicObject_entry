using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class ConfigServiceAssetInfo : AssetInfo
{
	public string Name { get; set; }

	public string Url { get; set; }

	public ConfigServiceAssetInfo()
	{
	}

	public ConfigServiceAssetInfo(XElement element)
		: base(element)
	{
		Name = (string)element.Attribute(OfficeProxy.OfficeNamespace + "name");
		XElement xElement = element.Element(OfficeProxy.OfficeNamespace + "url");
		if (xElement != null)
		{
			Url = xElement.Value;
		}
	}
}
