using Microsoft.SharePoint.Client;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

[ClientCallableType(ServerTypeId = "{E7BCB1CF-A8D0-48BC-A0B6-1FB6F84EF297}", ValueObject = true, IsBeta = true)]
public sealed class ConfiguredMetadataNavigationItem
{
	[ClientCallableProperty(SetProperty = false)]
	public string FieldTypeAsString { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string FieldTitle { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string FieldDisplayName { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsHierarchy { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsFolderHierarchy { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsContentTypeField { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsTaxonomyField { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsMultiValueLookup { get; set; }

	public ConfiguredMetadataNavigationItem(MetadataNavigationHierarchy hierarchy)
	{
		if (hierarchy != null)
		{
			FieldTypeAsString = hierarchy.FieldTypeAsString;
			FieldTitle = hierarchy.FieldTitle;
			FieldDisplayName = hierarchy.FieldDisplayName;
			IsHierarchy = true;
			IsFolderHierarchy = hierarchy.IsFolderHierarchy;
			IsContentTypeField = hierarchy.IsContentTypeField;
			IsTaxonomyField = hierarchy.IsTaxonomyField;
			IsMultiValueLookup = hierarchy.IsMultiValueLookup;
		}
	}

	public ConfiguredMetadataNavigationItem(MetadataNavigationKeyFilter keyFilter)
	{
		if (keyFilter != null)
		{
			FieldTypeAsString = keyFilter.FieldTypeAsString;
			FieldTitle = keyFilter.FieldTitle;
			FieldDisplayName = keyFilter.FieldDisplayName;
			IsHierarchy = false;
			IsFolderHierarchy = false;
			IsContentTypeField = keyFilter.IsContentTypeField;
			IsTaxonomyField = keyFilter.IsTaxonomyField;
			IsMultiValueLookup = keyFilter.IsMultiValueLookup;
		}
	}
}
