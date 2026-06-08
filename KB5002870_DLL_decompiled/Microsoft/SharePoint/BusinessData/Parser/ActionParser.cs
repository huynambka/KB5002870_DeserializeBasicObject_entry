using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class ActionParser
{
	internal delegate TAction CreateAction<TAction>(string name, string displayName, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl);

	internal static TAction ReadXml<TAction, TActionParameter>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, CreateAction<TAction> creationDelegate, ReadResources<TAction> postCreationDelegate, ReadChildData<TAction, TActionParameter> readActionParametersDelegate)
	{
		TAction val = default(TAction);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("Action") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string name = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string displayName = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool isCached = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Position");
			if (attribute == null)
			{
				MetadataObjectParser.ResolveMissingAttribute("Position", xmlReader, context);
			}
			string attribute2 = xmlReader.GetAttribute("IsOpenedInNewWindow");
			string attribute3 = xmlReader.GetAttribute("Url");
			string attribute4 = xmlReader.GetAttribute("ImageUrl");
			val = creationDelegate(name, displayName, isCached, byte.Parse(attribute, NumberFormatInfo.InvariantInfo), XmlConvert.ToBoolean(attribute2), attribute3, attribute4);
			xmlReader.Read();
			postCreationDelegate(val);
			ReadChildren(xmlReader, context, val, packageContents, readActionParametersDelegate);
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "Action", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}

	private static void ReadChildren<TAction, TActionParameter>(XmlReader xmlReader, ParseContext context, TAction action, PackageContents packageContents, ReadChildData<TAction, TActionParameter> readActionParametersDelegate)
	{
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("ActionParameters"))
		{
			xmlReader.Read();
			do
			{
				readActionParametersDelegate(action);
			}
			while (xmlReader.Name.Equals("ActionParameter") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("ActionParameters") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
				xmlReader.Read();
			}
		}
	}

	internal static TAction MergeXml<TAction, TActionParameter>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TAction> findActionDelegate, ReadResources<TAction> postMergeDelegate, ReadChildData<TAction, TActionParameter> readActionParametersDelegate)
	{
		TAction val = default(TAction);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("Action") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			val = findActionDelegate(text);
			if (val == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[2]
				{
					typeof(TAction).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(val);
			ReadChildren(xmlReader, context, val, packageContents, readActionParametersDelegate);
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "Action", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}
}
