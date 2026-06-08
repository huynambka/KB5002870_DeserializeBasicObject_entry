using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Dispatcher;
using System.Web.OData.Formatter;

namespace System.Web.OData;

internal static class TypeHelper
{
	public static Type ToNullable(this Type t)
	{
		if (t.IsNullable())
		{
			return t;
		}
		return typeof(Nullable<>).MakeGenericType(t);
	}

	public static Type GetInnerElementType(this Type type)
	{
		type.IsCollection(out var elementType);
		return elementType;
	}

	public static bool IsCollection(this Type type)
	{
		Type elementType;
		return type.IsCollection(out elementType);
	}

	public static bool IsCollection(this Type type, out Type elementType)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		elementType = type;
		if (type == typeof(string))
		{
			return false;
		}
		Type type2 = type.GetInterfaces().Union(new Type[1] { type }).FirstOrDefault((Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>));
		if (type2 != null)
		{
			elementType = type2.GetGenericArguments().Single();
			return true;
		}
		return false;
	}

	public static Type GetUnderlyingTypeOrSelf(Type type)
	{
		return Nullable.GetUnderlyingType(type) ?? type;
	}

	public static bool IsEnum(Type type)
	{
		Type underlyingTypeOrSelf = GetUnderlyingTypeOrSelf(type);
		return underlyingTypeOrSelf.IsEnum;
	}

	public static bool IsDateTime(Type type)
	{
		Type underlyingTypeOrSelf = GetUnderlyingTypeOrSelf(type);
		return Type.GetTypeCode(underlyingTypeOrSelf) == TypeCode.DateTime;
	}

	public static bool IsTimeSpan(Type type)
	{
		Type underlyingTypeOrSelf = GetUnderlyingTypeOrSelf(type);
		return underlyingTypeOrSelf == typeof(TimeSpan);
	}

	internal static bool IsQueryPrimitiveType(Type type)
	{
		type = GetInnerMostElementType(type);
		if (!type.IsEnum && !type.IsPrimitive && !(type == typeof(Uri)))
		{
			return EdmLibHelpers.GetEdmPrimitiveTypeOrNull(type) != null;
		}
		return true;
	}

	internal static Type GetInnerMostElementType(Type type)
	{
		while (true)
		{
			Type underlyingType = Nullable.GetUnderlyingType(type);
			if (underlyingType != null)
			{
				type = underlyingType;
				continue;
			}
			if (!type.HasElementType)
			{
				break;
			}
			type = type.GetElementType();
		}
		return type;
	}

	internal static Type GetImplementedIEnumerableType(Type type)
	{
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Task<>))
		{
			type = type.GetGenericArguments().First();
		}
		if (type.IsGenericType && type.IsInterface && (type.GetGenericTypeDefinition() == typeof(IEnumerable<>) || type.GetGenericTypeDefinition() == typeof(IQueryable<>)))
		{
			return GetInnerGenericType(type);
		}
		Type[] interfaces = type.GetInterfaces();
		Type[] array = interfaces;
		foreach (Type type2 in array)
		{
			if (type2.IsGenericType && (type2.GetGenericTypeDefinition() == typeof(IEnumerable<>) || type2.GetGenericTypeDefinition() == typeof(IQueryable<>)))
			{
				return GetInnerGenericType(type2);
			}
		}
		return null;
	}

	internal static IEnumerable<Type> GetLoadedTypes(IAssembliesResolver assembliesResolver)
	{
		List<Type> list = new List<Type>();
		ICollection<Assembly> assemblies = assembliesResolver.GetAssemblies();
		foreach (Assembly item in assemblies)
		{
			Type[] array = null;
			if (item == null || item.IsDynamic)
			{
				continue;
			}
			try
			{
				array = item.GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				array = ex.Types;
			}
			catch
			{
				continue;
			}
			if (array != null)
			{
				list.AddRange(array.Where((Type t) => t != null && t.IsVisible));
			}
		}
		return list;
	}

	private static Type GetInnerGenericType(Type interfaceType)
	{
		Type[] genericArguments = interfaceType.GetGenericArguments();
		if (genericArguments.Length == 1)
		{
			return genericArguments[0];
		}
		return null;
	}
}
