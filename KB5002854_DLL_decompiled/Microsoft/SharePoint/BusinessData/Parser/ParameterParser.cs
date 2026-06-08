using System;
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
internal static class ParameterParser
{
	internal delegate TParameter CreateParameter<TParameter>(string name, string displayName, bool isCached, DirectionType directionType);

	internal static TParameter ReadXml<TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, CreateParameter<TParameter> creationDelegate, ReadResources<TParameter> postCreationDelegate, ReadChildData<TParameter, TTypeDescriptor> readTypeDescriptorDelegate)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		TParameter val = default(TParameter);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("Parameter") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string name = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string displayName = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool isCached = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Direction");
			if (attribute == null)
			{
				MetadataObjectParser.ResolveMissingAttribute("Direction", xmlReader, context);
			}
			DirectionType directionType = (DirectionType)Enum.Parse(typeof(DirectionType), attribute);
			val = creationDelegate(name, displayName, isCached, directionType);
			xmlReader.Read();
			postCreationDelegate(val);
			ReadChildren(xmlReader, context, val, packageContents, readTypeDescriptorDelegate);
			if ("Parameter".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "Parameter", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}

	private static void ReadChildren<TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, TParameter parameter, PackageContents packageContents, ReadChildData<TParameter, TTypeDescriptor> readTypeDescriptorDelegate)
	{
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("TypeDescriptor"))
		{
			readTypeDescriptorDelegate(parameter);
		}
	}

	internal static TParameter MergeXml<TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TParameter> findParameterDelegate, ReadResources<TParameter> postMergeDelegate, ReadChildData<TParameter, TTypeDescriptor> readTypeDescriptorDelegate)
	{
		TParameter val = default(TParameter);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("Parameter") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			val = findParameterDelegate(text);
			if (val == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[2]
				{
					typeof(TParameter).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(val);
			ReadChildren(xmlReader, context, val, packageContents, readTypeDescriptorDelegate);
			if ("Parameter".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "Parameter", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}
}
