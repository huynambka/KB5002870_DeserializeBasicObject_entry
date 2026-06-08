using System;
using System.Linq.Expressions;
using System.Reflection;

namespace AbsBlobStore;

public static class StaticReflection
{
	public static MethodInfo GetMethodInfo<TInstance, TArg1>(Expression<Action<TInstance, TArg1>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetMethodInfo<TInstance, TArg1, TArg2>(Expression<Action<TInstance, TArg1, TArg2>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetMethodInfo<TInstance, TArg1, TArg2, TArg3>(Expression<Action<TInstance, TArg1, TArg2, TArg3>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetMethodInfo<TInstance, TArg1, TArg2, TArg3, TArg4>(Expression<Action<TInstance, TArg1, TArg2, TArg3, TArg4>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetMethodInfo<TInstance>(Expression<Func<TInstance, object>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetMethodInfo<TInstance, TArg1>(Expression<Func<TInstance, TArg1, object>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetMethodInfo<TInstance, TArg1, TArg2>(Expression<Func<TInstance, TArg1, TArg2, object>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetMethodInfo<TInstance, TArg1, TArg2, TArg3>(Expression<Func<TInstance, TArg1, TArg2, TArg3, object>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetMethodInfo<TInstance, TArg1, TArg2, TArg3, TArg4>(Expression<Func<TInstance, TArg1, TArg2, TArg3, TArg4, object>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetStaticMethodInfo<TArg1>(Expression<Action<TArg1>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetStaticMethodInfo<TArg1, TArg2>(Expression<Action<TArg1, TArg2>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetStaticMethodInfo<TArg1, TArg2, TArg3>(Expression<Action<TArg1, TArg2, TArg3>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetStaticMethodInfo<TArg1, TArg2, TArg3, TArg4>(Expression<Action<TArg1, TArg2, TArg3, TArg4>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetStaticMethodInfo<TArg1>(Expression<Func<TArg1, object>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetStaticMethodInfo<TArg1, TArg2>(Expression<Func<TArg1, TArg2, object>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetStaticMethodInfo<TArg1, TArg2, TArg3>(Expression<Func<TArg1, TArg2, TArg3, object>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	public static MethodInfo GetStaticMethodInfo<TArg1, TArg2, TArg3, TArg4>(Expression<Func<TArg1, TArg2, TArg3, TArg4, object>> expression)
	{
		return GetMethodInfo(expression.Body);
	}

	private static MethodInfo GetMethodInfo(Expression expression)
	{
		MethodCallExpression methodCallExpression = null;
		if (expression is UnaryExpression unaryExpression)
		{
			methodCallExpression = (MethodCallExpression)unaryExpression.Operand;
		}
		if (methodCallExpression == null)
		{
			methodCallExpression = expression as MethodCallExpression;
		}
		return methodCallExpression.Method;
	}
}
