using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

public static class OperatorPropertyUtils
{
	private static readonly Type ListType = typeof(IList);

	private static readonly Type EnumType = typeof(Enum);

	private static readonly Type GenericListType = typeof(IList<>);

	private static readonly Type DictionaryType = typeof(IDictionary);

	private static readonly Type GenericDictionaryType = typeof(IDictionary<, >);

	private static readonly Type GenericEnumerableType = typeof(IEnumerable<>);

	private static readonly Type NamedPlugInType = typeof(NamedPlugIn);

	private static readonly Type GenericNullType = typeof(Nullable<>);

	private static readonly Type genericListTypes = typeof(IList<>).GetGenericTypeDefinition().GetInterfaces()[2];

	private static Dictionary<Type, Dictionary<string, PropertyInfo>> propertyInfoCache = new Dictionary<Type, Dictionary<string, PropertyInfo>>();

	public static bool IsIdentifierCompatible(Type propertyType)
	{
		if (!IsStringCompatible(propertyType) && !IsExpressionType(propertyType))
		{
			return IsIdentifierType(propertyType);
		}
		return true;
	}

	public static bool IsStringCompatible(Type propertyType)
	{
		if (!(propertyType == typeof(string)) && !(propertyType == typeof(char)) && !(propertyType == typeof(char?)) && !(propertyType == typeof(ExpressionProperty)) && !IsEnumType(propertyType))
		{
			return IsNullableEnumType(propertyType);
		}
		return true;
	}

	public static bool IsGenericListType(Type propertyType)
	{
		if (propertyType.IsGenericType)
		{
			if (!propertyType.GetGenericTypeDefinition().Equals(GenericListType))
			{
				return propertyType.GetGenericTypeDefinition().Equals(GenericEnumerableType);
			}
			return true;
		}
		return false;
	}

	public static bool IsNonGenericListType(Type propertyType)
	{
		return ListType.IsAssignableFrom(propertyType);
	}

	public static bool IsGenericDictionaryType(Type propertyType)
	{
		if (propertyType.IsGenericType)
		{
			return propertyType.GetGenericTypeDefinition() == GenericDictionaryType;
		}
		return false;
	}

	public static bool IsNonGenericDictionaryType(Type propertyType)
	{
		return DictionaryType.IsAssignableFrom(propertyType);
	}

	public static bool IsEnumType(Type propertyType)
	{
		return EnumType.IsAssignableFrom(propertyType);
	}

	public static bool IsNullableEnumType(Type propertyType)
	{
		if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return EnumType.IsAssignableFrom(propertyType.GetGenericArguments()[0]);
		}
		return false;
	}

	public static bool IsNamedPlugInType(Type propertyType)
	{
		return NamedPlugInType.IsAssignableFrom(propertyType);
	}

	public static bool IsNullableType(Type propertyType)
	{
		if (propertyType.IsGenericType)
		{
			return propertyType.GetGenericTypeDefinition() == GenericNullType;
		}
		return false;
	}

	public static bool IsIdentifierType(Type propertyType)
	{
		return propertyType == typeof(IdentifierProperty);
	}

	public static bool IsExpressionType(Type propertyType)
	{
		return propertyType == typeof(ExpressionProperty);
	}

	public static bool IsDictionaryType(Type propertyType)
	{
		if (!IsGenericDictionaryType(propertyType))
		{
			return IsNonGenericDictionaryType(propertyType);
		}
		return true;
	}

	public static bool IsListType(Type propertyType)
	{
		if (!IsGenericListType(propertyType))
		{
			return IsNonGenericListType(propertyType);
		}
		return true;
	}

	public static bool IsNullableEnum(Type propertyType)
	{
		if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(int?).GetGenericTypeDefinition())
		{
			return Nullable.GetUnderlyingType(propertyType).IsEnum;
		}
		return false;
	}

	public static bool IsListOfString(Type propertyType)
	{
		if (IsGenericList(propertyType))
		{
			Type[] genericArguments = propertyType.GetGenericArguments();
			if (genericArguments.Length == 1 && genericArguments[0] == typeof(string))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsGenericList(Type propertyType)
	{
		if (propertyType.IsGenericType)
		{
			Type[] interfaces = propertyType.GetGenericTypeDefinition().GetInterfaces();
			foreach (Type o in interfaces)
			{
				if (genericListTypes.Equals(o))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static object ParseEnum(string value, Type targetType)
	{
		if (!string.IsNullOrEmpty(value))
		{
			try
			{
				return Enum.Parse(GetUnderlyingEnumType(targetType), value);
			}
			catch (ArgumentException)
			{
			}
		}
		return null;
	}

	public static PropertyInfo FindPropertyInfo(Type type, string name)
	{
		lock (propertyInfoCache)
		{
			if (!propertyInfoCache.TryGetValue(type, out var value))
			{
				value = new Dictionary<string, PropertyInfo>();
				propertyInfoCache[type] = value;
				PropertyInfo[] properties = type.GetProperties();
				PropertyInfo[] array = properties;
				foreach (PropertyInfo propertyInfo in array)
				{
					object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(PropertyAttribute), inherit: true);
					object[] array2 = customAttributes;
					foreach (object obj in array2)
					{
						PropertyAttribute propertyAttribute = (PropertyAttribute)obj;
						value[propertyAttribute.Name] = propertyInfo;
					}
				}
			}
			if (value.TryGetValue(name, out var value2))
			{
				return value2;
			}
			return null;
		}
	}

	private static Type GetUnderlyingEnumType(Type targetType)
	{
		if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(int?).GetGenericTypeDefinition())
		{
			return Nullable.GetUnderlyingType(targetType);
		}
		return targetType;
	}
}
