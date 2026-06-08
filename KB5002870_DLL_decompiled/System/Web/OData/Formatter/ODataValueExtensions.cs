using Microsoft.OData;

namespace System.Web.OData.Formatter;

internal static class ODataValueExtensions
{
	public static object GetInnerValue(this ODataValue odataValue)
	{
		if (odataValue is ODataNullValue)
		{
			return null;
		}
		ODataPrimitiveValue val = (ODataPrimitiveValue)(object)((odataValue is ODataPrimitiveValue) ? odataValue : null);
		if (val != null)
		{
			return val.Value;
		}
		return odataValue;
	}
}
