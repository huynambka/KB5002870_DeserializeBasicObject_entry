using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class LobSystemInstanceParser
{
	internal delegate TLobSystemInstance CreateLobSystemInstance<TLobSystemInstance>(string name, string displayName, bool isCached);

	public static TLobSystemInstance MergeXml<TLobSystemInstance>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TLobSystemInstance> findLobSystemInstanceDelegate, ReadResources<TLobSystemInstance> postMergeDelegate)
	{
		TLobSystemInstance val = default(TLobSystemInstance);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			val = findLobSystemInstanceDelegate(text);
			if (val == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[2]
				{
					typeof(ILobSystemInstance).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(val);
			if (xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "LobSystemInstance", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}

	public static TLobSystemInstance ReadXml<TLobSystemInstance>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, CreateLobSystemInstance<TLobSystemInstance> creationDelegate, ReadResources<TLobSystemInstance> postCreationDelegate)
	{
		TLobSystemInstance val = default(TLobSystemInstance);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string name = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string displayName = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool isCached = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			val = creationDelegate(name, displayName, isCached);
			xmlReader.Read();
			postCreationDelegate(val);
			if (xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "LobSystemInstance", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}
}
