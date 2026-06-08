using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectOutputs
{
	private List<QueryObjectOutputBase> m_outputs = new List<QueryObjectOutputBase>();

	private IDictionary<string, QueryObjectOutputBase> m_aliasMap;

	private IBag<string, QueryObjectOutputDirect> m_unaliasedFieldNameMap;

	public int Count => m_outputs.Count;

	internal IDictionary<string, QueryObjectOutputBase> AliasMap => m_aliasMap;

	internal IBag<string, QueryObjectOutputDirect> UnaliasedFieldNameMap => m_unaliasedFieldNameMap;

	internal IEnumerable<QueryObjectOutputDirect> DirectOutputs => m_outputs.Where((QueryObjectOutputBase output) => output is QueryObjectOutputDirect).Cast<QueryObjectOutputDirect>();

	private IEnumerable<string> DisplayNames
	{
		get
		{
			foreach (QueryObjectOutputBase output in m_outputs)
			{
				yield return output.DisplayName;
			}
		}
	}

	private IEnumerable<QueryObjectOutputCalculated> CalculatedOutputs => m_outputs.Where((QueryObjectOutputBase output) => output is QueryObjectOutputCalculated).Cast<QueryObjectOutputCalculated>();

	public IEnumerator GetEnumerator()
	{
		return m_outputs.GetEnumerator();
	}

	internal QueryObjectOutputs()
	{
		m_aliasMap = new Dictionary<string, QueryObjectOutputBase>(StringComparer.OrdinalIgnoreCase);
		m_unaliasedFieldNameMap = new DictionaryBag<string, QueryObjectOutputDirect>(StringComparer.OrdinalIgnoreCase);
	}

	internal void Add(QueryObjectOutputBase output)
	{
		m_outputs.Add(output);
	}

	internal QueryObjectOutputDirect FindDirectOutput(string sourceName, string fieldName)
	{
		foreach (QueryObjectOutputDirect directOutput in DirectOutputs)
		{
			if (sourceName.Equals(directOutput.Source.DisplayName, StringComparison.OrdinalIgnoreCase) && fieldName.Equals(directOutput.Name, StringComparison.OrdinalIgnoreCase))
			{
				return directOutput;
			}
		}
		return null;
	}

	internal QueryObjectOutputCalculated FindCalculatedOutput(Expression expression)
	{
		string b = expression.GetSqlExpression().ToString();
		foreach (QueryObjectOutputCalculated calculatedOutput in CalculatedOutputs)
		{
			if (string.Equals(calculatedOutput.Expression.GetSqlExpression().ToString(), b, StringComparison.OrdinalIgnoreCase))
			{
				return calculatedOutput;
			}
		}
		return null;
	}

	internal string FindMatchingDisplayName(string fieldName)
	{
		string empty = string.Empty;
		string fieldNameWithoutBrackets = StringUtilities.Unbracket(fieldName);
		if (DisplayNames.Any((string name) => string.Equals(name, fieldNameWithoutBrackets, StringComparison.OrdinalIgnoreCase)))
		{
			return fieldName;
		}
		if (QueryUtilities.ParseField(fieldName, out var sourceName, out var fieldName2) && FindDirectOutput(sourceName, fieldName2) != null)
		{
			QueryObjectOutputDirect queryObjectOutputDirect = FindDirectOutput(sourceName, fieldName2);
			return queryObjectOutputDirect.DisplayName;
		}
		try
		{
			QueryObjectOutputDirect queryObjectOutputDirect2 = DirectOutputs.Single((QueryObjectOutputDirect output) => string.Equals(output.Name, fieldNameWithoutBrackets, StringComparison.OrdinalIgnoreCase));
			return queryObjectOutputDirect2.DisplayName;
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(869339u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryObjectOutputs.FindMatchingDisplayName: One of the fields used in order by expression doesn't appear in outputs.");
			throw new QueryException(AccessServerMessageId.QueryException_OrderNotInOutputs);
		}
	}
}
