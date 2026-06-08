using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal static class QueryProviderTypeSystem
{
	internal static Type GetElementType(Type seqType)
	{
		Type type = FindIEnumerable(seqType);
		if (!(type == null))
		{
			return type.GetGenericArguments()[0];
		}
		return seqType;
	}

	private static Type FindIEnumerable(Type seqType)
	{
		if (seqType == null || seqType == typeof(string))
		{
			return null;
		}
		if (seqType.IsArray)
		{
			return typeof(IEnumerable<>).MakeGenericType(seqType.GetElementType());
		}
		if (seqType.IsGenericType)
		{
			Type[] genericArguments = seqType.GetGenericArguments();
			foreach (Type type in genericArguments)
			{
				Type type2 = typeof(IEnumerable<>).MakeGenericType(type);
				if (type2.IsAssignableFrom(seqType))
				{
					return type2;
				}
			}
		}
		Type[] interfaces = seqType.GetInterfaces();
		if (interfaces != null && interfaces.Length > 0)
		{
			Type[] array = interfaces;
			foreach (Type seqType2 in array)
			{
				Type type3 = FindIEnumerable(seqType2);
				if (type3 != null)
				{
					return type3;
				}
			}
		}
		if (seqType.BaseType != null && seqType.BaseType != typeof(object))
		{
			return FindIEnumerable(seqType.BaseType);
		}
		return null;
	}
}
