using System;
using System.Globalization;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

public class ODataPayloadValueConverter
{
	private static readonly ODataPayloadValueConverter Default = new ODataPayloadValueConverter();

	public virtual object ConvertToPayloadValue(object value, IEdmTypeReference edmTypeReference)
	{
		return value;
	}

	public virtual object ConvertFromPayloadValue(object value, IEdmTypeReference edmTypeReference)
	{
		IEdmPrimitiveTypeReference val = (IEdmPrimitiveTypeReference)(object)((edmTypeReference is IEdmPrimitiveTypeReference) ? edmTypeReference : null);
		try
		{
			Type primitiveClrType = EdmLibraryExtensions.GetPrimitiveClrType(ExtensionMethods.PrimitiveDefinition(val), isNullable: false);
			if (value is string stringValue)
			{
				return ConvertStringValue(stringValue, primitiveClrType);
			}
			if (value is int)
			{
				return ConvertInt32Value((int)value, primitiveClrType, val);
			}
			if (value is decimal value2)
			{
				if ((object)primitiveClrType == typeof(long))
				{
					return Convert.ToInt64(value2);
				}
				if ((object)primitiveClrType == typeof(double))
				{
					return Convert.ToDouble(value2);
				}
				if ((object)primitiveClrType == typeof(float))
				{
					return Convert.ToSingle(value2);
				}
				if ((object)primitiveClrType != typeof(decimal))
				{
					throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertDecimal(ExtensionMethods.FullName((IEdmTypeReference)(object)val)));
				}
			}
			else if (value is double value3)
			{
				if ((object)primitiveClrType == typeof(float))
				{
					return Convert.ToSingle(value3);
				}
				if ((object)primitiveClrType != typeof(double))
				{
					throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertDouble(ExtensionMethods.FullName((IEdmTypeReference)(object)val)));
				}
			}
			else if (value is bool)
			{
				if ((object)primitiveClrType != typeof(bool))
				{
					throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertBoolean(ExtensionMethods.FullName((IEdmTypeReference)(object)val)));
				}
			}
			else if (value is DateTime)
			{
				if ((object)primitiveClrType != typeof(DateTime))
				{
					throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertDateTime(ExtensionMethods.FullName((IEdmTypeReference)(object)val)));
				}
			}
			else if (value is DateTimeOffset && (object)primitiveClrType != typeof(DateTimeOffset))
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertDateTimeOffset(ExtensionMethods.FullName((IEdmTypeReference)(object)val)));
			}
		}
		catch (Exception ex)
		{
			if (!ExceptionUtils.IsCatchableExceptionType(ex))
			{
				throw;
			}
			throw ReaderValidationUtils.GetPrimitiveTypeConversionException(val, ex, value.ToString());
		}
		return value;
	}

	internal static ODataPayloadValueConverter GetPayloadValueConverter(IServiceProvider container)
	{
		if (container == null)
		{
			return Default;
		}
		return container.GetRequiredService<ODataPayloadValueConverter>();
	}

	private static object ConvertStringValue(string stringValue, Type targetType)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if ((object)targetType == typeof(byte[]))
		{
			return Convert.FromBase64String(stringValue);
		}
		if ((object)targetType == typeof(Guid))
		{
			return new Guid(stringValue);
		}
		if ((object)targetType == typeof(TimeSpan))
		{
			return EdmValueParser.ParseDuration(stringValue);
		}
		if ((object)targetType == typeof(Date))
		{
			return PlatformHelper.ConvertStringToDate(stringValue);
		}
		if ((object)targetType == typeof(TimeOfDay))
		{
			return PlatformHelper.ConvertStringToTimeOfDay(stringValue);
		}
		if ((object)targetType == typeof(DateTimeOffset))
		{
			return PlatformHelper.ConvertStringToDateTimeOffset(stringValue);
		}
		if ((object)targetType == typeof(double) || (object)targetType == typeof(float))
		{
			if (stringValue == CultureInfo.InvariantCulture.NumberFormat.PositiveInfinitySymbol)
			{
				stringValue = JsonValueUtils.ODataJsonPositiveInfinitySymbol;
			}
			else if (stringValue == CultureInfo.InvariantCulture.NumberFormat.NegativeInfinitySymbol)
			{
				stringValue = JsonValueUtils.ODataJsonNegativeInfinitySymbol;
			}
			return Convert.ChangeType(stringValue, targetType, JsonValueUtils.ODataNumberFormatInfo);
		}
		return Convert.ChangeType(stringValue, targetType, CultureInfo.InvariantCulture);
	}

	private static object ConvertInt32Value(int intValue, Type targetType, IEdmPrimitiveTypeReference primitiveTypeReference)
	{
		if ((object)targetType == typeof(short))
		{
			return Convert.ToInt16(intValue);
		}
		if ((object)targetType == typeof(byte))
		{
			return Convert.ToByte(intValue);
		}
		if ((object)targetType == typeof(sbyte))
		{
			return Convert.ToSByte(intValue);
		}
		if ((object)targetType == typeof(float))
		{
			return Convert.ToSingle(intValue);
		}
		if ((object)targetType == typeof(double))
		{
			return Convert.ToDouble(intValue);
		}
		if ((object)targetType == typeof(decimal))
		{
			return Convert.ToDecimal(intValue);
		}
		if ((object)targetType == typeof(long))
		{
			return Convert.ToInt64(intValue);
		}
		if ((object)targetType != typeof(int))
		{
			throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertInt32(ExtensionMethods.FullName((IEdmTypeReference)(object)primitiveTypeReference)));
		}
		return intValue;
	}
}
