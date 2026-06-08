using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

[Serializable]
public sealed class QuerySet
{
	public int QuerySetId;

	public string Name;

	public Guid ModelId;

	public List<TuningQuery> Queries;

	internal int QueryCount => Queries.Count;

	public QuerySet(int querySetId, string name, Guid modelId)
	{
		QuerySetId = querySetId;
		Name = name;
		ModelId = modelId;
		Queries = new List<TuningQuery>();
	}

	public QuerySet()
	{
		QuerySetId = int.MinValue;
		Name = null;
		ModelId = Guid.Empty;
		Queries = new List<TuningQuery>();
	}

	internal void AddQuery(TuningQuery query)
	{
		Queries.Add(query);
	}

	internal static bool IsValidQuerySetConstructionMethod(QuerySetConstructionMethods m)
	{
		switch (m)
		{
		case QuerySetConstructionMethods.FREQUENCY:
		case QuerySetConstructionMethods.RANDOM:
		case QuerySetConstructionMethods.POOR:
		case QuerySetConstructionMethods.MANUAL:
		case QuerySetConstructionMethods.HEADCLICKS:
			return true;
		default:
			return false;
		}
	}
}
