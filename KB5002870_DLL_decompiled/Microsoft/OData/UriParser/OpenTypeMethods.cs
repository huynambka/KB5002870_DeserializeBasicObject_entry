using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal static class OpenTypeMethods
{
	internal static readonly MethodInfo AddMethodInfo = GetMethodInfo("Add");

	internal static readonly MethodInfo AndAlsoMethodInfo = GetMethodInfo("AndAlso");

	internal static readonly MethodInfo ConvertMethodInfo = GetMethodInfo("Convert");

	internal static readonly MethodInfo DivideMethodInfo = GetMethodInfo("Divide");

	internal static readonly MethodInfo EqualMethodInfo = GetMethodInfo("Equal");

	internal static readonly MethodInfo GreaterThanMethodInfo = GetMethodInfo("GreaterThan");

	internal static readonly MethodInfo GreaterThanOrEqualMethodInfo = GetMethodInfo("GreaterThanOrEqual");

	internal static readonly MethodInfo LessThanMethodInfo = GetMethodInfo("LessThan");

	internal static readonly MethodInfo LessThanOrEqualMethodInfo = GetMethodInfo("LessThanOrEqual");

	internal static readonly MethodInfo ModuloMethodInfo = GetMethodInfo("Modulo");

	internal static readonly MethodInfo MultiplyMethodInfo = GetMethodInfo("Multiply");

	internal static readonly MethodInfo NegateMethodInfo = GetMethodInfo("Negate");

	internal static readonly MethodInfo NotMethodInfo = GetMethodInfo("Not");

	internal static readonly MethodInfo NotEqualMethodInfo = GetMethodInfo("NotEqual");

	internal static readonly MethodInfo OrElseMethodInfo = GetMethodInfo("OrElse");

	internal static readonly MethodInfo SubtractMethodInfo = GetMethodInfo("Subtract");

	internal static readonly MethodInfo TypeIsMethodInfo = GetMethodInfo("TypeIs");

	internal static readonly MethodInfo GetValueOpenPropertyMethodInfo = GetMethodInfo("GetValue");

	internal static readonly MethodInfo GetCollectionValueOpenPropertyMethodInfo = GetMethodInfo("GetCollectionValue");

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object GetValue(object value, string propertyName)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static IEnumerable<object> GetCollectionValue(object value, string propertyName)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Add(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object AndAlso(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Divide(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Equal(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object GreaterThan(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object GreaterThanOrEqual(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object LessThan(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object LessThanOrEqual(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Modulo(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Multiply(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object NotEqual(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object OrElse(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Subtract(object left, object right)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Negate(object value)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Not(object value)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Convert(object value, IEdmTypeReference typeReference)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object TypeIs(object value, IEdmTypeReference typeReference)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Concat(object first, object second)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object EndsWith(object targetString, object substring)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object IndexOf(object targetString, object substring)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Length(object value)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Replace(object targetString, object substring, object newString)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object StartsWith(object targetString, object substring)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Substring(object targetString, object startIndex)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Substring(object targetString, object startIndex, object length)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Contains(object targetString, object substring)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Globalization", "CA1308", Justification = "Need to support ToLower function")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object ToLower(object targetString)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object ToUpper(object targetString)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Trim(object targetString)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Year(object dateTime)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Month(object dateTime)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Day(object dateTime)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Hour(object dateTime)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Minute(object dateTime)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Second(object dateTime)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Ceiling(object value)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Floor(object value)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Parameters will be used in the actual impl")]
	public static object Round(object value)
	{
		throw new NotImplementedException();
	}

	internal static Expression AddExpression(Expression left, Expression right)
	{
		return Expression.Add(ExpressionAsObject(left), ExpressionAsObject(right), AddMethodInfo);
	}

	internal static Expression AndAlsoExpression(Expression left, Expression right)
	{
		return Expression.Call(AndAlsoMethodInfo, ExpressionAsObject(left), ExpressionAsObject(right));
	}

	internal static Expression DivideExpression(Expression left, Expression right)
	{
		return Expression.Divide(ExpressionAsObject(left), ExpressionAsObject(right), DivideMethodInfo);
	}

	internal static Expression EqualExpression(Expression left, Expression right)
	{
		return Expression.Equal(ExpressionAsObject(left), ExpressionAsObject(right), liftToNull: false, EqualMethodInfo);
	}

	internal static Expression GreaterThanExpression(Expression left, Expression right)
	{
		return Expression.GreaterThan(ExpressionAsObject(left), ExpressionAsObject(right), liftToNull: false, GreaterThanMethodInfo);
	}

	internal static Expression GreaterThanOrEqualExpression(Expression left, Expression right)
	{
		return Expression.GreaterThanOrEqual(ExpressionAsObject(left), ExpressionAsObject(right), liftToNull: false, GreaterThanOrEqualMethodInfo);
	}

	internal static Expression LessThanExpression(Expression left, Expression right)
	{
		return Expression.LessThan(ExpressionAsObject(left), ExpressionAsObject(right), liftToNull: false, LessThanMethodInfo);
	}

	internal static Expression LessThanOrEqualExpression(Expression left, Expression right)
	{
		return Expression.LessThanOrEqual(ExpressionAsObject(left), ExpressionAsObject(right), liftToNull: false, LessThanOrEqualMethodInfo);
	}

	internal static Expression ModuloExpression(Expression left, Expression right)
	{
		return Expression.Modulo(ExpressionAsObject(left), ExpressionAsObject(right), ModuloMethodInfo);
	}

	internal static Expression MultiplyExpression(Expression left, Expression right)
	{
		return Expression.Multiply(ExpressionAsObject(left), ExpressionAsObject(right), MultiplyMethodInfo);
	}

	internal static Expression OrElseExpression(Expression left, Expression right)
	{
		return Expression.Call(OrElseMethodInfo, ExpressionAsObject(left), ExpressionAsObject(right));
	}

	internal static Expression NotEqualExpression(Expression left, Expression right)
	{
		return Expression.NotEqual(ExpressionAsObject(left), ExpressionAsObject(right), liftToNull: false, NotEqualMethodInfo);
	}

	internal static Expression SubtractExpression(Expression left, Expression right)
	{
		return Expression.Subtract(ExpressionAsObject(left), ExpressionAsObject(right), SubtractMethodInfo);
	}

	internal static Expression NegateExpression(Expression expression)
	{
		return Expression.Negate(ExpressionAsObject(expression), NegateMethodInfo);
	}

	internal static Expression NotExpression(Expression expression)
	{
		return Expression.Not(ExpressionAsObject(expression), NotMethodInfo);
	}

	private static Expression ExpressionAsObject(Expression expression)
	{
		if (!expression.Type.IsValueType())
		{
			return expression;
		}
		return Expression.Convert(expression, typeof(object));
	}

	private static MethodInfo GetMethodInfo(string methodName)
	{
		return typeof(OpenTypeMethods).GetMethod(methodName, isPublic: true, isStatic: true);
	}
}
