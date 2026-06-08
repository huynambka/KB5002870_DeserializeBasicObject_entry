using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq;

internal class MemberExpressionMap : IEnumerable<KeyValuePair<object, Expression>>, IEnumerable
{
	private IList<KeyValuePair<object, Expression>> cache;

	public MemberExpressionMap()
	{
		cache = new List<KeyValuePair<object, Expression>>();
	}

	public void Add(object key, Expression e)
	{
		cache.Add(new KeyValuePair<object, Expression>(key, e));
	}

	public bool TryGetExpression(object key, out Expression e)
	{
		if (key is string text)
		{
			foreach (KeyValuePair<object, Expression> item in cache)
			{
				if (text == (string)item.Key)
				{
					e = item.Value;
					return true;
				}
			}
			e = null;
			return false;
		}
		MemberInfo memberInfo = key as MemberInfo;
		if (null != memberInfo)
		{
			foreach (KeyValuePair<object, Expression> item2 in cache)
			{
				if (Util.MemberInfoEqualityComparer.Comparer.Equals(memberInfo, (MemberInfo)item2.Key))
				{
					e = item2.Value;
					return true;
				}
			}
			e = null;
			return false;
		}
		ULS.SendTraceTag(6875330u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid operation for key '{0}'", new object[1] { (key == null) ? "null" : key });
		throw new InvalidOperationException();
	}

	public IEnumerator<KeyValuePair<object, Expression>> GetEnumerator()
	{
		return cache.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
