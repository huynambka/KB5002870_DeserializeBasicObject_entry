using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Office.Server.Utilities;

internal sealed class QueryClauseFieldLookupCollection : KeyedCollection<string, QueryClauseCollection>
{
	public QueryClauseCollection AllClauses
	{
		get
		{
			QueryClauseCollection queryClauseCollection = new QueryClauseCollection();
			using IEnumerator<QueryClauseCollection> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				QueryClauseCollection current = enumerator.Current;
				foreach (QueryClause item in current)
				{
					queryClauseCollection.Add(item);
				}
			}
			return queryClauseCollection;
		}
	}

	protected override string GetKeyForItem(QueryClauseCollection queryClausesForField)
	{
		if (queryClausesForField == null || queryClausesForField.Count == 0)
		{
			throw new ArgumentNullException("queryClausesForField");
		}
		return queryClausesForField[0].FieldName;
	}

	public QueryClauseCollection AddClause(QueryClause newClause)
	{
		QueryClauseCollection queryClauseCollection = null;
		if (newClause == null)
		{
			return null;
		}
		if (Contains(newClause.FieldName))
		{
			queryClauseCollection = base[newClause.FieldName];
			queryClauseCollection.Add(newClause);
		}
		else
		{
			queryClauseCollection = new QueryClauseCollection();
			queryClauseCollection.Add(newClause);
			Add(queryClauseCollection);
		}
		return queryClauseCollection;
	}

	public override string ToString()
	{
		return AllClauses.ToString();
	}
}
