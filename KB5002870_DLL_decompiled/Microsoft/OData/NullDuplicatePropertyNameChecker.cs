namespace Microsoft.OData;

internal class NullDuplicatePropertyNameChecker : IDuplicatePropertyNameChecker
{
	public void ValidatePropertyUniqueness(ODataProperty property)
	{
	}

	public void ValidatePropertyUniqueness(ODataNestedResourceInfo property)
	{
	}

	public void ValidatePropertyOpenForAssociationLink(string propertyName)
	{
	}

	public void Reset()
	{
	}
}
