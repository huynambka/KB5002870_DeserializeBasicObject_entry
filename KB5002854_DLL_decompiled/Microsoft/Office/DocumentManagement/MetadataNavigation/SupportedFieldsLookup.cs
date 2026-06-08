using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal sealed class SupportedFieldsLookup : KeyedCollection<object, object>
{
	public bool SupportsKeywordFields { get; set; }

	public SupportedFieldsLookup()
	{
	}

	public SupportedFieldsLookup(ICollection<object> supportedTypeCollection)
	{
		foreach (object item in supportedTypeCollection)
		{
			Add(item);
		}
	}

	protected override object GetKeyForItem(object supportedTypeIdentifier)
	{
		return supportedTypeIdentifier;
	}

	internal bool IsSupported(MetadataNavigationItem metadataNavigationItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (Contains(metadataNavigationItem.FieldType))
		{
			return true;
		}
		if (Contains(metadataNavigationItem.FieldId))
		{
			return true;
		}
		if (Contains(metadataNavigationItem.FieldTypeAsString))
		{
			return true;
		}
		return false;
	}

	internal bool IsSupported(SPField field)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		TaxonomyField taxonomyField = field as TaxonomyField;
		if (Contains(field.Id))
		{
			return true;
		}
		if (Contains(field.Type) && !field.Hidden)
		{
			return true;
		}
		if (Contains(field.TypeAsString) && !field.Hidden && (taxonomyField == null || !taxonomyField.IsKeyword || SupportsKeywordFields))
		{
			return true;
		}
		return false;
	}
}
