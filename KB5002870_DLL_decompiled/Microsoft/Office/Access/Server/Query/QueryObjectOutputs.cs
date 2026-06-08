using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectOutputs : QueryObjectElementContainer
{
	private const int InitialCapacity = 16;

	private const string DuplicatedFieldAliasPrefixFormat = "Expr{0}";

	private List<QueryObjectOutputBase> m_outputs = new List<QueryObjectOutputBase>(16);

	private uint m_nextDuplicateFieldAliasNum = 1000u;

	public override int Count => m_outputs.Count;

	public IEnumerable<QueryObjectOutputDirect> DirectOutputs => m_outputs.Where((QueryObjectOutputBase output) => output is QueryObjectOutputDirect).Cast<QueryObjectOutputDirect>();

	public override IEnumerator GetEnumerator()
	{
		return m_outputs.GetEnumerator();
	}

	internal void Add(QueryObjectOutputBase output)
	{
		m_outputs.Add(output);
	}

	internal string GetUniqueOutputName(QueryObjectSourceField field)
	{
		bool flag = SearchOutputs(field.DisplayName) != null;
		string text = null;
		while (flag)
		{
			text = GetDuplicateFieldOutputName();
			flag = SearchOutputs(text) != null;
		}
		return text;
	}

	private string GetDuplicateFieldOutputName()
	{
		string result = string.Format(CultureInfo.InvariantCulture, "Expr{0}", new object[1] { m_nextDuplicateFieldAliasNum });
		m_nextDuplicateFieldAliasNum++;
		return result;
	}

	private QueryObjectOutputBase SearchOutputs(string name)
	{
		foreach (QueryObjectOutputBase output in m_outputs)
		{
			if (name.Equals(output.DisplayName, StringComparison.Ordinal))
			{
				return output;
			}
		}
		return null;
	}
}
