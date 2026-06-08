using System;
using System.Linq.Expressions;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

internal static class DynamicExpression
{
	public static Expression Parse(Type resultType, string expression, FunctionRegistry functionRegistry, params object[] values)
	{
		ExpressionParser expressionParser = new ExpressionParser(null, expression, functionRegistry, values);
		return expressionParser.Parse(resultType);
	}

	public static LambdaExpression ParseLambda(Type typeOfIt, Type resultType, string expression, FunctionRegistry functionRegistry, params object[] values)
	{
		return ParseLambda(new ParameterExpression[1] { Expression.Parameter(typeOfIt, string.Empty) }, resultType, expression, functionRegistry, values);
	}

	public static LambdaExpression ParseLambda(ParameterExpression[] parameters, Type resultType, string expression, FunctionRegistry functionRegistry, params object[] values)
	{
		ExpressionParser expressionParser = new ExpressionParser(parameters, expression, functionRegistry, values);
		return Expression.Lambda(expressionParser.Parse(resultType), parameters);
	}

	public static Expression<Func<T, TResult>> ParseLambda<T, TResult>(string expression, FunctionRegistry functionRegistry, params object[] values)
	{
		return (Expression<Func<T, TResult>>)ParseLambda(typeof(T), typeof(TResult), expression, functionRegistry, values);
	}
}
