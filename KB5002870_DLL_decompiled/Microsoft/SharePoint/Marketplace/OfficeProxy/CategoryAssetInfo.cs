using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class CategoryAssetInfo : AssetInfo
{
	public CategoryAssetInfo()
	{
	}

	public CategoryAssetInfo(XElement element)
		: base(element)
	{
		base.Id = (string)element.Attribute(OfficeProxy.OfficeNamespace + "name");
		base.Title = (string)element.Attribute(OfficeProxy.OfficeNamespace + "name");
	}
}
