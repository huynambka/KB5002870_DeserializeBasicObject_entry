using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq;

internal class AttachmentQuery<T> : IOrderedQueryable<T>, IQueryable<T>, IOrderedQueryable, IEnumerable<T>, IQueryable, IEnumerable
{
	private Expression expression;

	Expression IQueryable.Expression => expression;

	Type IQueryable.ElementType => typeof(T);

	IQueryProvider IQueryable.Provider => AttachmentProvider.Singleton;

	public AttachmentQuery(Expression expression)
	{
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (!typeof(IQueryable<T>).IsAssignableFrom(expression.Type))
		{
			ULS.SendTraceTag(6875075u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Incompatible type '{0}'", new object[1] { expression.Type });
			throw new ArgumentException(Resources.GetString("IncompatibleExpressionSequenceType"), "expression");
		}
		this.expression = expression;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return AttachmentProvider.Execute<IEnumerable<T>>(expression).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
