using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Search.Query;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.SearchAndProcess;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class MOSSSearchProvider : ISearchProvider2, ISearchProvider
{
	private class MOSSSearchPagingEnumerator : ISearchEnumerator, IEnumerator
	{
		private const int DefaultPageSize = 3000;

		private const string SearchPathKey = "Path";

		private const string SearchDocIdKey = "DocId";

		private const string SharePointSearchPagingConstraintKey = "IndexDocId";

		internal const string FailOnParseExceptionPropertyName = "FailOnParseException";

		private const string AppendPagingConstraintFormat = "({0}) AND ({1})";

		private const string PagingConstraintFormat = "({0}>{1})";

		private static readonly string SearchDocIdSortConstraint = '[' + "DocId" + ']';

		private ISearchParameters searchParameters;

		private SPWeb targetWeb;

		private IEnumerator<ResultTable> currentResultTableEnumerator;

		private ResultTable currentResultTable;

		private DataColumn pathColumn;

		private DataColumn docIdColumn;

		private bool customSearch;

		private long lastDocId = -1L;

		private List<DataColumn> customSearchColumns = new List<DataColumn>();

		public bool IsNull
		{
			get
			{
				if (currentResultTableEnumerator == null)
				{
					throw new InvalidOperationException("must call MoveNext() before accessing IsNull property");
				}
				if (currentResultTable == null)
				{
					throw new InvalidOperationException("this enumerator has moved past the end of the collection");
				}
				return currentResultTable.IsDBNull(pathColumn.Ordinal);
			}
		}

		public object Current
		{
			get
			{
				if (currentResultTableEnumerator == null)
				{
					throw new InvalidOperationException("must call MoveNext() before accessing Current property");
				}
				if (currentResultTable == null)
				{
					throw new InvalidOperationException("this enumerator has moved past the end of the collection");
				}
				if (!customSearch)
				{
					return currentResultTable.GetString(pathColumn.Ordinal);
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				foreach (DataColumn customSearchColumn in customSearchColumns)
				{
					dictionary[customSearchColumn.Caption] = GetColumnValue(currentResultTable, customSearchColumn);
				}
				return dictionary;
			}
		}

		internal MOSSSearchPagingEnumerator(ISearchParameters param, SPWeb web)
		{
			this.searchParameters = param;
			targetWeb = web;
			ISearchParameters3 searchParameters = this.searchParameters as ISearchParameters3;
			customSearch = searchParameters != null && searchParameters.SearchProperties != null && searchParameters.SearchProperties.Any();
		}

		public bool MoveNext()
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected O, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected O, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			bool flag = false;
			while (currentResultTable == null || !currentResultTable.Read())
			{
				currentResultTable = null;
				if (currentResultTableEnumerator == null || !currentResultTableEnumerator.MoveNext())
				{
					if (flag)
					{
						return false;
					}
					KeywordQuery val = new KeywordQuery(targetWeb.Site);
					try
					{
						PopulateKeywordQueryfromSearchParameters(val);
						SearchExecutor val2 = new SearchExecutor();
						ResultTableCollection val3 = null;
						TraceSeverity val4 = (TraceSeverity)100;
						if (SPComplianceUtility.IsSearchPerfMeasurementFlightEnabled(targetWeb.Site))
						{
							val4 = (TraceSeverity)50;
						}
						SPMonitoredScope val5 = new SPMonitoredScope("MOSSSearchPagingEnumerator:ExecuteQuery", val4, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
						try
						{
							if (SPContext.Current == null || SPContext.Current.Web == null)
							{
								ULS.SendTraceTag(7136928u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "MOSSSearchProvider using searchExecutor.ExecuteQuery", null);
								val3 = val2.ExecuteQuery((Query)(object)val);
							}
							else
							{
								ULS.SendTraceTag(7136929u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "MOSSSearchProvider using searchExecutor.ExecuteQuery_Client", null);
								val3 = val2.ExecuteQuery_Client((Query)(object)val);
							}
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
						if (val3 == null)
						{
							return false;
						}
						IEnumerable<ResultTable> enumerable = val3.Filter("TableType", KnownTableTypes.RelevantResults);
						if (enumerable == null)
						{
							return false;
						}
						currentResultTableEnumerator = enumerable.GetEnumerator();
						flag = true;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					continue;
				}
				currentResultTable = currentResultTableEnumerator.Current;
				foreach (DataColumn column in currentResultTable.Table.Columns)
				{
					switch (column.Caption)
					{
					case "Path":
						pathColumn = column;
						break;
					case "DocId":
						docIdColumn = column;
						break;
					}
					if (customSearch)
					{
						ISearchParameters3 searchParameters = this.searchParameters as ISearchParameters3;
						if (searchParameters.SearchProperties.Any((string p) => p.Equals(column.Caption, StringComparison.InvariantCultureIgnoreCase)))
						{
							customSearchColumns.Add(column);
						}
					}
				}
			}
			lastDocId = currentResultTable.GetInt64(docIdColumn.Ordinal);
			return true;
		}

		private static object GetColumnValue(ResultTable table, DataColumn column)
		{
			Type dataType = column.DataType;
			int ordinal = column.Ordinal;
			if (dataType == typeof(string))
			{
				return table.GetString(ordinal);
			}
			if (dataType == typeof(bool))
			{
				return table.GetBoolean(ordinal);
			}
			if (dataType == typeof(int))
			{
				return table.GetInt32(ordinal);
			}
			if (dataType == typeof(long))
			{
				return table.GetInt64(ordinal);
			}
			if (dataType == typeof(Guid))
			{
				return table.GetGuid(ordinal);
			}
			if (dataType == typeof(DateTime))
			{
				return table.GetDateTimeUtc(ordinal);
			}
			if (dataType == typeof(double))
			{
				return table.GetDouble(ordinal);
			}
			if (dataType == typeof(float))
			{
				return table.GetFloat(ordinal);
			}
			if (dataType == typeof(decimal))
			{
				return table.GetDecimal(ordinal);
			}
			throw new NotSupportedException("Column Type is not supported: " + dataType);
		}

		public void Reset()
		{
			lastDocId = -1L;
			if (pathColumn != null)
			{
				pathColumn.Dispose();
				pathColumn = null;
			}
			if (docIdColumn != null)
			{
				docIdColumn.Dispose();
				docIdColumn = null;
			}
			if (currentResultTable != null)
			{
				currentResultTable = null;
			}
			if (currentResultTableEnumerator != null)
			{
				currentResultTableEnumerator.Dispose();
				currentResultTableEnumerator = null;
			}
			if (customSearchColumns != null)
			{
				customSearchColumns.ForEach(delegate(DataColumn p)
				{
					p.Dispose();
				});
				customSearchColumns.Clear();
			}
		}

		private void PopulateKeywordQueryfromSearchParameters(KeywordQuery searchQuery)
		{
			if (currentResultTableEnumerator == null)
			{
				((Query)searchQuery).QueryText = this.searchParameters.KeywordQuery;
			}
			else
			{
				string text = string.Format(CultureInfo.InvariantCulture, "({0}>{1})", new object[2] { "IndexDocId", lastDocId });
				if (string.IsNullOrEmpty(this.searchParameters.KeywordQuery))
				{
					((Query)searchQuery).QueryText = text;
				}
				else
				{
					((Query)searchQuery).QueryText = string.Format(CultureInfo.InvariantCulture, "({0}) AND ({1})", new object[2]
					{
						this.searchParameters.KeywordQuery,
						text
					});
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.searchParameters.Scope))
			{
				string[] array = this.searchParameters.Scope.Split(',');
				string[] array2 = array;
				foreach (string value in array2)
				{
					stringBuilder.Append(" scope:\"");
					stringBuilder.Append(value);
					stringBuilder.Append('"');
				}
			}
			if (!string.IsNullOrEmpty(this.searchParameters.ContextualScopeUrl))
			{
				stringBuilder.Append(" site:\"");
				stringBuilder.Append(this.searchParameters.ContextualScopeUrl);
				stringBuilder.Append('"');
			}
			if (this.searchParameters is ISearchParameters2 searchParameters && !string.IsNullOrEmpty(searchParameters.ContextualScopePath))
			{
				stringBuilder.Append(" path:\"");
				stringBuilder.Append(searchParameters.ContextualScopePath);
				stringBuilder.Append('"');
			}
			searchQuery.HiddenConstraints = stringBuilder.ToString();
			((Query)searchQuery).TrimDuplicates = this.searchParameters.TrimDuplicates;
			((Query)searchQuery).EnableStemming = this.searchParameters.EnableStemming;
			((Query)searchQuery).IgnoreAllNoiseQuery = this.searchParameters.NoiseIgnored;
			((Query)searchQuery).QueryProperties.MaxRowLimit = 3000;
			((Query)searchQuery).RowLimit = 3000;
			CultureInfo cultureInfo = null;
			ISearchParameters3 searchParameters2 = this.searchParameters as ISearchParameters3;
			if (searchParameters2 != null)
			{
				if (searchParameters2.PageSize > 0)
				{
					((Query)searchQuery).QueryProperties.MaxRowLimit = searchParameters2.PageSize;
					((Query)searchQuery).RowLimit = searchParameters2.PageSize;
				}
				if (!string.IsNullOrEmpty(searchParameters2.ClientType))
				{
					((Query)searchQuery).ClientType = searchParameters2.ClientType;
				}
				((Query)searchQuery).EnableQueryRules = searchParameters2.EnableQueryRules;
				((Query)searchQuery).Properties["EnableStacking"] = searchParameters2.EnableResultTableStacking;
				if (searchParameters2.LCID.HasValue)
				{
					cultureInfo = new CultureInfo(searchParameters2.LCID.Value);
				}
				if (searchParameters2.FailOnParseException)
				{
					((Query)searchQuery).Properties["FailOnParseException"] = true;
				}
				if (searchParameters2.SourceId.HasValue)
				{
					((Query)searchQuery).SourceId = searchParameters2.SourceId.Value;
				}
			}
			if (cultureInfo == null)
			{
				cultureInfo = new CultureInfo((int)targetWeb.Language);
			}
			((Query)searchQuery).Culture = cultureInfo;
			if (customSearch)
			{
				foreach (string searchProperty in searchParameters2.SearchProperties)
				{
					searchQuery.SelectProperties.Add(searchProperty);
				}
			}
			else
			{
				searchQuery.SelectProperties.Add("Path");
				searchQuery.SelectProperties.Add("DocId");
			}
			searchQuery.SortList.Add(SearchDocIdSortConstraint, (SortDirection)0);
		}
	}

	private class MOSSClientSearchPagingEnumerator : ISearchEnumerator, IEnumerator
	{
		private const int DefaultPageSize = 3000;

		private const string SearchPathKey = "Path";

		private const string SearchDocIdKey = "DocId";

		private const string SharePointSearchPagingConstraintKey = "IndexDocId";

		internal const string FailOnParseExceptionPropertyName = "FailOnParseException";

		private const string AppendPagingConstraintFormat = "({0}) AND ({1})";

		private const string PagingConstraintFormat = "({0}>{1})";

		private static readonly string SearchDocIdSortConstraint = '[' + "DocId" + ']';

		private ISearchParameters searchParameters;

		private ISearchParameters3 param3;

		private SPWeb targetWeb;

		private IEnumerator<ResultTable> currentResultTableEnumerator;

		private IEnumerator<IDictionary<string, object>> currentResultRowsEnumerator;

		private ResultTable currentResultTable;

		private bool customSearch;

		private long lastDocId = -1L;

		private List<string> searchProperties = new List<string>();

		public bool IsNull
		{
			get
			{
				if (currentResultTableEnumerator == null)
				{
					throw new InvalidOperationException("must call MoveNext() before accessing IsNull property");
				}
				if (currentResultTable == null)
				{
					throw new InvalidOperationException("this enumerator has moved past the end of the collection");
				}
				if (currentResultRowsEnumerator == null)
				{
					throw new InvalidOperationException("this enumerator has moved past the end of the collection");
				}
				return currentResultRowsEnumerator.Current == null;
			}
		}

		public object Current
		{
			get
			{
				if (currentResultTableEnumerator == null)
				{
					throw new InvalidOperationException("must call MoveNext() before accessing Current property");
				}
				if (currentResultTable == null)
				{
					throw new InvalidOperationException("this enumerator has moved past the end of the collection");
				}
				if (currentResultRowsEnumerator == null)
				{
					throw new InvalidOperationException("this enumerator has moved past the end of the collection");
				}
				if (!customSearch)
				{
					return currentResultRowsEnumerator.Current["Path"];
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				foreach (string searchProperty in searchProperties)
				{
					if (currentResultRowsEnumerator.Current.ContainsKey(searchProperty))
					{
						dictionary[searchProperty] = currentResultRowsEnumerator.Current[searchProperty];
					}
				}
				return dictionary;
			}
		}

		internal MOSSClientSearchPagingEnumerator(ISearchParameters param, SPWeb web)
		{
			searchParameters = param;
			targetWeb = web;
			param3 = searchParameters as ISearchParameters3;
			customSearch = param3 != null && param3.SearchProperties != null && param3.SearchProperties.Any();
			if (customSearch)
			{
				searchProperties.AddRange(param3.SearchProperties);
			}
		}

		public bool MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Expected O, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected O, but got Unknown
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Expected O, but got Unknown
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			bool flag = false;
			while (currentResultTable == null || !currentResultRowsEnumerator.MoveNext())
			{
				currentResultTable = null;
				if (currentResultTableEnumerator == null || !currentResultTableEnumerator.MoveNext())
				{
					if (flag)
					{
						return false;
					}
					ClientContext appClientContext = Utility.GetAppClientContext(targetWeb.Site);
					try
					{
						if (param3 != null && param3.Credentials != null)
						{
							((ClientRuntimeContext)appClientContext).Credentials = param3.Credentials;
						}
						KeywordQuery val = new KeywordQuery((ClientRuntimeContext)(object)appClientContext);
						PopulateKeywordQueryfromSearchParameters(val);
						ResultTableCollection val2 = null;
						ClientResult<ResultTableCollection> val3 = null;
						SearchExecutor val4 = new SearchExecutor((ClientRuntimeContext)(object)appClientContext);
						try
						{
							TraceSeverity val5 = (TraceSeverity)100;
							if (SPComplianceUtility.IsSearchPerfMeasurementFlightEnabled(targetWeb.Site))
							{
								val5 = (TraceSeverity)50;
							}
							SPMonitoredScope val6 = new SPMonitoredScope("MOSSClientSearchPagingEnumerator:ExecuteQuery", val5, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
							try
							{
								val3 = val4.ExecuteQuery((Query)(object)val);
								((ClientRuntimeContext)appClientContext).Load<KeywordQuery>(val, new Expression<Func<KeywordQuery, object>>[0]);
								((ClientRuntimeContext)appClientContext).ExecuteQuery();
								val2 = val3.Value;
							}
							finally
							{
								((IDisposable)val6)?.Dispose();
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(24416672u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Fail to execute query {0} . Exception {1}", ((Query)val).QueryText, ex.ToString());
						}
						finally
						{
							ULS.SendTraceTag(24962241u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Executed search with server correlation Id: {0}", ((ClientRuntimeContext)appClientContext).TraceCorrelationId);
						}
						if (val2 == null)
						{
							return false;
						}
						IEnumerable<ResultTable> enumerable = ((IEnumerable<ResultTable>)val2).Where((ResultTable resultTable) => resultTable.TableType == KnownTableTypes.RelevantResults);
						if (enumerable == null)
						{
							return false;
						}
						currentResultTableEnumerator = enumerable.GetEnumerator();
						flag = true;
					}
					finally
					{
						((IDisposable)appClientContext)?.Dispose();
					}
				}
				else
				{
					currentResultTable = currentResultTableEnumerator.Current;
					currentResultRowsEnumerator = currentResultTable.ResultRows.GetEnumerator();
				}
			}
			lastDocId = Convert.ToInt64(currentResultRowsEnumerator.Current["DocId"]);
			return true;
		}

		public void Reset()
		{
			lastDocId = -1L;
			if (currentResultTable != null)
			{
				currentResultTable = null;
			}
			if (currentResultTableEnumerator != null)
			{
				currentResultTableEnumerator.Dispose();
				currentResultTableEnumerator = null;
			}
		}

		private void PopulateKeywordQueryfromSearchParameters(KeywordQuery searchQuery)
		{
			if (currentResultTableEnumerator == null)
			{
				((Query)searchQuery).QueryText = this.searchParameters.KeywordQuery;
			}
			else
			{
				string text = string.Format(CultureInfo.InvariantCulture, "({0}>{1})", new object[2] { "IndexDocId", lastDocId });
				if (string.IsNullOrEmpty(this.searchParameters.KeywordQuery))
				{
					((Query)searchQuery).QueryText = text;
				}
				else
				{
					((Query)searchQuery).QueryText = string.Format(CultureInfo.InvariantCulture, "({0}) AND ({1})", new object[2]
					{
						this.searchParameters.KeywordQuery,
						text
					});
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.searchParameters.Scope))
			{
				string[] array = this.searchParameters.Scope.Split(',');
				string[] array2 = array;
				foreach (string value in array2)
				{
					stringBuilder.Append(" scope:\"");
					stringBuilder.Append(value);
					stringBuilder.Append('"');
				}
			}
			if (!string.IsNullOrEmpty(this.searchParameters.ContextualScopeUrl))
			{
				stringBuilder.Append(" site:\"");
				stringBuilder.Append(this.searchParameters.ContextualScopeUrl);
				stringBuilder.Append('"');
			}
			if (this.searchParameters is ISearchParameters2 searchParameters && !string.IsNullOrEmpty(searchParameters.ContextualScopePath))
			{
				stringBuilder.Append(" path:\"");
				stringBuilder.Append(searchParameters.ContextualScopePath);
				stringBuilder.Append('"');
			}
			searchQuery.HiddenConstraints = stringBuilder.ToString();
			((Query)searchQuery).TrimDuplicates = this.searchParameters.TrimDuplicates;
			((Query)searchQuery).EnableStemming = this.searchParameters.EnableStemming;
			((Query)searchQuery).RowLimit = 3000;
			int num = int.MinValue;
			ISearchParameters3 searchParameters2 = this.searchParameters as ISearchParameters3;
			if (searchParameters2 != null)
			{
				if (searchParameters2.PageSize > 0)
				{
					((Query)searchQuery).RowLimit = searchParameters2.PageSize;
				}
				if (!string.IsNullOrEmpty(searchParameters2.ClientType))
				{
					((Query)searchQuery).ClientType = searchParameters2.ClientType;
				}
				((Query)searchQuery).EnableQueryRules = searchParameters2.EnableQueryRules;
				if (searchParameters2.LCID.HasValue)
				{
					num = searchParameters2.LCID.Value;
				}
				if (searchParameters2.FailOnParseException)
				{
					searchQuery.Properties["FailOnParseException"] = true;
				}
				if (searchParameters2.SourceId.HasValue)
				{
					((Query)searchQuery).SourceId = searchParameters2.SourceId.Value;
				}
			}
			if (num == int.MinValue)
			{
				num = (int)targetWeb.Language;
			}
			((Query)searchQuery).Culture = num;
			if (customSearch)
			{
				foreach (string searchProperty in searchParameters2.SearchProperties)
				{
					searchQuery.SelectProperties.Add(searchProperty);
				}
			}
			else
			{
				searchQuery.SelectProperties.Add("Path");
				searchQuery.SelectProperties.Add("DocId");
			}
			searchQuery.SortList.Add(SearchDocIdSortConstraint, (SortDirection)0);
		}
	}

	public ISearchEnumerator PerformSearch(ISearchParameters param, SPWeb web)
	{
		if (param == null)
		{
			throw new ArgumentNullException("param");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (SPComplianceUtility.IsAppAuthSearchFlightEnabled(web.Site))
		{
			return new MOSSClientSearchPagingEnumerator(param, web);
		}
		return new MOSSSearchPagingEnumerator(param, web);
	}

	public string GetSearchPageUrl(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string text = "/_layouts/OSSSearchResults.aspx";
		return SPUrlUtility.CombineUrl(web.Url, text);
	}

	public DataTable GetCrawledUrls(SPSite site, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime)
	{
		SearchServiceApplicationProxy searchApplicationProxy = CommonUtility.GetSearchApplicationProxy(site);
		return searchApplicationProxy.GetCrawledUrls((Guid?)null, getCountOnly, maxRows, queryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime);
	}
}
