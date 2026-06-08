using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Xml;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Client.Rest;

internal sealed class ODataPropertyClientValue : ClientValue
{
	private static Dictionary<Type, Func<object, object>> s_converter;

	private object m_odataValue;

	private static readonly Guid NullableKillSwitch;

	internal override bool? IsNull => m_odataValue == null;

	static ODataPropertyClientValue()
	{
		NullableKillSwitch = Guid.Parse("8CA183DD-416E-442E-BCC0-C3E6E3F8AB3B");
		s_converter = new Dictionary<Type, Func<object, object>>();
		s_converter[typeof(object)] = FuncToObject;
		s_converter[typeof(bool)] = FuncToBoolean;
		s_converter[typeof(byte)] = FuncToByte;
		s_converter[typeof(sbyte)] = FuncToSByte;
		s_converter[typeof(short)] = FuncToInt16;
		s_converter[typeof(ushort)] = FuncToUInt16;
		s_converter[typeof(int)] = FuncToInt32;
		s_converter[typeof(uint)] = FuncToUInt32;
		s_converter[typeof(long)] = FuncToInt64;
		s_converter[typeof(ulong)] = FuncToUInt64;
		s_converter[typeof(Guid)] = FuncToGuid;
		s_converter[typeof(string)] = FuncToString;
		s_converter[typeof(float)] = FuncToSingle;
		s_converter[typeof(double)] = FuncToDouble;
		s_converter[typeof(decimal)] = FuncToDecimal;
		s_converter[typeof(DateTime)] = FuncToDateTime;
		s_converter[typeof(DateTimeOffset)] = FuncToDateTimeOffset;
		s_converter[typeof(TimeSpan)] = FuncToTimeSpan;
		s_converter[typeof(byte[])] = FuncToByteArray;
		s_converter[typeof(Uri)] = FuncToUri;
	}

	private static object FuncToObject(object odataValue)
	{
		return odataValue;
	}

	private static object FuncToBoolean(object odataValue)
	{
		if (odataValue is bool)
		{
			return odataValue;
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(bool).FullName));
	}

	private static object FuncToByte(object odataValue)
	{
		return Convert.ToByte(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToSByte(object odataValue)
	{
		return Convert.ToSByte(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToInt16(object odataValue)
	{
		return Convert.ToInt16(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToUInt16(object odataValue)
	{
		return Convert.ToUInt16(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToInt32(object odataValue)
	{
		return Convert.ToInt32(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToUInt32(object odataValue)
	{
		return Convert.ToUInt32(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToInt64(object odataValue)
	{
		return Convert.ToInt64(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToUInt64(object odataValue)
	{
		return Convert.ToUInt64(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToGuid(object odataValue)
	{
		if (odataValue is Guid)
		{
			return odataValue;
		}
		if (odataValue is string g)
		{
			return new Guid(g);
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(Guid).FullName));
	}

	private static object FuncToString(object odataValue)
	{
		if (odataValue is string)
		{
			return odataValue;
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(string).FullName));
	}

	private static object FuncToUri(object odataValue)
	{
		if (odataValue is string uriString)
		{
			return new Uri(uriString, UriKind.RelativeOrAbsolute);
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(Uri).FullName));
	}

	private static object FuncToSingle(object odataValue)
	{
		return Convert.ToSingle(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToDouble(object odataValue)
	{
		return Convert.ToDouble(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToDecimal(object odataValue)
	{
		return Convert.ToDecimal(odataValue, CultureInfo.InvariantCulture);
	}

	private static object FuncToDateTime(object odataValue)
	{
		if (odataValue is DateTime)
		{
			return odataValue;
		}
		if (odataValue is DateTimeOffset)
		{
			return Utility.ConvertDateTimeOffsetToDateTime((DateTimeOffset)odataValue);
		}
		if (odataValue is string s)
		{
			return DateTime.Parse(s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(DateTime).FullName));
	}

	private static object FuncToDateTimeOffset(object odataValue)
	{
		if (odataValue is DateTimeOffset)
		{
			return odataValue;
		}
		if (odataValue is string input)
		{
			return DateTimeOffset.Parse(input, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(DateTimeOffset).FullName));
	}

	private static object FuncToTimeSpan(object odataValue)
	{
		if (odataValue is TimeSpan)
		{
			return odataValue;
		}
		if (odataValue is string s)
		{
			return XmlConvert.ToTimeSpan(s);
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(TimeSpan).FullName));
	}

	private static object FuncToByteArray(object odataValue)
	{
		if (odataValue is byte[])
		{
			return odataValue;
		}
		if (odataValue is string value)
		{
			return ODataUtility.ParseHexBinary(value);
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(byte[]).FullName));
	}

	public ODataPropertyClientValue(ODataInstanceAnnotation oDataInstanceAnnotation, ProxyContext proxyContext)
		: base(proxyContext)
	{
		if (oDataInstanceAnnotation == null)
		{
			throw new ArgumentNullException("oDataInstanceAnnotation");
		}
		ODataValue value = oDataInstanceAnnotation.Value;
		if (!(value is ODataNullValue))
		{
			ODataPrimitiveValue val = (ODataPrimitiveValue)(object)((value is ODataPrimitiveValue) ? value : null);
			if (val != null)
			{
				m_odataValue = val.Value;
			}
			else
			{
				m_odataValue = value;
			}
		}
	}

	public ODataPropertyClientValue(ODataProperty oDataProperty, ProxyContext proxyContext)
		: base(proxyContext)
	{
		if (oDataProperty == null)
		{
			throw new ArgumentNullException("oDataProperty");
		}
		m_odataValue = oDataProperty.Value;
	}

	internal ODataPropertyClientValue(object odataValue, ProxyContext proxyContext)
		: base(proxyContext)
	{
		m_odataValue = odataValue;
	}

	public override T ConvertTo<T>()
	{
		if (m_odataValue == null)
		{
			return default(T);
		}
		Type type = typeof(T);
		if (!KillSwitch.IsActivated(NullableKillSwitch, "04/11/2018", "NullableKillSwitch") && Nullable.GetUnderlyingType(type) != null)
		{
			type = Nullable.GetUnderlyingType(typeof(T));
		}
		if (s_converter.TryGetValue(type, out var value))
		{
			return (T)value(m_odataValue);
		}
		if (type.IsEnum)
		{
			Type enumUnderlyingType = type.GetEnumUnderlyingType();
			if (s_converter.TryGetValue(enumUnderlyingType, out value))
			{
				object obj = value(m_odataValue);
				return (T)obj;
			}
		}
		if (ConvertToComplexType(type, out var value2))
		{
			return (T)value2;
		}
		if (ConvertToMultiValue(type, out value2))
		{
			return (T)value2;
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", type.FullName));
	}

	internal override object ConvertTo(Type expectedType)
	{
		if (m_odataValue == null)
		{
			return Utility.GetDefaultValue(expectedType);
		}
		if (s_converter.TryGetValue(expectedType, out var value))
		{
			return value(m_odataValue);
		}
		if (expectedType.IsEnum)
		{
			Type enumUnderlyingType = expectedType.GetEnumUnderlyingType();
			if (s_converter.TryGetValue(enumUnderlyingType, out value))
			{
				return value(m_odataValue);
			}
		}
		if (ConvertToComplexType(expectedType, out var value2))
		{
			return value2;
		}
		if (ConvertToMultiValue(expectedType, out value2))
		{
			return value2;
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", expectedType.FullName));
	}

	private bool ConvertToComplexType(Type expectedType, out object value)
	{
		value = null;
		ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(expectedType, base.ProxyContext.ServiceHost);
		if (valueTypeConverter == null)
		{
			return false;
		}
		object odataValue = m_odataValue;
		ODataComplexValue val = (ODataComplexValue)((odataValue is ODataComplexValue) ? odataValue : null);
		if (val == null)
		{
			return false;
		}
		string typeName = val.TypeName;
		if (string.IsNullOrEmpty(typeName))
		{
			throw new InvalidClientQueryException(Resources.GetString("MissedTypeName"));
		}
		ValueTypeConverter valueTypeConverterForEdmTypeName = ProxyMap.GetValueTypeConverterForEdmTypeName(typeName, base.ProxyContext.ServiceHost);
		if (valueTypeConverterForEdmTypeName == null)
		{
			throw new ServerProxyNotFoundException(typeName);
		}
		if (!valueTypeConverter.TargetType.IsAssignableFrom(valueTypeConverterForEdmTypeName.TargetType))
		{
			throw new InvalidClientQueryException(Resources.GetString("TypeNotMatch", typeName, valueTypeConverter.TargetTypeScriptClientFullName));
		}
		Dictionary<string, ClientValue> dictionary = new Dictionary<string, ClientValue>();
		foreach (ODataProperty property in val.Properties)
		{
			dictionary[property.Name] = new ODataPropertyClientValue(property, base.ProxyContext);
		}
		NamedClientValueCollection values = new NamedClientValueCollection(dictionary);
		value = valueTypeConverterForEdmTypeName.CustomCreateFrom(values, base.ProxyContext);
		if (value == null)
		{
			value = valueTypeConverterForEdmTypeName.CreateFrom(values, base.ProxyContext);
		}
		return true;
	}

	private bool ConvertToMultiValue(Type exptectedType, out object value)
	{
		if (exptectedType.IsArray)
		{
			Type elementType = exptectedType.GetElementType();
			MethodInfo method = typeof(ODataPropertyClientValue).GetMethod("ConvertToArray", BindingFlags.Instance | BindingFlags.NonPublic);
			method = method.MakeGenericMethod(elementType);
			value = method.Invoke(this, null);
			return true;
		}
		if (exptectedType == typeof(StringCollection))
		{
			value = ConvertStringCollection();
			return true;
		}
		if (exptectedType.IsGenericType)
		{
			if (exptectedType.GetGenericTypeDefinition() == typeof(List<object>).GetGenericTypeDefinition() || exptectedType.GetGenericTypeDefinition() == typeof(IList<object>).GetGenericTypeDefinition() || exptectedType.GetGenericTypeDefinition() == typeof(IEnumerable<object>).GetGenericTypeDefinition())
			{
				Type type = exptectedType.GetGenericArguments()[0];
				MethodInfo method2 = typeof(ODataPropertyClientValue).GetMethod("ConvertToList", BindingFlags.Instance | BindingFlags.NonPublic);
				method2 = method2.MakeGenericMethod(type);
				value = method2.Invoke(this, null);
				return true;
			}
			if (exptectedType.GetGenericTypeDefinition() == typeof(Collection<object>).GetGenericTypeDefinition())
			{
				Type type2 = exptectedType.GetGenericArguments()[0];
				MethodInfo method3 = typeof(ODataPropertyClientValue).GetMethod("ConvertToCollection", BindingFlags.Instance | BindingFlags.NonPublic);
				method3 = method3.MakeGenericMethod(type2);
				value = method3.Invoke(this, null);
				return true;
			}
			if (exptectedType.GetGenericTypeDefinition() == typeof(ReadOnlyCollection<object>).GetGenericTypeDefinition())
			{
				Type type3 = exptectedType.GetGenericArguments()[0];
				MethodInfo method4 = typeof(ODataPropertyClientValue).GetMethod("ConvertToReadOnlyCollection", BindingFlags.Instance | BindingFlags.NonPublic);
				method4 = method4.MakeGenericMethod(type3);
				value = method4.Invoke(this, null);
				return true;
			}
			if (Utility.IsStringKeyDictionary(exptectedType, out var valueType) && (ODataUtility.IsODataPrimitive(valueType) || valueType == typeof(object)))
			{
				MethodInfo method5 = typeof(ODataPropertyClientValue).GetMethod("ConvertToDictionary", BindingFlags.Instance | BindingFlags.NonPublic);
				method5 = method5.MakeGenericMethod(valueType);
				value = method5.Invoke(this, null);
				return true;
			}
		}
		value = null;
		return false;
	}

	private List<ElementType> ConvertToList<ElementType>()
	{
		object odataValue = m_odataValue;
		ODataCollectionValue val = (ODataCollectionValue)((odataValue is ODataCollectionValue) ? odataValue : null);
		if (val == null)
		{
			throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(List<ElementType>).FullName));
		}
		List<ElementType> list = new List<ElementType>();
		foreach (object item2 in val.Items)
		{
			ODataPropertyClientValue oDataPropertyClientValue = new ODataPropertyClientValue(item2, base.ProxyContext);
			ElementType item = oDataPropertyClientValue.ConvertTo<ElementType>();
			list.Add(item);
		}
		return list;
	}

	private StringCollection ConvertStringCollection()
	{
		object odataValue = m_odataValue;
		ODataCollectionValue val = (ODataCollectionValue)((odataValue is ODataCollectionValue) ? odataValue : null);
		if (val == null)
		{
			throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(StringCollection).FullName));
		}
		StringCollection stringCollection = new StringCollection();
		foreach (object item in val.Items)
		{
			ODataPropertyClientValue oDataPropertyClientValue = new ODataPropertyClientValue(item, base.ProxyContext);
			string value = oDataPropertyClientValue.ConvertTo<string>();
			stringCollection.Add(value);
		}
		return stringCollection;
	}

	private ElementType[] ConvertToArray<ElementType>()
	{
		List<ElementType> list = ConvertToList<ElementType>();
		return list.ToArray();
	}

	private Collection<ElementType> ConvertToCollection<ElementType>()
	{
		List<ElementType> list = ConvertToList<ElementType>();
		return new Collection<ElementType>(list);
	}

	private ReadOnlyCollection<ElementType> ConvertToReadOnlyCollection<ElementType>()
	{
		List<ElementType> list = ConvertToList<ElementType>();
		return list.AsReadOnly();
	}

	private Dictionary<string, T> ConvertToDictionary<T>()
	{
		object odataValue = m_odataValue;
		ODataCollectionValue val = (ODataCollectionValue)((odataValue is ODataCollectionValue) ? odataValue : null);
		if (val == null)
		{
			throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(Dictionary<string, T>).FullName));
		}
		Dictionary<string, T> dictionary = new Dictionary<string, T>();
		foreach (object item in val.Items)
		{
			ODataComplexValue val2 = (ODataComplexValue)((item is ODataComplexValue) ? item : null);
			if (val2 == null)
			{
				throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(Dictionary<string, T>).FullName));
			}
			ODataProperty val3 = val2.Properties.FirstOrDefault((ODataProperty p) => p.Name == "Key");
			ODataProperty val4 = val2.Properties.FirstOrDefault((ODataProperty p) => p.Name == "Value");
			ODataProperty val5 = val2.Properties.FirstOrDefault((ODataProperty p) => p.Name == "ValueType");
			if (val3 == null || val4 == null || val5 == null)
			{
				throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(Dictionary<string, T>).FullName));
			}
			string text = val3.Value as string;
			string text2 = val4.Value as string;
			string text3 = val5.Value as string;
			if (text == null || text2 == null || text3 == null)
			{
				throw new ClientServiceException(Resources.GetString("CannotDeserializeData", typeof(Dictionary<string, T>).FullName));
			}
			ClientValue clientValue = ((!(text3 == "Null")) ? ((ClientValue)new ODataPropertyClientValue((object)text2, base.ProxyContext)) : ((ClientValue)new DefaultClientValue(base.ProxyContext)));
			if (typeof(T) == typeof(object))
			{
				if (!EdmTypeUtility.TryGetTypeFromEdmPrimitiveTypeName(text3, out var type))
				{
					base.ProxyContext.ServiceHost.SendTraceTag(5825665u, TraceLevel.Warning, "ValueType {0} in dictionary entry is not supported.", text3);
					throw new ClientServiceException(Resources.GetString("CannotDeserializeDictionaryEntry", text3));
				}
				dictionary[text] = (T)clientValue.ConvertTo(type);
			}
			else
			{
				T value = clientValue.ConvertTo<T>();
				dictionary[text] = value;
			}
		}
		return dictionary;
	}
}
