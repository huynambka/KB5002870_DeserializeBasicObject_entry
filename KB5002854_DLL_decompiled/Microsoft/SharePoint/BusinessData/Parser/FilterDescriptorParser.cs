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
internal static class FilterDescriptorParser
{
	internal delegate TFilterDescriptor CreateFilterDescriptor<TFilterDescriptor>(string name, string displayName, bool isCached, FilterType type, string filterField);

	internal static TFilterDescriptor ReadXml<TFilterDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, CreateFilterDescriptor<TFilterDescriptor> creationDelegate, ReadResources<TFilterDescriptor> postCreationDelegate)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		TFilterDescriptor val = default(TFilterDescriptor);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string name = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string displayName = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool isCached = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Type");
			if (attribute == null)
			{
				MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, context);
			}
			string text = xmlReader.GetAttribute("FilterField");
			if (text == null)
			{
				text = string.Empty;
			}
			FilterType val2 = (FilterType)0;
			try
			{
				val2 = (FilterType)Enum.Parse(typeof(FilterType), attribute);
			}
			catch (ArgumentException)
			{
				MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, context);
			}
			if ((int)val2 == 0)
			{
				MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, context);
			}
			val = creationDelegate(name, displayName, isCached, val2, text);
			xmlReader.Read();
			postCreationDelegate(val);
			if (xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "FilterDescriptor", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}

	public static TFilterDescriptor MergeXml<TFilterDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, FindMetadataObject<TFilterDescriptor> findFilterDescriptorDelegate, ReadResources<TFilterDescriptor> postMergeDelegate)
	{
		TFilterDescriptor val = default(TFilterDescriptor);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			val = findFilterDescriptorDelegate(text);
			if (val == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[2]
				{
					typeof(TFilterDescriptor).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(val);
			if (xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "FilterDescriptor", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}
}
