using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class ActionParameterParser
{
	internal delegate TActionParameter CreateActionParameter<TActionParameter>(string name, string displayName, bool isCached, byte index);

	internal static TActionParameter ReadXml<TActionParameter>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, CreateActionParameter<TActionParameter> creationDelegate, ReadResources<TActionParameter> postCreationDelegate, ReadChildData<TActionParameter, TActionParameter> postCreationValidation)
	{
		TActionParameter val = default(TActionParameter);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("ActionParameter") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string name = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string displayName = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool isCached = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Index");
			if (attribute == null)
			{
				MetadataObjectParser.ResolveMissingAttribute("Index", xmlReader, context);
			}
			val = creationDelegate(name, displayName, isCached, byte.Parse(attribute, NumberFormatInfo.InvariantInfo));
			xmlReader.Read();
			postCreationDelegate(val);
			postCreationValidation(val);
			if (xmlReader.Name.Equals("ActionParameter") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "ActionParameter", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}

	public static TActionParameter MergeXml<TActionParameter>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TActionParameter> findActionParameterDelegate, ReadResources<TActionParameter> postMergeDelegate)
	{
		TActionParameter val = default(TActionParameter);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("ActionParameter") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			val = findActionParameterDelegate(text);
			if (val == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[2]
				{
					typeof(TActionParameter).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(val);
			if (xmlReader.Name.Equals("ActionParameter") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "ActionParameter", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}
}
