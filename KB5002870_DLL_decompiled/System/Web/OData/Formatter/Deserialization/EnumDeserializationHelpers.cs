using System.ComponentModel.DataAnnotations;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Deserialization;

internal static class EnumDeserializationHelpers
{
	public static object ConvertEnumValue(object value, Type type)
	{
		if (value == null)
		{
			throw Error.ArgumentNull("value");
		}
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		Type underlyingTypeOrSelf = TypeHelper.GetUnderlyingTypeOrSelf(type);
		if (value.GetType() == underlyingTypeOrSelf)
		{
			return value;
		}
		ODataEnumValue val = (ODataEnumValue)((value is ODataEnumValue) ? value : null);
		if (val == null)
		{
			throw new ValidationException(Error.Format(SRResources.PropertyMustBeEnum, value.GetType().Name, "ODataEnumValue"));
		}
		if (!underlyingTypeOrSelf.IsEnum)
		{
			throw Error.InvalidOperation(Error.Format(SRResources.TypeMustBeEnumOrNullableEnum, type.Name));
		}
		return Enum.Parse(underlyingTypeOrSelf, val.Value);
	}
}
