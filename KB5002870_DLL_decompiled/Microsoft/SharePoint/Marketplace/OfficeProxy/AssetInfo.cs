using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class AssetInfo
{
	public string Id { get; set; }

	public string Title { get; set; }

	public AssetInfo()
	{
	}

	public AssetInfo(XElement element)
	{
		Id = (string)element.Attribute(OfficeProxy.OfficeNamespace + "assetid");
		Title = (string)element.Attribute(OfficeProxy.OfficeNamespace + "title");
	}

	public static bool TryParseVersion(XElement element, string attributeName, out Version version, out string versionString)
	{
		if (element == null)
		{
			version = null;
			versionString = string.Empty;
			return false;
		}
		bool result = true;
		version = null;
		versionString = (string)element.Attribute(OfficeProxy.OfficeNamespace + attributeName);
		if (!string.IsNullOrEmpty(versionString))
		{
			result = Version.TryParse(versionString, out version);
		}
		return result;
	}
}
