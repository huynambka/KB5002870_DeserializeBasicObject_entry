using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Rules;

namespace Microsoft.SharePoint.Linq;

internal class SPLinqProvider : IQueryProvider
{
	public static readonly SPLinqProvider Singleton = new SPLinqProvider();

	IQueryable<T> IQueryProvider.CreateQuery<T>(Expression expression)
	{
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		return new LinqQuery<T>(expression);
	}

	IQueryable IQueryProvider.CreateQuery(Expression expression)
	{
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (!Util.IsIEnumerable(expression.Type, out var element))
		{
			ULS.SendTraceTag(6877197u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Type '{0}' is not IEnumerable", new object[1] { expression.Type });
			throw new ArgumentException(Resources.GetString("InvalidExpressionType"), "expression");
		}
		ConstructorInfo constructor = typeof(LinqQuery<>).MakeGenericType(element).GetConstructor(new Type[1] { typeof(Expression) });
		return (IQueryable)constructor.Invoke(new object[1] { expression });
	}

	object IQueryProvider.Execute(Expression expression)
	{
		return Execute<object>(expression);
	}

	T IQueryProvider.Execute<T>(Expression expression)
	{
		return Execute<T>(expression);
	}

	internal static T Execute<T>(Expression expression)
	{
		List<Func<bool>> assumptions = null;
		return RewriteAndCompile<T>(expression, ref assumptions)();
	}

	internal static Func<T> RewriteAndCompile<T>(Expression expression, ref List<Func<bool>> assumptions)
	{
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (!typeof(T).IsAssignableFrom(expression.Type))
		{
			ULS.SendTraceTag(6877198u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Type '{0}' is not assignable from type '{1}'", new object[2]
			{
				expression.Type.FullName,
				typeof(T).FullName
			});
			throw new ArgumentException(Resources.GetString("IncompatibleExpressionType", expression.Type.FullName, typeof(T).FullName));
		}
		return Compile<T>(Rewrite(expression, ref assumptions));
	}

	private static Expression Rewrite(Expression expression, ref List<Func<bool>> assumptions)
	{
		expression = ToEnumerableProcessor.Process(expression, ref assumptions);
		expression = PushDownProcessor.Process(expression);
		QueryEfficiencyProcessor.Process(expression);
		return expression;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private static Func<T> Compile<T>(Expression expression)
	{
		return Expression.Lambda<Func<T>>(expression, new ParameterExpression[0]).Compile();
	}
}
