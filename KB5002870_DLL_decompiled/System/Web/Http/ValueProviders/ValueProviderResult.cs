using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Web.Http.Properties;

namespace System.Web.Http.ValueProviders;

[Serializable]
public class ValueProviderResult
{
	private static readonly CultureInfo _staticCulture = CultureInfo.InvariantCulture;

	private CultureInfo _instanceCulture;

	public string AttemptedValue { get; protected set; }

	public CultureInfo Culture
	{
		get
		{
			if (_instanceCulture == null)
			{
				_instanceCulture = _staticCulture;
			}
			return _instanceCulture;
		}
		protected set
		{
			_instanceCulture = value;
		}
	}

	public object RawValue { get; protected set; }

	protected ValueProviderResult()
	{
	}

	public ValueProviderResult(object rawValue, string attemptedValue, CultureInfo culture)
	{
		RawValue = rawValue;
		AttemptedValue = attemptedValue;
		Culture = culture;
	}

	private static object ConvertSimpleType(CultureInfo culture, object value, Type destinationType)
	{
		if (value == null || destinationType.IsInstanceOfType(value))
		{
			return value;
		}
		if (value is string value2 && string.IsNullOrWhiteSpace(value2))
		{
			return null;
		}
		TypeConverter converter = TypeDescriptor.GetConverter(destinationType);
		bool flag = converter.CanConvertFrom(value.GetType());
		if (!flag)
		{
			converter = TypeDescriptor.GetConverter(value.GetType());
		}
		if (!flag && !converter.CanConvertTo(destinationType))
		{
			if (destinationType.IsEnum && value is int)
			{
				return Enum.ToObject(destinationType, (int)value);
			}
			Type underlyingType = Nullable.GetUnderlyingType(destinationType);
			if (underlyingType != null)
			{
				return ConvertSimpleType(culture, value, underlyingType);
			}
			throw Error.InvalidOperation(SRResources.ValueProviderResult_NoConverterExists, value.GetType(), destinationType);
		}
		try
		{
			return flag ? converter.ConvertFrom(null, culture, value) : converter.ConvertTo(null, culture, value, destinationType);
		}
		catch (Exception innerException)
		{
			throw Error.InvalidOperation(innerException, SRResources.ValueProviderResult_ConversionThrew, value.GetType(), destinationType);
		}
	}

	public object ConvertTo(Type type)
	{
		return ConvertTo(type, null);
	}

	public virtual object ConvertTo(Type type, CultureInfo culture)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		object rawValue = RawValue;
		if (rawValue == null)
		{
			if (!type.IsValueType)
			{
				return null;
			}
			return Activator.CreateInstance(type);
		}
		if (type.IsInstanceOfType(rawValue))
		{
			return rawValue;
		}
		CultureInfo culture2 = culture ?? Culture;
		return UnwrapPossibleListType(culture2, rawValue, type);
	}

	private static object UnwrapPossibleListType(CultureInfo culture, object value, Type destinationType)
	{
		IList list = value as IList;
		if (destinationType.IsArray)
		{
			Type elementType = destinationType.GetElementType();
			if (list != null)
			{
				IList list2 = Array.CreateInstance(elementType, list.Count);
				for (int i = 0; i < list.Count; i++)
				{
					list2[i] = ConvertSimpleType(culture, list[i], elementType);
				}
				return list2;
			}
			object value2 = ConvertSimpleType(culture, value, elementType);
			IList list3 = Array.CreateInstance(elementType, 1);
			list3[0] = value2;
			return list3;
		}
		if (list != null)
		{
			if (list.Count > 0)
			{
				value = list[0];
				return ConvertSimpleType(culture, value, destinationType);
			}
			return null;
		}
		return ConvertSimpleType(culture, value, destinationType);
	}
}
