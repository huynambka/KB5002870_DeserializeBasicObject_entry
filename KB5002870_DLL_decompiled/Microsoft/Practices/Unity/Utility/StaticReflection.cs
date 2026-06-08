using System;
using System.Linq.Expressions;
using System.Reflection;

namespace Microsoft.Practices.Unity.Utility;

public static class StaticReflection
{
	public static MethodInfo GetMethodInfo(Expression<Action> expression)
	{
		return GetMethodInfo((LambdaExpression)expression);
	}

	public static MethodInfo GetMethodInfo<T>(Expression<Action<T>> expression)
	{
		return GetMethodInfo((LambdaExpression)expression);
	}

	private static MethodInfo GetMethodInfo(LambdaExpression lambda)
	{
		GuardProperExpressionForm(lambda.Body);
		MethodCallExpression methodCallExpression = (MethodCallExpression)lambda.Body;
		return methodCallExpression.Method;
	}

	public static MethodInfo GetPropertyGetMethodInfo<T, TProperty>(Expression<Func<T, TProperty>> expression)
	{
		PropertyInfo propertyInfo = GetPropertyInfo<T, TProperty>(expression);
		MethodInfo getMethod = propertyInfo.GetGetMethod();
		if (getMethod == null)
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
		return getMethod;
	}

	public static MethodInfo GetPropertySetMethodInfo<T, TProperty>(Expression<Func<T, TProperty>> expression)
	{
		PropertyInfo propertyInfo = GetPropertyInfo<T, TProperty>(expression);
		MethodInfo setMethod = propertyInfo.GetSetMethod();
		if (setMethod == null)
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
		return setMethod;
	}

	private static PropertyInfo GetPropertyInfo<T, TProperty>(LambdaExpression lambda)
	{
		if (!(lambda.Body is MemberExpression memberExpression))
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
		if (!(memberExpression.Member is PropertyInfo result))
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
		return result;
	}

	public static ConstructorInfo GetConstructorInfo<T>(Expression<Func<T>> expression)
	{
		if (!(expression.Body is NewExpression newExpression))
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
		return newExpression.Constructor;
	}

	private static void GuardProperExpressionForm(Expression expression)
	{
		if (expression.NodeType != ExpressionType.Call)
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
	}
}
