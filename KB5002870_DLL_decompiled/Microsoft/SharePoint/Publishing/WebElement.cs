using System.Xml;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal sealed class WebElement
{
	private const string AttributeDescription = "description";

	private const string AttributeDisplayName = "displayName";

	private const string AttributeSiteDefinitin = "siteDefinition";

	private const string AttributeUrlName = "name";

	internal const string WebNodeTag = "web";

	internal const string WebsNodeTag = "webs";

	private string description = "";

	private string displayName = "";

	private string siteDefintion = "";

	private string urlName = "";

	private XmlNode xmlNode;

	internal string Description => description;

	internal string DisplayName => displayName;

	internal string SiteDefinition => siteDefintion;

	internal string UrlName => urlName;

	internal XmlNode XmlNode => xmlNode;

	private static string GetLocalizedStringIfPresent(string resourceName)
	{
		if (string.IsNullOrEmpty(resourceName))
		{
			return string.Empty;
		}
		string stringEx = Resources.GetStringEx(ResourceFileType.Templates, resourceName);
		if (stringEx != null)
		{
			return stringEx;
		}
		return resourceName;
	}

	internal WebElement(XmlNode xmlNode)
	{
		CommonUtilities.ConfirmNotNull(xmlNode, "xmlNode");
		XmlAttributeCollection attributes = xmlNode.Attributes;
		urlName = GetLocalizedStringIfPresent(attributes["name"].Value);
		siteDefintion = attributes["siteDefinition"].Value;
		XmlAttribute xmlAttribute = attributes["displayName"];
		if (xmlAttribute != null)
		{
			displayName = GetLocalizedStringIfPresent(xmlAttribute.Value);
		}
		if (string.IsNullOrEmpty(displayName))
		{
			displayName = urlName;
		}
		XmlAttribute xmlAttribute2 = attributes["description"];
		if (xmlAttribute2 != null)
		{
			description = GetLocalizedStringIfPresent(xmlAttribute2.Value);
		}
		this.xmlNode = xmlNode;
	}

	internal XmlNode GetWebsXmlNode()
	{
		return CommonUtilities.FindChildXmlNodeByName(XmlNode, "webs");
	}
}
