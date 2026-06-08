using System.Xml;
using Microsoft.SharePoint;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

public sealed class MetadataNavigationKeyFilter : MetadataNavigationItem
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

	public MetadataNavigationKeyFilter()
	{
	}

	public MetadataNavigationKeyFilter(SPField hierarchyField)
		: base(hierarchyField)
	{
	}

	internal MetadataNavigationKeyFilter(XmlNode xmlNode)
		: base(xmlNode)
	{
	}

	public static MetadataNavigationKeyFilter CreateContentTypeKeyFilter()
	{
		MetadataNavigationKeyFilter metadataNavigationKeyFilter = new MetadataNavigationKeyFilter();
		metadataNavigationKeyFilter.InitializeForContentType(string.Empty);
		return metadataNavigationKeyFilter;
	}

	internal static SupportedFieldsLookup GetSupportedFieldsLookup()
	{
		SupportedFieldsLookup supportedFieldsLookup = new SupportedFieldsLookup();
		supportedFieldsLookup.Add((object)(SPFieldType)6);
		supportedFieldsLookup.Add((object)(SPFieldType)15);
		supportedFieldsLookup.Add((object)(SPFieldType)20);
		supportedFieldsLookup.Add((object)(SPFieldType)10);
		supportedFieldsLookup.Add((object)(SPFieldType)9);
		supportedFieldsLookup.Add((object)(SPFieldType)1);
		supportedFieldsLookup.Add((object)(SPFieldType)4);
		supportedFieldsLookup.Add((object)(SPFieldType)8);
		supportedFieldsLookup.Add(MetadataNavigationItem.SpecialFieldIdContentType);
		supportedFieldsLookup.Add("TaxonomyFieldType");
		supportedFieldsLookup.Add("TaxonomyFieldTypeMulti");
		supportedFieldsLookup.SupportsKeywordFields = true;
		return supportedFieldsLookup;
	}

	internal static SupportedFieldsLookup GetSingleIndexedFieldsLookup()
	{
		SupportedFieldsLookup supportedFieldsLookup = new SupportedFieldsLookup();
		supportedFieldsLookup.Add((object)(SPFieldType)20);
		supportedFieldsLookup.Add((object)(SPFieldType)10);
		supportedFieldsLookup.Add((object)(SPFieldType)9);
		supportedFieldsLookup.Add((object)(SPFieldType)1);
		supportedFieldsLookup.Add((object)(SPFieldType)4);
		supportedFieldsLookup.Add("TaxonomyFieldType");
		supportedFieldsLookup.Add("TaxonomyFieldTypeMulti");
		supportedFieldsLookup.SupportsKeywordFields = true;
		return supportedFieldsLookup;
	}
}
