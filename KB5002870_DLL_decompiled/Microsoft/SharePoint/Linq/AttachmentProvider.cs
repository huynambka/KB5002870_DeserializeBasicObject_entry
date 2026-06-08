using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Rules;

namespace Microsoft.SharePoint.Linq;

internal class AttachmentProvider : IQueryProvider
{
	public static readonly AttachmentProvider Singleton = new AttachmentProvider();

	IQueryable<T> IQueryProvider.CreateQuery<T>(Expression expression)
	{
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		return new AttachmentQuery<T>(expression);
	}

	IQueryable IQueryProvider.CreateQuery(Expression expression)
	{
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (!Util.IsIEnumerable(expression.Type, out var element))
		{
			ULS.SendTraceTag(6875074u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Type '{0}' is not IEnumerable", new object[1] { expression.Type });
			throw new ArgumentException(Resources.GetString("InvalidExpressionType"), "expression");
		}
		ConstructorInfo constructor = typeof(AttachmentQuery<>).MakeGenericType(element).GetConstructor(new Type[1] { typeof(Expression) });
		return (IQueryable)constructor.Invoke(new object[1] { expression });
	}

	T IQueryProvider.Execute<T>(Expression expression)
	{
		return Execute<T>(expression);
	}

	object IQueryProvider.Execute(Expression expression)
	{
		return Execute<object>(expression);
	}

	internal static T Execute<T>(Expression expression)
	{
		return Compile<T>(AttachmentProcessor.Process(expression))();
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private static Func<T> Compile<T>(Expression expression)
	{
		return Expression.Lambda<Func<T>>(expression, new ParameterExpression[0]).Compile();
	}
}
