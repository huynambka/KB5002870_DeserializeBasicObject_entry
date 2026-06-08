using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectParameters
{
	private Dictionary<string, QueryObjectParameter> m_parameters;

	public int Count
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

	public IEnumerator GetEnumerator()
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
		if (m_parameters.TryGetValue(parameter.Name, out var value))
		{
			if (parameter.TypeInfo.Type != value.TypeInfo.Type || !string.Equals(parameter.TypeInfo.WidthString, value.TypeInfo.WidthString, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(795077u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryObjectParameters.Add: ambiguous parameter types provided for parameter. Parameter Name:{0}", parameter.Name);
				throw new QueryException(AccessServerMessageId.QueryException_ParameterTypeMismatch, parameter.Name);
			}
		}
		else
		{
			m_parameters.Add(parameter.Name, parameter);
		}
	}

	internal QueryObjectParameter Find(string name)
	{
		EnsureObject();
		m_parameters.TryGetValue(name, out var value);
		return value;
	}

	private void EnsureObject()
	{
		if (m_parameters == null)
		{
			m_parameters = new Dictionary<string, QueryObjectParameter>(StringComparer.OrdinalIgnoreCase);
		}
	}
}
