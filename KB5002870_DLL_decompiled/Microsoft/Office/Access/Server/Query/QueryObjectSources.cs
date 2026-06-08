using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectSources : QueryObjectElementContainer
{
	private Dictionary<string, QueryObjectSource> m_sourcesByAlias = new Dictionary<string, QueryObjectSource>(StringComparer.OrdinalIgnoreCase);

	public override int Count => m_sourcesByAlias.Count;

	public QueryObjectSource Single()
	{
		return m_sourcesByAlias.Values.Single();
	}

	public override IEnumerator GetEnumerator()
	{
		return m_sourcesByAlias.Values.GetEnumerator();
	}

	public QueryObjectSource Find(string key)
	{
		if (m_sourcesByAlias.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	internal void Add(QueryObjectSource source)
	{
		m_sourcesByAlias.Add(source.Alias, source);
	}

	internal void Remove(QueryObjectSource source)
	{
		m_sourcesByAlias.Remove(source.Alias);
	}
}
