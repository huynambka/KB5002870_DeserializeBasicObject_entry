using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectParameters : QueryObjectElementContainer
{
	private Dictionary<string, QueryObjectParameter> m_parameters;

	public override int Count
	{
		get
		{
			if (m_parameters == null)
			{
				return 0;
			}
			return m_parameters.Count;
		}
	}

	internal QueryObjectParameter this[string name]
	{
		get
		{
			EnsureObject();
			if (!m_parameters.TryGetValue(name, out var value))
			{
				return null;
			}
			return value;
		}
	}

	public override IEnumerator GetEnumerator()
	{
		EnsureObject();
		foreach (KeyValuePair<string, QueryObjectParameter> paramEntry in m_parameters)
		{
			KeyValuePair<string, QueryObjectParameter> keyValuePair = paramEntry;
			yield return keyValuePair.Value;
		}
	}

	internal void Add(QueryObjectParameter parameter)
	{
		EnsureObject();
		m_parameters.Add(parameter.Name, parameter);
	}

	private void EnsureObject()
	{
		if (m_parameters == null)
		{
			m_parameters = new Dictionary<string, QueryObjectParameter>(StringComparer.OrdinalIgnoreCase);
		}
	}
}
