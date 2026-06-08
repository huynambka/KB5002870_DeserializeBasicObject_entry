using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class WebPartGalleryXmlItemBase : WebPartGalleryItemBase
{
	private string description;

	private string iconUrl;

	private string title;

	private readonly XmlDocument document;

	public override string Description => description;

	public override string IconUrl => iconUrl;

	public override bool IsRecommended => false;

	public override string Title => title;

	protected WebPartGalleryXmlItemBase(WebPartGallerySource source, Page page, XmlDocument doc)
		: base(source, page)
	{
		if (string.Equals(doc.DocumentElement.LocalName, "WebPart", StringComparison.Ordinal))
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
			xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v2");
			XmlNode xmlNode = doc.DocumentElement.SelectSingleNode("wp:Title", xmlNamespaceManager);
			if (xmlNode != null)
			{
				title = xmlNode.InnerText;
			}
			xmlNode = doc.DocumentElement.SelectSingleNode("wp:Description", xmlNamespaceManager);
			if (xmlNode != null)
			{
				description = xmlNode.InnerText;
			}
			if (!string.IsNullOrEmpty(description))
			{
				description = SPHttpUtility.HtmlEncode(description);
			}
			xmlNode = doc.DocumentElement.SelectSingleNode("wp:PartImageLarge", xmlNamespaceManager);
			if (xmlNode != null)
			{
				iconUrl = xmlNode.InnerText;
			}
		}
		else
		{
			XmlNamespaceManager xmlNamespaceManager2 = new XmlNamespaceManager(doc.NameTable);
			xmlNamespaceManager2.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v3");
			XmlNode xmlNode2 = doc.SelectSingleNode("/webParts/wp:webPart", xmlNamespaceManager2);
			if (xmlNode2 == null)
			{
				throw new ArgumentException(WebPartPageResource.GetString("CanNotParseDWP", null));
			}
			foreach (XmlNode item in xmlNode2.SelectNodes("wp:data/wp:properties/wp:property", xmlNamespaceManager2))
			{
				if (item.Attributes["name"] != null)
				{
					ProcessWebPartProperty(item.Attributes["name"].Value, item.InnerText);
				}
			}
		}
		document = doc;
	}

	protected virtual void ProcessWebPartProperty(string name, string innerText)
	{
		switch (name)
		{
		case "Title":
			title = innerText;
			break;
		case "Description":
			description = innerText;
			break;
		case "CatalogIconImageUrl":
			iconUrl = innerText;
			break;
		}
	}

	public override System.Web.UI.WebControls.WebParts.WebPart Instantiate()
	{
		return InstantiateFromXml(document);
	}
}
