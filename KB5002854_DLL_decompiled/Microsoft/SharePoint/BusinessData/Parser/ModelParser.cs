using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class ModelParser
{
	internal delegate TModel CreateModel<TModel>(string name, bool isCached);

	internal static TModel ReadXml<TModel, TLobSystem>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, CreateModel<TModel> creationDelegate, ReadResources<TModel> postCreationDelegate, ReadChildData<TModel, TLobSystem> readLobSystemsDelegate)
	{
		TModel val = default(TModel);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("Model") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string name = MetadataObjectParser.ReadXmlName(xmlReader, context);
			val = creationDelegate(name, isCached: false);
			context.ImportedModel = val;
			xmlReader.Read();
			postCreationDelegate(val);
			ReadChildren(xmlReader, context, val, packageContents, readLobSystemsDelegate);
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageRootInvalid"), "Model", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), xmlReader.Name, xmlReader.NamespaceURI));
	}

	private static void ReadChildren<TModel, TLobSystem>(XmlReader xmlReader, ParseContext context, TModel model, PackageContents packageContents, ReadChildData<TModel, TLobSystem> readLobSystemsDelegate)
	{
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (!xmlReader.Name.Equals("LobSystems"))
		{
			return;
		}
		try
		{
			xmlReader.Read();
		}
		catch (XmlSchemaValidationException inner)
		{
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new PackageFormatException(Resources.ResourceManager.GetString("ApplicationRegistry_ModelParser_ResourceInsteadOfModel"), inner);
			}
			throw new PackageFormatException(Resources.ResourceManager.GetString("ApplicationRegistry_ModelParser_ModelInsteadOfResource"), inner);
		}
		do
		{
			readLobSystemsDelegate(model);
		}
		while (xmlReader.Name.Equals("LobSystem") && xmlReader.NodeType == XmlNodeType.Element);
		if (xmlReader.Name.Equals("LobSystems") && xmlReader.NodeType == XmlNodeType.EndElement)
		{
			xmlReader.Read();
			xmlReader.Read();
		}
	}

	internal static TModel MergeXml<TModel, TLobSystem>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TModel> findModel, ReadResources<TModel> postMergeDelegate, ReadChildData<TModel, TLobSystem> readLobSystemsDelegate)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		TModel val = default(TModel);
		if (xmlReader.Name != null && xmlReader.Name.Equals("Model") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string name = MetadataObjectParser.ReadXmlName(xmlReader, context);
			val = findModel(name);
			context.ImportedModel = val;
			xmlReader.Read();
			postMergeDelegate(val);
			ReadChildren(xmlReader, context, val, packageContents, readLobSystemsDelegate);
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "Model", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}
}
