namespace Microsoft.SharePoint.WebPartPages;

internal class CustomWebPartProperty
{
	public string PropertyName;

	public string PropertyDescription;

	public string Catetory;

	public bool RequiresDesignerPermission;

	public SPClientWebPartElement.ClientWebPartPropertyType propertyType = SPClientWebPartElement.ClientWebPartPropertyType.Boolean;

	public bool IsCSROnly;

	public bool V14Hidden;

	public CustomEnumType customEnum;
}
