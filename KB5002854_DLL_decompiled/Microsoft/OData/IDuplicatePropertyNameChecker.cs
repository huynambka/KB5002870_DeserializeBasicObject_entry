namespace Microsoft.OData;

internal interface IDuplicatePropertyNameChecker
{
	void ValidatePropertyUniqueness(ODataProperty property);

	void ValidatePropertyUniqueness(ODataNestedResourceInfo property);

	void ValidatePropertyOpenForAssociationLink(string propertyName);

	void Reset();
}
