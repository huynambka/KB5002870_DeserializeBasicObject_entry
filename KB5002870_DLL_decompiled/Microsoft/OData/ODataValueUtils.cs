namespace Microsoft.OData;

internal static class ODataValueUtils
{
	internal static ODataValue ToODataValue(this object objectToConvert)
	{
		if (objectToConvert == null)
		{
			return new ODataNullValue();
		}
		if (objectToConvert is ODataValue result)
		{
			return result;
		}
		if (objectToConvert.GetType().IsEnum())
		{
			return new ODataEnumValue(objectToConvert.ToString().Replace(", ", ","));
		}
		return new ODataPrimitiveValue(objectToConvert);
	}

	internal static object FromODataValue(this ODataValue odataValue)
	{
		if (odataValue is ODataNullValue)
		{
			return null;
		}
		if (odataValue is ODataPrimitiveValue oDataPrimitiveValue)
		{
			return oDataPrimitiveValue.Value;
		}
		return odataValue;
	}
}
