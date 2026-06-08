using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class ConfigTokenAssetInfo : AssetInfo
{
	public string Name { get; set; }

	public string Value { get; set; }

	public ConfigTokenAssetInfo()
	{
	}

	public ConfigTokenAssetInfo(XElement element)
		: base(element)
	{
		Name = (string)element.Attribute(OfficeProxy.OfficeNamespace + "name");
		Value = element.Value;
	}
}
