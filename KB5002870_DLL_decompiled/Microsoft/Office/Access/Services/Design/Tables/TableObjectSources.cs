using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal sealed class TableObjectSources : IEnumerable<TableObjectSource>, IEnumerable
{
	private Dictionary<string, TableObjectSource> m_sourcesByDisplayNames = new Dictionary<string, TableObjectSource>(StringComparer.OrdinalIgnoreCase);

	public int Count => m_sourcesByDisplayNames.Count;

	public TableObjectSource Single()
	{
		return m_sourcesByDisplayNames.Values.Single();
	}

	public IEnumerator<TableObjectSource> GetEnumerator()
	{
		return m_sourcesByDisplayNames.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerable<string> GetSourceNames()
	{
		return m_sourcesByDisplayNames.Values.Select((TableObjectSource source) => source.Name).Distinct(StringComparer.Ordinal);
	}

	public TableObjectSource Find(string key)
	{
		if (m_sourcesByDisplayNames.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	internal void Add(TableObjectSource source)
	{
		if (Find(source.DisplayName) == null)
		{
			m_sourcesByDisplayNames.Add(source.DisplayName, source);
		}
	}

	internal void Update(string oldKey, string newKey)
	{
		if (Find(oldKey) != null)
		{
			TableObjectSource value = new TableObjectSource(newKey);
			m_sourcesByDisplayNames.Remove(oldKey);
			m_sourcesByDisplayNames.Add(newKey, value);
		}
	}
}
