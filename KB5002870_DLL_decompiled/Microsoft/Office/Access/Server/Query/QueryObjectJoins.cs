using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectJoins : QueryObjectElementContainer
{
	private const int InitialCapacity = 6;

	private ArrayList m_joins;

	public override int Count
	{
		get
		{
			if (m_joins == null)
			{
				return 0;
			}
			return m_joins.Count;
		}
	}

	public QueryObjectJoin Single()
	{
		return (QueryObjectJoin)m_joins[0];
	}

	public override IEnumerator GetEnumerator()
	{
		EnsureObject();
		return m_joins.GetEnumerator();
	}

	internal void Add(QueryObjectJoin join)
	{
		EnsureObject();
		m_joins.Add(join);
	}

	internal void Remove(QueryObjectJoin join)
	{
		EnsureObject();
		m_joins.Remove(join);
	}

	internal QueryObjectJoin FindJoinBySource(QueryObjectSource leftSource, QueryObjectSource rightSource)
	{
		if (m_joins != null)
		{
			foreach (QueryObjectJoin join in m_joins)
			{
				if (leftSource == join.Left && rightSource == join.Right)
				{
					return join;
				}
			}
		}
		return null;
	}

	internal void LogInformation()
	{
		if (Count == 0)
		{
			return;
		}
		Dictionary<QueryObjectJoinType, int> dictionary = new Dictionary<QueryObjectJoinType, int>(Enum.GetValues(typeof(QueryObjectJoinType)).Length);
		foreach (QueryObjectJoinType value in Enum.GetValues(typeof(QueryObjectJoinType)))
		{
			dictionary.Add(value, 0);
		}
		foreach (QueryObjectJoin join in m_joins)
		{
			dictionary[join.Type] = dictionary[join.Type]++;
		}
		int num = dictionary[QueryObjectJoinType.Inner];
		int num2 = dictionary[QueryObjectJoinType.LeftOuter];
		int num3 = dictionary[QueryObjectJoinType.RightOuter];
		ULS.SendTraceTag(1634612847u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Medium, "QueryObjectJoins.LogInformation joins count: {0}, inner: {1}, leftOuter: {2}, rightOuter: {3}.", Count, num, num2, num3);
	}

	private void EnsureObject()
	{
		if (m_joins == null)
		{
			m_joins = new ArrayList(6);
		}
	}
}
