using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class IndexedSchema : IIndexedSchema
{
	private const string PropertyNameColumn = "EntryName";

	internal const int DefaultQueryTimeout = 15000;

	private static readonly Guid TWSIndexedSchemaQueryTimeoutKillswitch = new Guid("A121F09F-FA54-4729-85BB-EE60E8B703D7");

	private readonly IInternalSearchServiceApplication ssa;

	public IndexedSchema(IInternalSearchServiceApplication ssa)
	{
		this.ssa = ssa;
	}

	public bool ContainsManagedProperty(string name, SearchObjectOwner owner)
	{
		IndexedSchemaQuery query = new IndexedSchemaQuery(name, 1, null, IndexedSchemaQueryThresholdType.None, IndexedSchemaQueryTarget.ManagedProperties);
		IEnumerable<string> source = ExecuteQuery(query, owner);
		return source.Any();
	}

	public IEnumerable<string> QueryManagedProperties(string filterTerm, string lastPropertyName, int count, bool forward, SearchObjectOwner owner)
	{
		string filterTerm2 = (string.IsNullOrEmpty(filterTerm) ? filterTerm : $"*{filterTerm}*");
		IndexedSchemaQuery sortedQuery = GetSortedQuery(IndexedSchemaQueryTarget.ManagedProperties, filterTerm2, lastPropertyName, count, forward);
		return ExecuteQuery(sortedQuery, owner);
	}

	public bool ContainsCrawledProperty(string name, SearchObjectOwner owner)
	{
		IndexedSchemaQuery query = new IndexedSchemaQuery(name, 1, null, IndexedSchemaQueryThresholdType.None, IndexedSchemaQueryTarget.CrawledProperties);
		IEnumerable<string> source = ExecuteQuery(query, owner);
		return source.Any();
	}

	public IEnumerable<string> QueryCrawledProperties(string filterTerm, string lastPropertyName, int count, bool forward, SearchObjectOwner owner)
	{
		IndexedSchemaQuery sortedQuery = GetSortedQuery(IndexedSchemaQueryTarget.CrawledProperties, filterTerm, lastPropertyName, count, forward);
		return ExecuteQuery(sortedQuery, owner);
	}

	private IndexedSchemaQuery GetSortedQuery(IndexedSchemaQueryTarget target, string filterTerm, string lastPropertyName, int count, bool forward)
	{
		return new IndexedSchemaQuery(filterTerm, count, lastPropertyName, forward ? IndexedSchemaQueryThresholdType.After : IndexedSchemaQueryThresholdType.Before, target, forward ? IndexedSchemaSort.Ascending : IndexedSchemaSort.Descending);
	}

	private IEnumerable<string> ExecuteQuery(IndexedSchemaQuery query, SearchObjectOwner owner)
	{
		List<string> list = new List<string>();
		ResultTableCollection resultTableCollection = null;
		KeywordQuery keywordQuery = null;
		try
		{
			keywordQuery = query.ToKeywordQuery(ssa, owner.SPSiteSubscriptionId);
			if (!SPKillSwitch.IsActivated(TWSIndexedSchemaQueryTimeoutKillswitch, "2018-05-08", "TWSIndexedSchemaQueryTimeoutKillswitch"))
			{
				int num = 15000;
				SearchServiceApplication searchServiceApplication = ssa as SearchServiceApplication;
				if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
				{
					searchServiceApplication = SearchServiceApplication.GetApplication(((SPPersistedObject)searchServiceApplication).Id);
					num = searchServiceApplication.IndexedSchemaQueryTimeout;
				}
				if (keywordQuery.Timeout != num)
				{
					ULS.SendTraceTag(37364486u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "IndexedSchema--Query timeout override {0} {1} -> {2}", keywordQuery.Timeout, keywordQuery.WcfTimeout, num);
					keywordQuery.KeywordQueryProperties.MaxTimeout = num;
					keywordQuery.Timeout = num;
					if (num > keywordQuery.WcfTimeout)
					{
						keywordQuery.WcfTimeout = num;
					}
				}
			}
			resultTableCollection = ssa.Execute(keywordQuery.KeywordQueryProperties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6370754u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "IndexedSchema--Query failed with exception: {0} {1}", ex.GetType(), ex.StackTrace);
		}
		finally
		{
			keywordQuery?.Dispose();
		}
		if (resultTableCollection != null)
		{
			ResultTable resultTable = resultTableCollection.Filter("TableType", KnownTableTypes.RefinementResults).FirstOrDefault();
			if (resultTable != null && resultTable.RowCount > 0)
			{
				if (resultTable.ContainsColumn("EntryName"))
				{
					list.AddRange(from DataRow row in resultTable.ResultRows
						select row["EntryName"] as string);
				}
				else
				{
					ULS.SendTraceTag(6370755u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "IndexedSchema--Result of query does not contain column with property names.");
				}
			}
			ULS.SendTraceTag(6370756u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "IndexedSchema--Query retrieved {0} properties from index for tenant {1}.", list.Count, owner.SPSiteSubscriptionId);
		}
		return list;
	}
}
