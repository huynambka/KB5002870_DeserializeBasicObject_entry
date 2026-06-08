using System.Globalization;
using System.Xml;
using Microsoft.SharePoint;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

public sealed class MetadataNavigationHierarchy : MetadataNavigationItem
{
	private SupportedFieldsLookup supportedFields;

	internal override SupportedFieldsLookup SupportedFields
	{
		get
		{
			if (supportedFields == null)
			{
				supportedFields = GetSupportedFieldsLookup();
			}
			return supportedFields;
		}
	}

	public bool IsFolderHierarchy => base.FieldId == MetadataNavigationItem.SpecialFieldIdFolder;

	public MetadataNavigationHierarchy()
	{
	}

	public MetadataNavigationHierarchy(SPField hierarchyField)
		: base(hierarchyField)
	{
	}

	internal MetadataNavigationHierarchy(XmlNode xmlNode)
		: base(xmlNode)
	{
	}

	internal static SupportedFieldsLookup GetSupportedFieldsLookup()
	{
		SupportedFieldsLookup supportedFieldsLookup = new SupportedFieldsLookup();
		supportedFieldsLookup.Add((object)(SPFieldType)6);
		supportedFieldsLookup.Add(MetadataNavigationItem.SpecialFieldIdContentType);
		supportedFieldsLookup.Add(MetadataNavigationItem.SpecialFieldIdFolder);
		supportedFieldsLookup.Add("TaxonomyFieldType");
		supportedFieldsLookup.Add("TaxonomyFieldTypeMulti");
		supportedFieldsLookup.SupportsKeywordFields = false;
		return supportedFieldsLookup;
	}

	public static MetadataNavigationHierarchy CreateFolderHierarchy()
	{
		MetadataNavigationHierarchy metadataNavigationHierarchy = new MetadataNavigationHierarchy();
		metadataNavigationHierarchy.InitializeForFolder();
		return metadataNavigationHierarchy;
	}

	public static MetadataNavigationHierarchy CreateContentTypeHierarchy()
	{
		MetadataNavigationHierarchy metadataNavigationHierarchy = new MetadataNavigationHierarchy();
		metadataNavigationHierarchy.InitializeForContentType(string.Empty);
		return metadataNavigationHierarchy;
	}

	internal override void WriteStorageXml(XmlWriter xmlWriter)
	{
		if (IsFolderHierarchy)
		{
			xmlWriter.WriteStartElement("FolderHierarchy");
			xmlWriter.WriteAttributeString("HideFoldersNode", base.IsHiddenFoldersNode.ToString(CultureInfo.InvariantCulture));
			WriteViewsXml(xmlWriter);
			xmlWriter.WriteEndElement();
		}
		else
		{
			base.WriteStorageXml(xmlWriter);
		}
	}
}
