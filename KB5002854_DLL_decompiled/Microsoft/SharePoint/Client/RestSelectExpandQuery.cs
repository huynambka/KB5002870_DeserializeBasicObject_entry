using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client;

internal class RestSelectExpandQuery
{
	private Dictionary<string, RestSelectExpandQuery> m_properties;

	private bool m_hasWildcard;

	private string m_selectQuery;

	public string SelectQuery => m_selectQuery;

	public bool HasWildcard
	{
		get
		{
			return m_hasWildcard;
		}
		set
		{
			m_hasWildcard = value;
		}
	}

	public Dictionary<string, RestSelectExpandQuery> Properties => m_properties;

	public bool IsEmpty
	{
		get
		{
			if (!m_hasWildcard)
			{
				return m_properties.Count == 0;
			}
			return false;
		}
	}

	public RestSelectExpandQuery()
	{
		m_properties = new Dictionary<string, RestSelectExpandQuery>(StringComparer.OrdinalIgnoreCase);
	}

	public RestSelectExpandQuery(string selectQuery)
	{
		m_properties = new Dictionary<string, RestSelectExpandQuery>(StringComparer.OrdinalIgnoreCase);
		m_selectQuery = selectQuery;
	}

	internal static RestSelectExpandQuery CreateFrom(IEnumerable<string> expList, bool allowWildcard, string selectQuery)
	{
		RestSelectExpandQuery restSelectExpandQuery = new RestSelectExpandQuery(selectQuery);
		if (expList == null)
		{
			return restSelectExpandQuery;
		}
		foreach (string exp in expList)
		{
			string text = exp;
			RestSelectExpandQuery restSelectExpandQuery2 = restSelectExpandQuery;
			string[] array = text.Split('/');
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i];
				if (text2 == "*")
				{
					if (!allowWildcard)
					{
						throw new InvalidClientQueryException(Resources.GetString("InvalidQueryExpression", exp));
					}
					if (i != array.Length - 1)
					{
						throw new InvalidClientQueryException(Resources.GetString("InvalidQueryExpression", exp));
					}
					restSelectExpandQuery2.HasWildcard = true;
				}
				else
				{
					if (!restSelectExpandQuery2.Properties.TryGetValue(text2, out var value))
					{
						value = new RestSelectExpandQuery();
						restSelectExpandQuery2.Properties.Add(text2, value);
					}
					restSelectExpandQuery2 = value;
				}
			}
		}
		return restSelectExpandQuery;
	}
}
