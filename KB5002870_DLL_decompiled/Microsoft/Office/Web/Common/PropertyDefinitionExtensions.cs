namespace Microsoft.Office.Web.Common;

public static class PropertyDefinitionExtensions
{
	public static uint ToPropertyId(this uint propertyDefinition)
	{
		return propertyDefinition;
	}

	public static uint FromPropertyId(uint propertyId)
	{
		return propertyId;
	}

	public static bool AreValuesEqual(this uint propertyDefinition, object valueA, object valueB)
	{
		return object.Equals(valueA, valueB);
	}
}
