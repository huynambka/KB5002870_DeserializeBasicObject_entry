using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Microsoft.SharePoint.Utilities;

internal static class ExpressionUtility
{
	public static Expression StripQuotes(Expression exp)
	{
		while (exp != null && exp.NodeType == ExpressionType.Quote)
		{
			exp = ((UnaryExpression)exp).Operand;
		}
		return exp;
	}

	public static Expression StripConverts(Expression exp)
	{
		while (exp != null && exp.NodeType == ExpressionType.Convert)
		{
			exp = ((UnaryExpression)exp).Operand;
		}
		return exp;
	}

	internal static Type GetElementType(Type seqType)
	{
		Type type = FindIEnumerable(seqType);
		if (type == null)
		{
			return null;
		}
		return type.GetGenericArguments()[0];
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
