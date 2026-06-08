using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.SubstrateSearch.RestModel;
using Microsoft.SubstrateSearch.Api.PublicSchema;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SubstrateSearchResponseParser : IResponseParser
{
	private const string RankFieldName = "Rank";

	private const string DocIdFieldName = "DocId";

	private const string ReferenceIdFieldName = "ReferenceId";

	private const string ItemIdFieldName = "ItemId";

	private const string PathFieldName = "Path";

	private const string OriginalPathFieldName = "OriginalPath";

	private const string NotProvidedPath = "https://url_not_provided/";

	private static readonly List<string> MandatoryProperties = new List<string> { "Rank", "DocId", "ReferenceId", "ItemId" };

	private readonly Guid correlationId;

	private readonly List<string> requestedProperties = new List<string>();

	private SearchRequestConfig config;

	public SubstrateSearchResponseParser(SearchRequestConfig config)
	{
		this.config = config;
		correlationId = config.QueryProperties.CorrelationId;
		SetupRequestedProperties(config.QueryProperties);
	}

	public ResultTableCollection MapResponse(JToken responseToken)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		try
		{
			if (responseToken == null)
			{
				return null;
			}
			JsonSerializer val = new JsonSerializer();
			((Collection<JsonConverter>)(object)val.Converters).Add((JsonConverter)(object)new ResultConverter());
			SearchResponse searchResponse = responseToken.ToObject<SearchResponse>(val);
			return BuildResultTableCollection(searchResponse);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25211156u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Failed to read 3S search response. : [{0}]", ex.ToString());
			throw new ResponseMapperUnableToParseResponseException(ex.Message, ex);
		}
	}

	internal static ErrorDetails ReadErrorToken(JToken errorToken)
	{
		return errorToken.ToObject<ErrorDetails>();
	}

	private static void GetPathValue(DataRow row, Microsoft.SubstrateSearch.Api.PublicSchema.SearchResult result, string requestedPropertyName, string alternativePropertyName)
	{
		JProperty val = result.Source.Property(SubstrateSearchSchemaHelper.ToOutOfTheBoxCasing(alternativePropertyName));
		if (val != null)
		{
			row[requestedPropertyName] = val.GetValue();
		}
		else
		{
			row[requestedPropertyName] = "https://url_not_provided/" + result.ReferenceId;
		}
	}

	private void SetupRequestedProperties(QueryProperties queryProperties)
	{
		if (!(queryProperties is KeywordQueryProperties keywordQueryProperties))
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(MandatoryProperties, StringComparer.OrdinalIgnoreCase);
		StringEnumerator enumerator = keywordQueryProperties.SelectProperties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (hashSet.Add(current))
				{
					requestedProperties.Add(current);
					if (string.Equals("Path", current, StringComparison.OrdinalIgnoreCase) && hashSet.Add("OriginalPath"))
					{
						requestedProperties.Add("OriginalPath");
					}
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private ResultTableCollection BuildResultTableCollection(SearchResponse searchResponse)
	{
		if (searchResponse == null)
		{
			throw new ArgumentNullException("searchResponse");
		}
		ResultTableCollection resultTableCollection = new ResultTableCollection();
		resultTableCollection.Properties["Correlationid"] = correlationId;
		string text = null;
		if (searchResponse.SearchTerms != null)
		{
			resultTableCollection.QueryTerms = searchResponse.SearchTerms.ToArray();
		}
		if (searchResponse.EntitySets != null)
		{
			foreach (EntitySet entitySet in searchResponse.EntitySets)
			{
				if (entitySet.ResultSets == null)
				{
					continue;
				}
				foreach (ResultSet resultSet in entitySet.ResultSets)
				{
					if (text == null && resultSet.QueryId != null)
					{
						text = resultSet.QueryId.Id.ToString();
					}
					resultTableCollection.Add(TransformEntitySet(resultSet, entitySet.Type));
				}
			}
		}
		resultTableCollection.QueryId = text ?? Guid.Empty.ToString();
		return resultTableCollection;
	}

	private ResultTable TransformEntitySet(ResultSet resultSet, EntityType? type)
	{
		if (resultSet == null)
		{
			throw new ArgumentNullException("resultSet");
		}
		string tableType = GetTableType(type);
		DataTable resultTable = CreateTable(resultSet.Results, tableType);
		bool isTotalRowsExact = false;
		int timeZoneID = 0;
		int rowCount = ((resultSet.Results != null) ? resultSet.Results.Count : 0);
		int totalRows = GetTotalRows(resultSet);
		ResultTable resultTable2 = new ResultTable(resultTable, tableType, rowCount, totalRows, isTotalRowsExact, timeZoneID);
		resultTable2.TotalRowsIncludingDuplicates = totalRows;
		resultTable2.QueryId = ((resultSet.QueryId != null) ? resultSet.QueryId.Id.ToString() : Guid.Empty.ToString());
		return resultTable2;
	}

	private int GetTotalRows(ResultSet resultSet)
	{
		if (resultSet.Total.HasValue && resultSet.Total.Value != 0)
		{
			return (int)resultSet.Total.Value;
		}
		if (!KillSwitchControl.SubstrateSearchFixTotalRows && resultSet.MoreResultsAvailable.HasValue && resultSet.MoreResultsAvailable.Value)
		{
			return config.QueryProperties.StartRow + resultSet.Results.Count + 1;
		}
		return 0;
	}

	private string GetTableType(EntityType? type)
	{
		return KnownTableTypes.RelevantResults;
	}

	private DataTable CreateTable(List<Result> results, string tableType)
	{
		if (string.Equals(tableType, KnownTableTypes.RelevantResults, StringComparison.Ordinal))
		{
			return CreateRelevantResults(results);
		}
		return null;
	}

	private DataTable CreateRelevantResults(List<Result> results)
	{
		DataTable table = new DataTable();
		Microsoft.SubstrateSearch.Api.PublicSchema.SearchResult schemaDefiningSearchResult = ((results != null) ? (results.FirstOrDefault() as Microsoft.SubstrateSearch.Api.PublicSchema.SearchResult) : null);
		HashSet<string> unknownTypeColumns = new HashSet<string>();
		InitializeTableSchema(table, schemaDefiningSearchResult, unknownTypeColumns);
		if (results != null)
		{
			foreach (Result result2 in results)
			{
				if (result2 is Microsoft.SubstrateSearch.Api.PublicSchema.SearchResult result)
				{
					PopulateRow(ref table, result, unknownTypeColumns);
				}
			}
		}
		return table;
	}

	private void InitializeTableSchema(DataTable table, Microsoft.SubstrateSearch.Api.PublicSchema.SearchResult schemaDefiningSearchResult, HashSet<string> unknownTypeColumns)
	{
		table.Columns.Add("Rank", typeof(double));
		table.Columns.Add("DocId", typeof(long));
		table.Columns.Add("ReferenceId", typeof(string));
		table.Columns.Add("ItemId", typeof(string));
		if (schemaDefiningSearchResult == null)
		{
			foreach (string requestedProperty in requestedProperties)
			{
				table.Columns.Add(requestedProperty);
				unknownTypeColumns.Add(requestedProperty);
			}
			return;
		}
		foreach (string requestedProperty2 in requestedProperties)
		{
			JProperty val = schemaDefiningSearchResult.Source.Property(SubstrateSearchSchemaHelper.ToOutOfTheBoxCasing(requestedProperty2));
			if (val != null)
			{
				table.Columns.Add(requestedProperty2, val.GetValue().GetType());
				continue;
			}
			table.Columns.Add(requestedProperty2);
			unknownTypeColumns.Add(requestedProperty2);
		}
	}

	private void PopulateRow(ref DataTable table, Microsoft.SubstrateSearch.Api.PublicSchema.SearchResult result, HashSet<string> unknownTypeColumns)
	{
		DataRow row = table.NewRow();
		row["Rank"] = 0;
		row["ReferenceId"] = result.ReferenceId;
		row["ItemId"] = result.Id;
		JProperty val = result.Source.Property("DocId");
		if (val != null)
		{
			row["DocId"] = val.GetValue();
		}
		else
		{
			row["DocId"] = 0;
		}
		foreach (string requestedProperty in requestedProperties)
		{
			JProperty val2 = result.Source.Property(SubstrateSearchSchemaHelper.ToOutOfTheBoxCasing(requestedProperty));
			if (val2 != null)
			{
				object value = val2.GetValue();
				if (unknownTypeColumns.Contains(requestedProperty))
				{
					RetypeTable(ref table, ref row, result.Source, unknownTypeColumns);
				}
				row[requestedProperty] = value;
			}
			else if (string.Equals(requestedProperty, "Path", StringComparison.Ordinal))
			{
				GetPathValue(row, result, requestedProperty, "OriginalPath");
			}
			else if (string.Equals(requestedProperty, "OriginalPath", StringComparison.Ordinal))
			{
				GetPathValue(row, result, requestedProperty, "Path");
			}
		}
		table.Rows.Add(row);
	}

	private void RetypeTable(ref DataTable table, ref DataRow row, JObject source, HashSet<string> unknownTypeProperties)
	{
		DataTable dataTable = table.Clone();
		bool flag = false;
		foreach (string item in new List<string>(unknownTypeProperties))
		{
			JProperty val = source.Property(SubstrateSearchSchemaHelper.ToOutOfTheBoxCasing(item));
			if (val != null)
			{
				Type type = val.GetValue().GetType();
				if (type != typeof(string))
				{
					dataTable.Columns[item].DataType = type;
					flag = true;
				}
				unknownTypeProperties.Remove(item);
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (DataRow row2 in table.Rows)
		{
			dataTable.ImportRow(row2);
		}
		DataRow dataRow = dataTable.NewRow();
		for (int i = 0; i < table.Columns.Count; i++)
		{
			dataRow[i] = row[i];
		}
		row = dataRow;
		table = dataTable;
	}
}
