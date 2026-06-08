using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

[Serializable]
public sealed class TuningQuery
{
	public int QueryId;

	public string UserQuery;

	public int QuerySetId;

	public List<TuningQueryContext> ContextValues;

	public List<JudgedDocument> Documents;

	public int NumDocuments => Documents.Count;

	public TuningQuery()
	{
		QueryId = int.MinValue;
		UserQuery = null;
		ContextValues = new List<TuningQueryContext>();
		Documents = new List<JudgedDocument>();
	}

	public TuningQuery(int QId, string UQuery, int QSId)
	{
		QueryId = QId;
		UserQuery = UQuery;
		QuerySetId = QSId;
		ContextValues = new List<TuningQueryContext>();
		Documents = new List<JudgedDocument>();
	}

	internal void AddJudgedDocument(JudgedDocument doc)
	{
		Documents.Add(doc);
	}

	internal void AddContext(TuningQueryContext ctx)
	{
		ContextValues.Add(ctx);
	}
}
