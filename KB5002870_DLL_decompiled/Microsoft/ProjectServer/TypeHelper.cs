using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace Microsoft.ProjectServer;

public static class TypeHelper
{
	public static Type FindIEnumerable(Type enumerable)
	{
		if (enumerable == null || enumerable == typeof(string))
		{
			return null;
		}
		if (enumerable.IsArray)
		{
			return typeof(IEnumerable<>).MakeGenericType(enumerable.GetElementType());
		}
		if (enumerable.IsGenericType)
		{
			Type[] genericArguments = enumerable.GetGenericArguments();
			foreach (Type type in genericArguments)
			{
				Type type2 = typeof(IEnumerable<>).MakeGenericType(type);
				if (type2.IsAssignableFrom(enumerable))
				{
					return type2;
				}
			}
		}
		Type[] interfaces = enumerable.GetInterfaces();
		if (interfaces != null && interfaces.Length > 0)
		{
			Type[] array = interfaces;
			foreach (Type enumerable2 in array)
			{
				Type type3 = FindIEnumerable(enumerable2);
				if (type3 != null)
				{
					return type3;
				}
			}
		}
		if (enumerable.BaseType != null && enumerable.BaseType != typeof(object))
		{
			return FindIEnumerable(enumerable.BaseType);
		}
		return null;
	}

	public static Type GetSequenceType(Type elementType)
	{
		return typeof(IEnumerable<>).MakeGenericType(elementType);
	}

	public static Type GetElementType(Type genericType)
	{
		Type type = FindIEnumerable(genericType);
		if (type == null)
		{
			return genericType;
		}
		return type.GetGenericArguments()[0];
	}

	public static bool IsNullableType(Type type)
	{
		if (type != null && type.IsGenericType)
		{
			return type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
		return false;
	}

	public static bool IsNullAssignable(Type type)
	{
		if (type.IsValueType)
		{
			return IsNullableType(type);
		}
		return true;
	}

	public static Type GetNonNullableType(Type type)
	{
		if (IsNullableType(type))
		{
			return type.GetGenericArguments()[0];
		}
		return type;
	}

	public static Type GetNullAssignableType(Type type)
	{
		if (!IsNullAssignable(type))
		{
			return typeof(Nullable<>).MakeGenericType(type);
		}
		return type;
	}

	public static ConstantExpression GetNullConstant(Type type)
	{
		return Expression.Constant(null, GetNullAssignableType(type));
	}

	public static Type GetMemberType(MemberInfo memberInfo)
	{
		FieldInfo fieldInfo = memberInfo as FieldInfo;
		if (fieldInfo != null)
		{
			return fieldInfo.FieldType;
		}
		PropertyInfo propertyInfo = memberInfo as PropertyInfo;
		if (propertyInfo != null)
		{
			return propertyInfo.PropertyType;
		}
		EventInfo eventInfo = memberInfo as EventInfo;
		if (eventInfo != null)
		{
			return eventInfo.EventHandlerType;
		}
		MethodInfo methodInfo = memberInfo as MethodInfo;
		if (methodInfo != null)
		{
			return methodInfo.ReturnType;
		}
		return null;
	}

	public static object GetDefault(Type type)
	{
		if (type.IsValueType && !IsNullableType(type))
		{
			return Activator.CreateInstance(type);
		}
		return null;
	}

	public static bool IsReadOnly(MemberInfo member)
	{
		switch (member.MemberType)
		{
		case MemberTypes.Field:
			return (((FieldInfo)member).Attributes & FieldAttributes.InitOnly) != 0;
		case MemberTypes.Property:
		{
			PropertyInfo propertyInfo = (PropertyInfo)member;
			if (propertyInfo.CanWrite)
			{
				return propertyInfo.GetSetMethod() == null;
			}
			return true;
		}
		default:
			return true;
		}
	}

	public static bool IsInteger(Type type)
	{
		switch (Type.GetTypeCode(type))
		{
		case TypeCode.SByte:
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
			return true;
		default:
			return false;
		}
	}
}
