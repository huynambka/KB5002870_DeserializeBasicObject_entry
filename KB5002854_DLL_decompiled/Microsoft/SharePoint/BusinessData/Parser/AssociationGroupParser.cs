using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class AssociationGroupParser
{
	internal delegate TAssociationGroup CreateAssociationGroup<TAssociationGroup>(string name, string displayName, bool isCached);

	internal delegate TAssociationGroup AddAssociationReference<TAssociationGroup>(TAssociationGroup groupToAdd, string entityName, string entityNamespace, string associationName, bool reverse);

	internal delegate void GetEntityNameAndNamespace<TAssociationGroup>(out string entityName, out string entityNamespace);

	internal static TAssociationGroup ReadXml<TAssociationGroup>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, CreateAssociationGroup<TAssociationGroup> creationDelegate, AddAssociationReference<TAssociationGroup> addReferenceDelegate, GetEntityNameAndNamespace<TAssociationGroup> findMissingEntityDelegate, ReadResources<TAssociationGroup> postCreationDelegate)
	{
		TAssociationGroup val = default(TAssociationGroup);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("AssociationGroup") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string name = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string displayName = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool isCached = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			val = creationDelegate(name, displayName, isCached);
			xmlReader.Read();
			postCreationDelegate(val);
			while (xmlReader.Name != null && xmlReader.Name.Equals("AssociationReference"))
			{
				if (xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "AssociationReference", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
				}
				string entityName = xmlReader.GetAttribute("EntityName");
				string entityNamespace = xmlReader.GetAttribute("EntityNamespace");
				string attribute = xmlReader.GetAttribute("AssociationName");
				bool reverse = false;
				string attribute2 = xmlReader.GetAttribute("Reverse");
				if (attribute2 != null)
				{
					reverse = XmlConvert.ToBoolean(attribute2);
				}
				if (string.IsNullOrEmpty(entityName) && string.IsNullOrEmpty(entityNamespace))
				{
					findMissingEntityDelegate(out entityName, out entityNamespace);
				}
				else if (string.IsNullOrEmpty(entityName) || string.IsNullOrEmpty(entityNamespace))
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroupParser_IncompleteAssociationQualification"), new object[1] { attribute }));
				}
				val = addReferenceDelegate(val, entityName, entityNamespace, attribute, reverse);
				if (xmlReader.IsEmptyElement)
				{
					xmlReader.Read();
					continue;
				}
				xmlReader.ReadStartElement();
				xmlReader.ReadEndElement();
			}
			xmlReader.ReadEndElement();
			return val;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), "AssociationGroup", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents), (xmlReader.Name != null) ? xmlReader.Name : "<null>", (xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"));
	}

	public static TAssociationGroup MergeXml<TAssociationGroup>(XmlReader xmlReader, ParseContext context, FindMetadataObject<TAssociationGroup> findAssociationGroupDelegate, ReadResources<TAssociationGroup> postMergeDelegate, PackageContents packageContents)
	{
		TAssociationGroup val = default(TAssociationGroup);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("AssociationGroup") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
		{
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			val = findAssociationGroupDelegate(text);
			if (val == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[2]
				{
					typeof(TAssociationGroup).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(val);
			if (xmlReader.Name.Equals("AssociationGroup") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		else
		{
			MetadataObjectParser.ResolveMissingElement("AssociationGroup", xmlReader, context);
		}
		return val;
	}
}
