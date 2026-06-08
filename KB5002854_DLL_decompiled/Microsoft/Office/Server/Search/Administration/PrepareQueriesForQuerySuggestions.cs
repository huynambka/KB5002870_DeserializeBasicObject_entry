using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Hashing;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PrepareQueriesForQuerySuggestions
{
	public enum ImportType : short
	{
		None,
		PopularQueries,
		PeopleNames
	}

	private const int MaxQueryTokenLength = 200;

	private const int MaxQueryLength = 1024;

	private const int MaxUserNameLength = 256;

	private const int MaxUrlLength = 1024;

	private const int MaxTitleLength = 1500;

	internal const string PersonalQueriesFilter = "ClickedUrlTitle IS NOT NULL";

	private CrcComputation _crc;

	private static string Truncate(string value, int length)
	{
		if (value == null)
		{
			return null;
		}
		if (value.Length <= length)
		{
			return value;
		}
		return value.Substring(0, length);
	}

	public PrepareQueriesForQuerySuggestions()
	{
		_crc = Ranking.CrcInit.Crc;
	}

	public void PrepareQueries(SearchServiceApplication searchApp)
	{
		if (PreProcessQueries(searchApp))
		{
			PrepareLocalQueries(searchApp);
			PostProcessQueries(searchApp);
		}
	}

	public static bool PreProcessQueries(SearchServiceApplication searchApp)
	{
		ULS.SendTraceTag(1684682869u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: PreProcessQueries for SearchApp {0}.", searchApp.ApplicationName);
		if (!searchApp.QuerySuggestionsEnabled)
		{
			ULS.SendTraceTag(1684682870u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: Query Suggestions are disabled on {0}.", searchApp.ApplicationName);
			return false;
		}
		ClearLocalQueriesSession(searchApp);
		return true;
	}

	public void PostProcessQueries(SearchServiceApplication searchApp)
	{
		ULS.SendTraceTag(1955803u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: Start PostProcessQueries on SearchApp {0}.", searchApp.ApplicationName);
		try
		{
			ProcessPopularQueries(searchApp);
			if (searchApp.PersonalQuerySuggestionsEnabled)
			{
				GetPersonalQueries(searchApp);
			}
		}
		finally
		{
			TruncateQuerySuggestionsImmediacy(searchApp);
		}
		ULS.SendTraceTag(1955804u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: End PostProcessQueries on SearchApp {0}.", searchApp.ApplicationName);
	}

	public void PrepareLocalQueries(SearchServiceApplication searchApp)
	{
		SqlSession sessionAdmin;
		if (SearchAdminUtils.IsSpo())
		{
			ULS.SendTraceTag(1955805u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: Start PrepareLocalQueries on SearchApp {0}. Using Search Settings DB", searchApp.ApplicationName);
			sessionAdmin = searchApp.SearchSettingsStoreSqlSession;
		}
		else
		{
			ULS.SendTraceTag(17338515u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: Start PrepareLocalQueries on SearchApp {0}. Using Search Admin DB", searchApp.ApplicationName);
			sessionAdmin = searchApp.SearchAdminDatabase.SqlSession;
		}
		AddLocalPopularQueries(sessionAdmin, searchApp);
		ULS.SendTraceTag(1955806u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: End PrepareLocalQueries on SearchApp {0}.", searchApp.ApplicationName);
	}

	private static void UpdateTenantPopularQueriesBloomFilter(SearchServiceApplication searchApp, Guid tenantId, BloomFilter<int> filter)
	{
		int n = filter.N;
		int num = ((n > 0) ? ((int)Math.Ceiling(Math.Log(10 * n, 2.0))) : 0);
		int num2 = 1 << num;
		if (filter.M > num2)
		{
			filter.Shrink(num2);
		}
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		ULS.SendTraceTag(2487810u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: Updating popular queries bloom filter for tenant {0}, {1} bits size, holding {2} queries, {3} false positive probability on SearchApp {4}.", tenantId, filter.M, filter.N, filter.FalsePositiveProbability(), searchApp.ApplicationName);
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpdateTenantPopularQueriesBloomFilter");
		sqlCommand.CommandTimeout = 86400;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@TenantId", SqlDbType.UniqueIdentifier)).Value = tenantId;
		sqlCommand.Parameters.Add(new SqlParameter("@PopularQueries", SqlDbType.VarBinary, -1)).Value = filter.ToBlob();
		searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
	}

	public void UpdatePopularQueryBloomFilters(SearchServiceApplication searchApp)
	{
		ULS.SendTraceTag(2487811u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: Start UpdatePopularQueryBloomFilters on SearchApp {0}.", searchApp.ApplicationName);
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetPopularQueryCRCs"))
		{
			sqlCommand.CommandTimeout = 86400;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using SqlDataReader sqlDataReader = searchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
			BloomFilter<int> val = null;
			Guid guid = Guid.NewGuid();
			while (sqlDataReader.Read())
			{
				Guid guid2 = sqlDataReader.GetGuid(0);
				int @int = sqlDataReader.GetInt32(1);
				if (guid2 != guid)
				{
					if (val != null)
					{
						UpdateTenantPopularQueriesBloomFilter(searchApp, guid, val);
					}
					guid = guid2;
					val = new BloomFilter<int>(33554432, 6);
				}
				val.Add(@int);
			}
			if (val != null)
			{
				UpdateTenantPopularQueriesBloomFilter(searchApp, guid, val);
			}
		}
		using (SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_CleanupPopularQueriesBloomFilters"))
		{
			sqlCommand2.CommandTimeout = 86400;
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand2);
		}
		ULS.SendTraceTag(2487812u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: End UpdatePopularQueryBloomFilters on SearchApp {0}.", searchApp.ApplicationName);
	}

	public int ImportPopularQueries(SearchServiceApplication searchApp, Guid tenantId, Guid siteId, Guid webId, Guid sourceId, List<PopularQuery> queries, int ownerQueryVolume)
	{
		ULS.SendTraceTag(1955807u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: Start ImportPopularQueries on SearchApp {0}.", searchApp.ApplicationName);
		if (!searchApp.QuerySuggestionsEnabled)
		{
			ULS.SendTraceTag(1955808u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: Skiping ImportPopularQueries on SearchApp {0} because query suggesion is not enabled.", searchApp.ApplicationName);
			return -1;
		}
		if (queries != null)
		{
			ULS.SendTraceTag(1955809u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: ImportPopularQueries. Importing {0} entries.", queries.Count);
		}
		else
		{
			ULS.SendTraceTag(1955810u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: ImportPopularQueries. Completing importing.");
		}
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		if (ownerQueryVolume == 0)
		{
			ULS.SendTraceTag(2484362u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: ImportPopularQueries. Clearing previously imported queries.");
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_ClearImportedQueriesSession");
			sqlCommand.CommandTimeout = 100;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@importType", SqlDbType.SmallInt)).Value = (short)1;
			sqlCommand.Parameters.Add(new SqlParameter("@tenantId", SqlDbType.UniqueIdentifier)).Value = tenantId;
			sqlCommand.Parameters.Add(new SqlParameter("@siteId", SqlDbType.UniqueIdentifier)).Value = siteId;
			sqlCommand.Parameters.Add(new SqlParameter("@webId", SqlDbType.UniqueIdentifier)).Value = webId;
			sqlCommand.Parameters.Add(new SqlParameter("@sourceId", SqlDbType.UniqueIdentifier)).Value = sourceId;
			searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
		}
		using DataTable dataTable = CreateQueriesTable();
		using DataTable dataTable2 = CreateQueriesOwnerTable();
		if (queries != null)
		{
			ULS.SendTraceTag(2484363u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: ImportPopularQueries. Initialize word breaker context.");
			using (WordBreakerContext wbContext = WordBreakerService.Instance.CreateWordBreakerContext())
			{
				ULS.SendTraceTag(2484364u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: ImportPopularQueries. Processing import queries.");
				foreach (PopularQuery query in queries)
				{
					int queryCount = query.QueryCount;
					int clickCount = query.ClickCount;
					AddQuery(wbContext, searchSettingsStoreSqlSession, dataTable, query.LCID, tenantId, siteId, webId, sourceId, query.QueryText, queryCount, clickCount, 1, fAlwaysSuggest: false);
					ownerQueryVolume += queryCount;
				}
			}
			ULS.SendTraceTag(2484365u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: ImportPopularQueries. Flushing {0} rows.", dataTable.Rows.Count);
			FlushRows(searchSettingsStoreSqlSession, dataTable, "MSSQLogSessionSearchCounts", 90);
			ULS.SendTraceTag(2484366u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: ImportPopularQueries. Import completed.");
		}
		else
		{
			ULS.SendTraceTag(2484367u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: ImportPopularQueries. Adding owner.");
			AddOwner(searchSettingsStoreSqlSession, dataTable2, tenantId, siteId, webId, sourceId, ownerQueryVolume, 1);
			ULS.SendTraceTag(2484368u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: ImportPopularQueries. Adding flushing owner.");
			FlushRows(searchSettingsStoreSqlSession, dataTable2, "MSSQLogSessionOwners", 90);
		}
		ULS.SendTraceTag(1955811u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: End ImportPopularQueries.");
		return ownerQueryVolume;
	}

	internal int ImportPeopleNamesForQuerySuggestions(SearchServiceApplication searchApp, Guid tenantId, Guid siteId, Guid webId, Guid sourceId, int lcid, List<string> peopleNames, out DateTime completionTime)
	{
		completionTime = DateTime.MinValue;
		ULS.SendTraceTag(2229825u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "ImportPeopleNamesForQuerySuggestions: Start importing people names for SearchApp: {0} hosting tenant: {1} .", searchApp.ApplicationName, tenantId);
		if (!searchApp.QuerySuggestionsEnabled)
		{
			ULS.SendTraceTag(2229826u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ImportPeopleNamesForQuerySuggestions: Skipping ImportPeopleNames on SearchApp {0} because query suggestions is not enabled.", searchApp.ApplicationName);
			return -1;
		}
		if (peopleNames == null)
		{
			ULS.SendTraceTag(2229827u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ImportPeopleNamesForQuerySuggestions: No names to import for SearchApp {0} hosting tenant: {1}. Returning.", searchApp.ApplicationName, tenantId);
			return -1;
		}
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_ClearImportedQueriesSession"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@importType", SqlDbType.SmallInt)).Value = (short)2;
			sqlCommand.Parameters.Add(new SqlParameter("@tenantId", SqlDbType.UniqueIdentifier)).Value = tenantId;
			sqlCommand.Parameters.Add(new SqlParameter("@siteId", SqlDbType.UniqueIdentifier)).Value = siteId;
			sqlCommand.Parameters.Add(new SqlParameter("@webId", SqlDbType.UniqueIdentifier)).Value = webId;
			sqlCommand.Parameters.Add(new SqlParameter("@sourceId", SqlDbType.UniqueIdentifier)).Value = sourceId;
			sqlCommand.CommandTimeout = 30;
			searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
		}
		int num = 0;
		if (peopleNames.Count > 0)
		{
			using DataTable dataTable = CreateQueriesTable();
			using DataTable dataTable2 = CreateQueriesOwnerTable();
			using WordBreakerContext wbContext = WordBreakerService.Instance.CreateWordBreakerContext();
			while (num + 10000 < peopleNames.Count)
			{
				List<string> range = peopleNames.GetRange(num, 10000);
				if (range != null)
				{
					foreach (string item in range)
					{
						AddQuery(wbContext, searchSettingsStoreSqlSession, dataTable, lcid, tenantId, siteId, webId, sourceId, item, 0, 0, 2, fAlwaysSuggest: true);
						num++;
					}
				}
				FlushRows(searchSettingsStoreSqlSession, dataTable, "MSSQLogSessionSearchCounts");
			}
			if (num < peopleNames.Count)
			{
				List<string> range2 = peopleNames.GetRange(num, peopleNames.Count - num);
				if (range2 != null)
				{
					foreach (string item2 in range2)
					{
						AddQuery(wbContext, searchSettingsStoreSqlSession, dataTable, lcid, tenantId, siteId, webId, sourceId, item2, 0, 0, 2, fAlwaysSuggest: true);
						num++;
					}
				}
			}
			FlushRows(searchSettingsStoreSqlSession, dataTable, "MSSQLogSessionSearchCounts");
			AddOwner(searchSettingsStoreSqlSession, dataTable2, tenantId, siteId, webId, sourceId, 0, 2);
			FlushRows(searchSettingsStoreSqlSession, dataTable2, "MSSQLogSessionOwners");
		}
		completionTime = PeopleNamesImportManager.GetCurrentLocalTimeUtc;
		ULS.SendTraceTag(2229828u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "ImportPeopleNamesForQuerySuggestions: Completed importing people names for SearchApp: {0} hosting tenant: {1}. Input Record Count: {2} Imported Record Count: {3} records. Completion-Time: {4}.", searchApp.ApplicationName, tenantId, peopleNames.Count, num, completionTime);
		return num;
	}

	private bool AddQuery(WordBreakerContext wbContext, SqlSession session, DataTable queries, int lcid, Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string strQueryString, int iQueryCount, int iClickVolume, short importType, bool fAlwaysSuggest)
	{
		bool result = false;
		ULS.SendTraceTag(1684682873u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: GetPopularQueries: adding Query string.");
		strQueryString = Truncate(strQueryString, 1024);
		PhraseToTokenTree phraseToTokenTree = new PhraseToTokenTree(wbContext, null, lcid, strQueryString, fStemming: false, StemmerType.Standard);
		TokenDictionary tokens = new TokenDictionary();
		phraseToTokenTree.ForEachNode(fIncludeInflections: true, delegate(TokenTreeNode token)
		{
			tokens.AddToken(token);
			return PhraseToTokenTree.TraversalContinuation.ContinueAll;
		});
		foreach (string tokenKey in tokens.TokenKeys)
		{
			DataRow dataRow = queries.NewRow();
			string text = Truncate(tokenKey, 200);
			dataRow[0] = iQueryCount;
			dataRow[1] = iClickVolume;
			dataRow[2] = tokens.Count;
			dataRow[3] = text;
			dataRow[4] = QueryLogUtility.GetHash(_crc, text, lcid);
			dataRow[5] = strQueryString;
			dataRow[6] = QueryLogUtility.GetHash(_crc, strQueryString, lcid);
			dataRow[7] = true;
			dataRow[8] = true;
			dataRow[9] = lcid;
			dataRow[10] = tenantId;
			dataRow[11] = siteId;
			dataRow[12] = webId;
			dataRow[13] = sourceId;
			dataRow[14] = importType;
			dataRow[15] = fAlwaysSuggest;
			queries.Rows.Add(dataRow);
			result = true;
			if (queries.Rows.Count > 10000)
			{
				FlushRows(session, queries, "MSSQLogSessionSearchCounts");
			}
		}
		return result;
	}

	private static void AddOwner(SqlSession session, DataTable owners, Guid tenantId, Guid siteId, Guid webId, Guid sourceId, int iVolume, short importType = 0)
	{
		DataRow dataRow = owners.NewRow();
		dataRow[0] = true;
		dataRow[1] = tenantId;
		dataRow[2] = siteId;
		dataRow[3] = webId;
		dataRow[4] = sourceId;
		dataRow[5] = iVolume;
		dataRow[6] = importType;
		owners.Rows.Add(dataRow);
		if (owners.Rows.Count > 10000)
		{
			FlushRows(session, owners, "MSSQLogSessionOwners");
		}
	}

	private void AddPropValueStats(SqlSession session, DataTable propertyStats, string strQueryString, Guid tenantId, Guid siteId, Guid webId, Guid sourceId, int resultType, float volume, int lcid)
	{
		DataRow dataRow = propertyStats.NewRow();
		strQueryString = Truncate(strQueryString, 1024);
		dataRow[0] = strQueryString;
		dataRow[1] = QueryLogUtility.GetHash(_crc, strQueryString, lcid);
		dataRow[2] = tenantId;
		dataRow[3] = siteId;
		dataRow[4] = webId;
		dataRow[5] = sourceId;
		dataRow[6] = true;
		dataRow[7] = resultType;
		dataRow[8] = volume;
		propertyStats.Rows.Add(dataRow);
		if (propertyStats.Rows.Count > 10000)
		{
			FlushRows(session, propertyStats, "MSSQLogSessionPropertyStats");
		}
	}

	private void AddPropertyStats(SqlSession session, DataTable propertyStats, string strQueryString, Guid tenantId, Guid siteId, Guid webId, Guid sourceId, Dictionary<int, NGenWrapper<float>> resultTypeFrequency, int lcid)
	{
		foreach (KeyValuePair<int, NGenWrapper<float>> item in resultTypeFrequency)
		{
			AddPropValueStats(session, propertyStats, strQueryString, tenantId, siteId, webId, sourceId, item.Key, item.Value, lcid);
		}
	}

	internal static void ClearLocalQueriesSession(SearchServiceApplication searchApp)
	{
		ULS.SendTraceTag(1955840u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: Start ClearLocalQueriesSession on SearchApp {0}.", searchApp.ApplicationName);
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		using (SqlCommand sqlCommand = new SqlCommand("DELETE FROM MSSQLogSessionSearchCounts WHERE ImportType = 0"))
		{
			sqlCommand.CommandTimeout = 86400;
			searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
		}
		using (SqlCommand sqlCommand2 = new SqlCommand("TRUNCATE TABLE MSSQLogSessionPropertyStats"))
		{
			sqlCommand2.CommandTimeout = 86400;
			searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand2);
		}
		using (SqlCommand sqlCommand3 = new SqlCommand("DELETE FROM MSSQLogSessionOwners WHERE ImportType = 0"))
		{
			sqlCommand3.CommandTimeout = 86400;
			searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand3);
		}
		ULS.SendTraceTag(1955841u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: End ClearLocalQueriesSession on SearchApp {0}.", searchApp.ApplicationName);
	}

	internal static void ProcessPopularQueries(SearchServiceApplication searchApp)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		ULS.SendTraceTag(1955842u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: Start ProcessPopularQueries on SearchApp {0}. Time started in UTC was {1}", searchApp.ApplicationName, DateTime.UtcNow);
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		if (IsMaxDopFlighted())
		{
			ULS.SendTraceTag(7893468u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Using flighted version of FlushQueries");
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_FlushQueriesWithMaxDop");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandTimeout = 86400;
			searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
		}
		else
		{
			ULS.SendTraceTag(7893469u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Using non flighted version of FlushQueries");
			using SqlCommand sqlCommand2 = new SqlCommand("EXEC proc_MSS_FlushQueries");
			sqlCommand2.CommandTimeout = 86400;
			searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand2);
		}
		double totalSeconds = stopwatch.Elapsed.TotalSeconds;
		ULS.SendTraceTag(1955843u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: End ProcessPopularQueries on SearchApp {0}. End time in UTC was {1}. Used {2} seconds according to timer.", searchApp.ApplicationName, DateTime.UtcNow, totalSeconds);
	}

	private static DataTable CreateQueriesTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("QueryCount", typeof(int));
		dataTable.Columns.Add("ClickCount", typeof(int));
		dataTable.Columns.Add("TermCount", typeof(int));
		dataTable.Columns.Add("QueryTerm", typeof(string));
		dataTable.Columns.Add("QueryTermHash", typeof(int));
		dataTable.Columns.Add("QueryString", typeof(string));
		dataTable.Columns.Add("QueryStringHash", typeof(int));
		dataTable.Columns.Add("IsNew", typeof(bool));
		dataTable.Columns.Add("IsNewQuery", typeof(bool));
		dataTable.Columns.Add("LCID", typeof(int));
		dataTable.Columns.Add("TenantId", typeof(Guid));
		dataTable.Columns.Add("SiteId", typeof(Guid));
		dataTable.Columns.Add("WebId", typeof(Guid));
		dataTable.Columns.Add("SourceId", typeof(Guid));
		dataTable.Columns.Add("ImportType", typeof(short));
		dataTable.Columns.Add("AlwaysSuggest", typeof(bool));
		return dataTable;
	}

	private static DataTable CreateQueriesPropertyTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("QueryString", typeof(string));
		dataTable.Columns.Add("QueryStringHash", typeof(int));
		dataTable.Columns.Add("TenantId", typeof(Guid));
		dataTable.Columns.Add("SiteId", typeof(Guid));
		dataTable.Columns.Add("WebId", typeof(Guid));
		dataTable.Columns.Add("SourceId", typeof(Guid));
		dataTable.Columns.Add("IsNewProperty", typeof(bool));
		dataTable.Columns.Add("Value", typeof(int));
		dataTable.Columns.Add("ClickCount", typeof(float));
		return dataTable;
	}

	private static DataTable CreateQueriesOwnerTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("IsNewOwner", typeof(bool));
		dataTable.Columns.Add("TenantId", typeof(Guid));
		dataTable.Columns.Add("SiteId", typeof(Guid));
		dataTable.Columns.Add("WebId", typeof(Guid));
		dataTable.Columns.Add("SourceId", typeof(Guid));
		dataTable.Columns.Add("QueryVolume", typeof(int));
		dataTable.Columns.Add("ImportType", typeof(short));
		return dataTable;
	}

	private static bool IsMaxDopFlighted()
	{
		return VariantConfiguration.IsFeatureEnabled((ExpFeatureId)740758879);
	}

	private void AddLocalPopularQueries(SqlSession sessionAdmin, SearchServiceApplication searchApp)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		ULS.SendTraceTag(7893470u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "AddLocalPopularQueries: Start AddLocalPopularQueries on SearchApp {0}. Time started was in UTC was {1}.", searchApp.ApplicationName, DateTime.UtcNow);
		using (DataTable cached_queries_table = CreateQueriesTable())
		{
			using DataTable cached_click_property_stats = CreateQueriesPropertyTable();
			using DataTable cached_owner_query_stats = CreateQueriesOwnerTable();
			using WordBreakerContext wbContext = WordBreakerService.Instance.CreateWordBreakerContext();
			List<SqlSession> list = new List<SqlSession>();
			SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
			foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
			{
				list.Add(item.Database.SqlSession);
			}
			list.Add(sessionAdmin);
			bool flag = IsMaxDopFlighted();
			foreach (SqlSession item2 in list)
			{
				if (flag)
				{
					ULS.SendTraceTag(7893471u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Using flighted version of AddLocalPopularQueries");
					using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetPopularQueriesWithMaxDop");
					sqlCommand.CommandTimeout = 86400;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(new SqlParameter("@QueryFrequencyThreshold", SqlDbType.Int)).Value = searchApp.HeadQueryFrequencyThreshold;
					PopularQueriesInner(item2, sqlCommand, searchSettingsStoreSqlSession, cached_owner_query_stats, wbContext, cached_queries_table, cached_click_property_stats);
				}
				else
				{
					ULS.SendTraceTag(7893472u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Using non flighted version of AddLocalPopularQueries");
					using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_GetPopularQueries");
					sqlCommand2.CommandTimeout = 86400;
					sqlCommand2.CommandType = CommandType.StoredProcedure;
					sqlCommand2.Parameters.Add(new SqlParameter("@QueryFrequencyThreshold", SqlDbType.Int)).Value = searchApp.HeadQueryFrequencyThreshold;
					PopularQueriesInner(item2, sqlCommand2, searchSettingsStoreSqlSession, cached_owner_query_stats, wbContext, cached_queries_table, cached_click_property_stats);
				}
			}
		}
		double totalSeconds = stopwatch.Elapsed.TotalSeconds;
		ULS.SendTraceTag(7893473u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "AddLocalPopularQueries: End AddLocalPopularQueries on SearchApp {0}. Time ended in UTC was {1}. Used {2} seconds according to timer", searchApp.ApplicationName, DateTime.UtcNow, totalSeconds);
	}

	private void PopularQueriesInner(SqlSession session, SqlCommand getQueries, SqlSession searchSettingsSqlSession, DataTable cached_owner_query_stats, WordBreakerContext wbContext, DataTable cached_queries_table, DataTable cached_click_property_stats)
	{
		using SqlDataReader sqlDataReader = session.ExecuteReader(getQueries);
		string text = string.Empty;
		Guid guid = Guid.Empty;
		Guid guid2 = Guid.Empty;
		Guid guid3 = Guid.Empty;
		Guid guid4 = Guid.Empty;
		bool flag = false;
		bool flag2 = false;
		int lcid = 0;
		int iQueryCount = 0;
		int num = 0;
		int num2 = 0;
		bool fAlwaysSuggest = false;
		Dictionary<int, NGenWrapper<float>> dictionary = new Dictionary<int, NGenWrapper<float>>();
		while (sqlDataReader.Read())
		{
			int num3 = (int)sqlDataReader[0];
			int num4 = (int)sqlDataReader[1];
			string text2 = (string)sqlDataReader[2];
			int num5 = (int)sqlDataReader[3];
			Guid guid5 = (Guid)sqlDataReader[4];
			Guid guid6 = (Guid)sqlDataReader[5];
			Guid guid7 = (Guid)sqlDataReader[6];
			Guid guid8 = (Guid)sqlDataReader[7];
			byte[] buffer = (byte[])sqlDataReader[8];
			bool flag3 = (bool)sqlDataReader[9];
			bool flag4 = false;
			if (!flag || guid5 != guid || guid6 != guid2 || guid7 != guid3 || guid8 != guid4)
			{
				if (flag)
				{
					AddOwner(searchSettingsSqlSession, cached_owner_query_stats, guid, guid2, guid3, guid4, num, 0);
				}
				num = 0;
				flag4 = true;
			}
			if (flag4 || (text != text2 && text.Length > 0))
			{
				if (flag2 && AddQuery(wbContext, searchSettingsSqlSession, cached_queries_table, lcid, guid, guid2, guid3, guid4, text, iQueryCount, num2, 0, fAlwaysSuggest))
				{
					AddPropertyStats(searchSettingsSqlSession, cached_click_property_stats, text, guid, guid2, guid3, guid4, dictionary, lcid);
				}
				guid = guid5;
				guid2 = guid6;
				guid3 = guid7;
				guid4 = guid8;
				flag = true;
				text = text2;
				lcid = num5;
				iQueryCount = num3;
				num2 = 0;
				flag2 = true;
				fAlwaysSuggest = flag3;
				num += num3;
				dictionary.Clear();
			}
			num2 += num4;
			using MemoryStream memoryStream = new MemoryStream(buffer);
			using BinaryReader binaryReader = new BinaryReader(memoryStream);
			long num6 = memoryStream.Length / 4;
			for (int i = 0; i < num6; i++)
			{
				int key = binaryReader.ReadInt32();
				NGenWrapper<float> value = 0f;
				dictionary.TryGetValue(key, out value);
				value = (float)value + (float)num4 / (float)num6;
				dictionary[key] = value;
			}
		}
		if (flag)
		{
			AddOwner(searchSettingsSqlSession, cached_owner_query_stats, guid, guid2, guid3, guid4, num, 0);
		}
		if (flag2 && AddQuery(wbContext, searchSettingsSqlSession, cached_queries_table, lcid, guid, guid2, guid3, guid4, text, iQueryCount, num2, 0, fAlwaysSuggest))
		{
			AddPropertyStats(searchSettingsSqlSession, cached_click_property_stats, text, guid, guid2, guid3, guid4, dictionary, lcid);
		}
		FlushRows(searchSettingsSqlSession, cached_queries_table, "MSSQLogSessionSearchCounts");
		FlushRows(searchSettingsSqlSession, cached_click_property_stats, "MSSQLogSessionPropertyStats");
		FlushRows(searchSettingsSqlSession, cached_owner_query_stats, "MSSQLogSessionOwners");
	}

	private void GetPersonalQueries(SearchServiceApplication searchApp)
	{
		ULS.SendTraceTag(21352973u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: Start GetPersonalQueries on SearchApp {0}.", searchApp.ApplicationName);
		try
		{
			SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
			QueryLogSettings queryLogSettings = new QueryLogSettings(searchApp);
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("UserName", typeof(string));
			dataTable.Columns.Add("QueryCount", typeof(int));
			dataTable.Columns.Add("TermCount", typeof(int));
			dataTable.Columns.Add("QueryTerm", typeof(string));
			dataTable.Columns.Add("QueryTermHash", typeof(int));
			dataTable.Columns.Add("IsBestBet", typeof(bool));
			dataTable.Columns.Add("IsNew", typeof(bool));
			dataTable.Columns.Add("IsNewResult", typeof(bool));
			dataTable.Columns.Add("IsNewQuery", typeof(bool));
			dataTable.Columns.Add("IsNewOwner", typeof(bool));
			dataTable.Columns.Add("IsNewUrl", typeof(bool));
			dataTable.Columns.Add("QueryString", typeof(string));
			dataTable.Columns.Add("QueryStringHash", typeof(int));
			dataTable.Columns.Add("TenantId", typeof(Guid));
			dataTable.Columns.Add("SiteId", typeof(Guid));
			dataTable.Columns.Add("WebId", typeof(Guid));
			dataTable.Columns.Add("SourceId", typeof(Guid));
			dataTable.Columns.Add("ClickedUrl", typeof(string));
			dataTable.Columns.Add("ClickedUrlHash", typeof(int));
			dataTable.Columns.Add("SearchTime", typeof(DateTime));
			dataTable.Columns.Add("ClickedUrlTitle", typeof(string));
			dataTable.Columns.Add("ClickedUrlTitleHash", typeof(int));
			SqlBulkCopyColumnMapping[] array = new SqlBulkCopyColumnMapping[dataTable.Columns.Count];
			int num = 0;
			foreach (DataColumn column in dataTable.Columns)
			{
				array[num++] = new SqlBulkCopyColumnMapping(column.ColumnName, column.ColumnName);
			}
			Dictionary<NGenWrapper<Guid>, int> dictionary = new Dictionary<NGenWrapper<Guid>, int>();
			List<DataTable> list = new List<DataTable>();
			List<int> list2 = new List<int>();
			using (SqlCommand sqlCommand = new SqlCommand("TRUNCATE TABLE MSSQLogSessionPersonalQueries"))
			{
				sqlCommand.CommandTimeout = 86400;
				searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
			}
			using (SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_GetPersonalQueries"))
			{
				using WordBreakerContext wbContext = WordBreakerService.Instance.CreateWordBreakerContext();
				sqlCommand2.CommandTimeout = 86400;
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				DateTime dateTime = DateTime.Now - new TimeSpan(30, 0, 0, 0);
				sqlCommand2.Parameters.Add(new SqlParameter("@Since", SqlDbType.DateTime)).Value = dateTime;
				DataRow[] array2 = null;
				foreach (LinksStore item in (IEnumerable<LinksStore>)searchApp.LinksStores)
				{
					using SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand2);
					while (sqlDataReader.Read())
					{
						Guid guid = (Guid)sqlDataReader[0];
						Guid guid2 = (Guid)sqlDataReader[1];
						Guid guid3 = (Guid)sqlDataReader[2];
						Guid guid4 = (Guid)sqlDataReader[3];
						string value = (string)sqlDataReader[4];
						int num2 = (int)sqlDataReader[5];
						string text = (string)sqlDataReader[6];
						int num3 = (int)sqlDataReader[7];
						string value2 = null;
						if (sqlDataReader[8] != DBNull.Value)
						{
							value2 = (string)sqlDataReader[8];
						}
						string value3 = null;
						if (sqlDataReader[9] != DBNull.Value)
						{
							value3 = (string)sqlDataReader[9];
						}
						bool flag = (bool)sqlDataReader[10];
						DateTime dateTime2 = (DateTime)sqlDataReader[11];
						int num4 = (int)sqlDataReader[12];
						short partitionInd = (short)sqlDataReader[13];
						PhraseToTokenTree phraseToTokenTree = new PhraseToTokenTree(wbContext, null, num3, text, fStemming: false, StemmerType.Standard);
						TokenDictionary tokens = new TokenDictionary();
						phraseToTokenTree.ForEachNode(fIncludeInflections: true, delegate(TokenTreeNode token)
						{
							tokens.AddToken(token);
							return PhraseToTokenTree.TraversalContinuation.ContinueAll;
						});
						ULS.SendTraceTag(99905u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueries: GetPopularQueries");
						text = Truncate(text, 1024);
						value = Truncate(value, 256);
						value2 = Truncate(value2, 1024);
						value3 = Truncate(value3, 1500);
						foreach (string tokenKey in tokens.TokenKeys)
						{
							DataRow dataRow = dataTable.NewRow();
							string text2 = Truncate(tokenKey, 200);
							dataRow[0] = value;
							dataRow[1] = num2;
							dataRow[2] = tokens.Count;
							dataRow[3] = text2;
							dataRow[4] = QueryLogUtility.GetHash(_crc, text2, num3);
							dataRow[5] = flag;
							dataRow[6] = true;
							dataRow[7] = true;
							dataRow[8] = true;
							dataRow[9] = true;
							dataRow[10] = true;
							dataRow[11] = text;
							dataRow[12] = QueryLogUtility.GetHash(_crc, text, num3);
							dataRow[13] = guid;
							dataRow[14] = guid2;
							dataRow[15] = guid3;
							dataRow[16] = guid4;
							dataRow[17] = value2;
							dataRow[18] = ((value2 != null) ? QueryLogUtility.GetHash(_crc, value2, num3) : 0);
							dataRow[19] = dateTime2;
							dataRow[20] = value3;
							dataRow[21] = ((value3 != null) ? QueryLogUtility.GetHash(_crc, value2, num3) : 0);
							Guid partition = queryLogSettings.GetPartition(partitionInd);
							int value4 = 0;
							if (!dictionary.TryGetValue(partition, out value4))
							{
								DataTable dataTable2 = new DataTable();
								dataTable2.Columns.Add("index", typeof(int));
								dataTable2.Columns.Add("resultDocId", typeof(int));
								dataTable2.Columns.Add("searchTime", typeof(DateTime));
								list.Add(dataTable2);
								value4 = list.Count - 1;
								dictionary[partition] = value4;
							}
							dataTable.Rows.Add(dataRow);
							list2.Add(num3);
							DataRow dataRow2 = list[value4].NewRow();
							if (string.IsNullOrEmpty(value2))
							{
								dataRow2[0] = dataTable.Rows.Count - 1;
								dataRow2[1] = num4;
								dataRow2[2] = dateTime2;
								list[value4].Rows.Add(dataRow2);
							}
							if (dataTable.Rows.Count > 50000)
							{
								ULS.SendTraceTag(21352978u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetPersonalQueries: Resolving documents.");
								ResolveDoc(searchApp, dataTable, list, list2, dictionary);
								ULS.SendTraceTag(21352979u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetPersonalQueries: Writing session personal queries.");
								array2 = dataTable.Select("ClickedUrlTitle IS NOT NULL");
								searchSettingsStoreSqlSession.ExecuteBulkCopy(array2, "MSSQLogSessionPersonalQueries", array, SqlBulkCopyOptions.Default);
								dataTable.Rows.Clear();
							}
						}
					}
					ULS.SendTraceTag(21352980u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetPersonalQueries: Resolving documents.");
					ResolveDoc(searchApp, dataTable, list, list2, dictionary);
					ULS.SendTraceTag(21352981u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetPersonalQueries: Writing session personal queries.");
					array2 = dataTable.Select("ClickedUrlTitle IS NOT NULL");
					searchSettingsStoreSqlSession.ExecuteBulkCopy(array2, "MSSQLogSessionPersonalQueries", array, SqlBulkCopyOptions.Default);
					dataTable.Rows.Clear();
				}
			}
			ULS.SendTraceTag(21352982u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetPersonalQueries: Flushing personal queries on SearchApp {0}.", searchApp.ApplicationName);
			using SqlCommand sqlCommand3 = new SqlCommand("EXEC proc_MSS_FlushPersonalQueries");
			sqlCommand3.CommandTimeout = 86400;
			searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand3);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21352983u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "GetPersonalQueries: can't process personal queries {0}", ex.ToString());
			throw;
		}
		ULS.SendTraceTag(21352984u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PrepareQueriesForQuerySuggestions: End GetPersonalQueries on SearchApp {0}.", searchApp.ApplicationName);
	}

	private void ResolveDoc(SearchServiceApplication searchApp, DataTable queryStat, List<DataTable> partitionedDoc, List<int> docLCIDs, Dictionary<NGenWrapper<Guid>, int> storeToInd)
	{
		if (searchApp.LinksStores.Count == 1)
		{
			return;
		}
		List<IAsyncResult> list = new List<IAsyncResult>();
		try
		{
			foreach (LinksStore item2 in (IEnumerable<LinksStore>)searchApp.LinksStores)
			{
				Guid id = item2.Id;
				int value = 0;
				if (storeToInd.TryGetValue(id, out value))
				{
					AsyncSqlSession asyncSqlSession = new AsyncSqlSession(item2.Database.SqlSession);
					if (partitionedDoc[value].Rows.Count > 0)
					{
						using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_QLog_GetDocData"))
						{
							sqlCommand.CommandType = CommandType.StoredProcedure;
							SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("docs", partitionedDoc[value]);
							sqlParameter.SqlDbType = SqlDbType.Structured;
							IAsyncResult item = asyncSqlSession.BeginExecuteReader(null, null, sqlCommand, CommandBehavior.Default);
							list.Add(item);
						}
						partitionedDoc[value].Clear();
					}
					else
					{
						ULS.SendTraceTag(21352986u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ResolveDoc: Links store {0} is present in the mapping but doesn't have any documents to resolve.", id);
					}
				}
				else
				{
					ULS.SendTraceTag(21352987u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ResolveDoc: No documents to resolve in links store {0}", id);
				}
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1980175u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ResolveDoc: Error while resolving titles and urls. {0}", Logs.ExceptionInfo((Exception)ex));
			AsyncSqlSession.WaitAllAsyncResults(list);
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(1980176u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ResolveDoc: Error while resolving titles and urls. {0}", Logs.ExceptionInfo((Exception)ex2));
			AsyncSqlSession.WaitAllAsyncResults(list);
			throw;
		}
		finally
		{
			if (list != null && list.Count > 0)
			{
				AsyncSqlSession.WaitAllAsyncResults(list);
				foreach (IAsyncResult item3 in list)
				{
					AsyncReaderRequest asyncReaderRequest = item3 as AsyncReaderRequest;
					if (asyncReaderRequest != null)
					{
						using (new DataReaderAdapter())
						{
							using SqlDataReader sqlDataReader = AsyncSqlSession.EndExecuteReader(asyncReaderRequest);
							while (sqlDataReader.Read())
							{
								int index = (int)sqlDataReader[0];
								object obj = sqlDataReader[1];
								string text = string.Empty;
								if (obj != DBNull.Value)
								{
									text = Truncate((string)obj, 1500);
								}
								int lCID = docLCIDs[index];
								string text2 = Truncate((string)sqlDataReader[3], 1024);
								queryStat.Rows[index][17] = text2;
								queryStat.Rows[index][18] = ((!string.IsNullOrEmpty(text2)) ? QueryLogUtility.GetHash(_crc, text2, lCID) : 0);
								queryStat.Rows[index][20] = text;
								queryStat.Rows[index][21] = ((!string.IsNullOrEmpty(text)) ? QueryLogUtility.GetHash(_crc, text, lCID) : 0);
							}
						}
					}
					asyncReaderRequest.Connection.Close();
				}
			}
		}
	}

	private static void FlushRows(SqlSession session, DataTable cached_table, string strSqlTable, int timeOut = -1)
	{
		SqlBulkCopyColumnMapping[] array = new SqlBulkCopyColumnMapping[cached_table.Columns.Count];
		int num = 0;
		foreach (DataColumn column in cached_table.Columns)
		{
			array[num++] = new SqlBulkCopyColumnMapping(column.ColumnName, column.ColumnName);
		}
		using (TransactionalSqlSession transactionalSqlSession = TransactionalSqlSession.GetSession(session.ConnectionString, allowCommit: true))
		{
			if (timeOut >= 0)
			{
				transactionalSqlSession.ExecuteBulkCopy(cached_table, strSqlTable, array, SqlBulkCopyOptions.Default, timeOut);
			}
			else
			{
				transactionalSqlSession.ExecuteBulkCopy(cached_table, strSqlTable, array, setIdentityInsertOn: false);
			}
			transactionalSqlSession.Commit();
		}
		cached_table.Rows.Clear();
	}

	private static void TruncateQuerySuggestionsImmediacy(SearchServiceApplication searchApp)
	{
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		using SqlCommand command = new SqlCommand("TRUNCATE TABLE MSSQLogQuerySuggestion");
		searchSettingsStoreSqlSession.ExecuteNonQuery(command);
	}

	internal static bool ValidatePopularQueriesTimeStamp(SearchServiceApplication searchApp, ref DateTime timeStamp)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		string invariantCultureString = StringResourceManager.GetInvariantCultureString(LocStringId.PrepareQuerySuggestionsJobDefinition_Title);
		SPJobDefinition val = (SPJobDefinition)SPFarm.Local.GetObject(invariantCultureString, ((SPPersistedObject)searchApp.SearchService).Id, typeof(SPJobDefinition));
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			if (timeStamp == DateTime.MinValue)
			{
				timeStamp = TimeZone.CurrentTimeZone.ToLocalTime(DateTime.UtcNow);
			}
			return true;
		}
		SPPersistedObject parent = ((SPPersistedObject)val).Parent;
		SPService val2 = (SPService)(object)((parent is SPService) ? parent : null);
		foreach (SPRunningJob item in (SPBaseCollection)val2.RunningJobs)
		{
			SPRunningJob val3 = item;
			if (val3.JobDefinitionId == ((SPPersistedObject)val).Id)
			{
				return false;
			}
		}
		if (timeStamp == DateTime.MinValue)
		{
			if (val.LastRunTime != DateTime.MinValue)
			{
				timeStamp = val.LastRunTime;
			}
			else
			{
				timeStamp = TimeZone.CurrentTimeZone.ToLocalTime(DateTime.UtcNow);
			}
		}
		else if (timeStamp != val.LastRunTime)
		{
			return false;
		}
		return true;
	}

	internal static PopularQueriesExportResults GetPopularQueriesInSource(SearchServiceApplication searchApp, int startQuery, int batchSize, Guid webId, Guid sourceId, DateTime timeStamp)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		if (startQuery < 0)
		{
			throw new ArgumentException("startQuery should be equal or greater than zero.");
		}
		if (batchSize <= 0)
		{
			throw new ArgumentException("batchSize should be greater than zero.");
		}
		ULS.SendTraceTag(1955844u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: Start GetPopularQueriesInSource on SearchApp {0}.", searchApp.ApplicationName);
		if (!ValidatePopularQueriesTimeStamp(searchApp, ref timeStamp))
		{
			return null;
		}
		PopularQueriesExportResults popularQueriesExportResults = new PopularQueriesExportResults();
		popularQueriesExportResults.TimeStamp = timeStamp;
		popularQueriesExportResults.PopularQueries = new List<PopularQuery>();
		popularQueriesExportResults.LastBucket = false;
		SqlSession searchSettingsStoreSqlSession = searchApp.SearchSettingsStoreSqlSession;
		int num = 0;
		using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetPopularQueriesInSource"))
		{
			sqlCommand.CommandTimeout = 86400;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@startQuery", SqlDbType.Int)).Value = startQuery;
			sqlCommand.Parameters.Add(new SqlParameter("@queryCount", SqlDbType.Int)).Value = batchSize;
			sqlCommand.Parameters.Add(new SqlParameter("@webId", SqlDbType.UniqueIdentifier)).Value = webId;
			sqlCommand.Parameters.Add(new SqlParameter("@sourceId", SqlDbType.UniqueIdentifier)).Value = sourceId;
			using SqlDataReader sqlDataReader = searchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				PopularQuery popularQuery = new PopularQuery();
				popularQuery.QueryText = (string)sqlDataReader[0];
				popularQuery.QueryCount = (int)sqlDataReader[1];
				popularQuery.ClickCount = (int)sqlDataReader[2];
				popularQuery.LCID = (int)sqlDataReader[3];
				popularQueriesExportResults.PopularQueries.Add(popularQuery);
				num++;
			}
		}
		if (!ValidatePopularQueriesTimeStamp(searchApp, ref timeStamp))
		{
			return null;
		}
		ULS.SendTraceTag(1955845u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PrepareQueriesForQuerySuggestions: End GetPopularQueriesInSource on SearchApp {0}.", searchApp.ApplicationName);
		if (num == 0 || num < batchSize)
		{
			popularQueriesExportResults.LastBucket = true;
		}
		return popularQueriesExportResults;
	}
}
