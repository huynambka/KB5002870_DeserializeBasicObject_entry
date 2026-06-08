using System;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class IndexedSchemaQuery
{
	private const string QueryAllDocuments = "*";

	private const string CrawledPropertiesRefinerSpec = "CrawledProperties";

	private const string ManagedPropertiesRefinerSpec = "ManagedProperties";

	internal const int AllHits = 0;

	private static readonly Guid RetrievalFlow = new Guid("93B3A2B7-2D47-4CD8-86F9-6A63E61FCE3D");

	private readonly string refinerSpec;

	internal IndexedSchemaQuery(string filter, int count, string threshold, IndexedSchemaQueryThresholdType thresholdType, IndexedSchemaQueryTarget target, IndexedSchemaSort sorting = IndexedSchemaSort.None)
	{
		refinerSpec = ((target == IndexedSchemaQueryTarget.CrawledProperties) ? "CrawledProperties" : "ManagedProperties") + CreateParameterList(CreateFilter3iParam(filter, count), CreateThresholdParam(threshold, thresholdType), CreateSortParam(sorting));
	}

	internal KeywordQuery ToKeywordQuery(IInternalSearchServiceApplication ssa, Guid tenantId)
	{
		SearchServiceApplication searchServiceApplication = ssa as SearchServiceApplication;
		if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
		{
			KeywordQuery keywordQuery = new KeywordQuery(searchServiceApplication);
			keywordQuery.QueryText = "*";
			keywordQuery.EnableQueryRules = false;
			keywordQuery.SourceId = RetrievalFlow;
			keywordQuery.PartitionId = ((tenantId != Guid.Empty) ? tenantId : SPServiceApplicationUtilities.DefaultPartitionId);
			KeywordQuery keywordQuery2 = keywordQuery;
			keywordQuery2.QueryProperties["RefinerSpecs"] = refinerSpec;
			return keywordQuery2;
		}
		throw new ArgumentException("Unable to cast provided IInternalSearchServiceApplication to SearchServiceApplication", "ssa");
	}

	public override string ToString()
	{
		return refinerSpec;
	}

	private string CreateParameterList(params string[] parameters)
	{
		string text = string.Join(",", parameters.Where((string x) => !string.IsNullOrEmpty(x)));
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		return $"({text})";
	}

	private string CreateThresholdParam(string threshold, IndexedSchemaQueryThresholdType type)
	{
		if (string.IsNullOrEmpty(threshold) || type == IndexedSchemaQueryThresholdType.None)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder("threshold=");
		switch (type)
		{
		case IndexedSchemaQueryThresholdType.After:
			stringBuilder.Append("after");
			break;
		case IndexedSchemaQueryThresholdType.AfterWith:
			stringBuilder.Append("afterwith");
			break;
		case IndexedSchemaQueryThresholdType.Before:
			stringBuilder.Append("before");
			break;
		case IndexedSchemaQueryThresholdType.BeforeWith:
			stringBuilder.Append("beforewith");
			break;
		}
		stringBuilder.Append("/");
		stringBuilder.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(threshold)));
		return stringBuilder.ToString();
	}

	private string CreateFilter3iParam(string filter, int count)
	{
		if (string.IsNullOrEmpty(filter))
		{
			if (count == 0)
			{
				return null;
			}
			filter = "*";
		}
		return $"filter3i={((count != 0) ? count : int.MaxValue)}/0/{Convert.ToBase64String(Encoding.UTF8.GetBytes(filter.ToLowerInvariant()))}";
	}

	private string CreateSortParam(IndexedSchemaSort sorting)
	{
		return sorting switch
		{
			IndexedSchemaSort.Ascending => "sort=name/ascending", 
			IndexedSchemaSort.Descending => "sort=name/descending", 
			_ => string.Empty, 
		};
	}
}
