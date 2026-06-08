using System;
using System.Reflection;

namespace Cobalt.Reflection;

public static class GetAttribute
{
	public static TAttribute GetSingleCustomAttribute<TAttribute>(Type type, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = type.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(MethodInfo methodInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = methodInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(MemberInfo memberInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = memberInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(PropertyInfo propertyInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(FieldInfo fieldInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(ConstructorInfo constructorInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = constructorInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(ParameterInfo parameterInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = parameterInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}
}
