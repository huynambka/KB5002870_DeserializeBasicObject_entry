using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq;

internal sealed class LinqQuery<T> : IOrderedQueryable<T>, IQueryable<T>, IOrderedQueryable, IEnumerable<T>, IQueryable, IEnumerable
{
	private List<Func<bool>> assumptions;

	private Func<IEnumerable<T>> compiledQuery;

	private Expression expression;

	Expression IQueryable.Expression => expression;

	Type IQueryable.ElementType => typeof(T);

	IQueryProvider IQueryable.Provider => SPLinqProvider.Singleton;

	public LinqQuery(Expression expression)
	{
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (!typeof(IQueryable<T>).IsAssignableFrom(expression.Type))
		{
			ULS.SendTraceTag(6877199u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Type '{0}' is not an IQueryable<T> type", new object[1] { expression.Type });
			throw new ArgumentException(Resources.GetString("IncompatibleExpressionSequenceType"), "expression");
		}
		this.expression = expression;
	}

	[ReflectionPermission(SecurityAction.Assert, MemberAccess = true, RestrictedMemberAccess = true)]
	public IEnumerator<T> GetEnumerator()
	{
		if (assumptions != null)
		{
			foreach (Func<bool> assumption in assumptions)
			{
				if (!assumption())
				{
					assumptions = null;
					compiledQuery = null;
					break;
				}
			}
		}
		if (compiledQuery == null)
		{
			compiledQuery = SPLinqProvider.RewriteAndCompile<IEnumerable<T>>(expression, ref assumptions);
		}
		return compiledQuery().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
