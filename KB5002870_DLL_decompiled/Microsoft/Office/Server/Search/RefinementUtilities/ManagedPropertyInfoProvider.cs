using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

internal class ManagedPropertyInfoProvider : IManagedPropertyInfoProvider
{
	private const string ClassLogPrefix = "ManagedPropertyInfoProvider::";

	private const string ManagedPropertiesProperty = "ManagedProperties";

	private const string EmmManagedPropertyPrefix = "OWSTAXID";

	private static readonly string[] ExcludedSuggestedRefiners = new string[3] { "owsmetadatafacetinfo", "UsageEventItemId", "languages" };

	public IEnumerable<ManagedPropertyInfo> GetAllRefinableProperties(SiteCollectionReference siteCollectionReference)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ManagedPropertyInfoProvider::GetAllRefinableProperties");
		try
		{
			IList<ManagedPropertyInfo> list = new List<ManagedPropertyInfo>();
			SPSite val2 = new SPSite(siteCollectionReference.Id);
			try
			{
				SearchServiceApplicationProxy searchServiceApplicationProxy = GetSearchServiceApplicationProxy(val2);
				if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1388801u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ManagedPropertyInfoProvider::GetAllRefinableProperties: No Search Service Application Proxy found for site with Id '{0}'", siteCollectionReference.Id);
					throw new SearchServiceNotFoundException(StringResourceManager.GetString(LocStringId.IBPC_RefinementUtilities_SchemaInformationUnavailable));
				}
				VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.TWSGetNonImplicitManagedProperties, new KeyValuePair<string, string>[0]);
				if (expFeature.Enabled)
				{
					try
					{
						ManagedPropertyInfoCollection managedProperties = searchServiceApplicationProxy.GetManagedProperties(new SearchObjectOwner(SearchObjectLevel.SPWeb, val2.RootWeb), refinableManagedProperties: true);
						foreach (ManagedPropertyInfo item in managedProperties)
						{
							list.Add(item);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(36287071u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ManagedPropertyInfoProvider::GetAllRefinableProperties: Got exception when trying to retrive schema for site Id='{0}' from search app '{1}' Ex: {2}-{3}", siteCollectionReference.Id, ((SPPersistedObject)searchServiceApplicationProxy).Name, ex.GetType(), ex.StackTrace);
						throw new SchemaUnavailableException(StringResourceManager.GetString(LocStringId.IBPC_RefinementUtilities_SchemaInformationUnavailable));
					}
				}
				else
				{
					ManagedPropertyInfoCollection source = searchServiceApplicationProxy.QueryManagedProperties(null, int.MaxValue, null, forward: true, 0, useFilterOnAliases: false, new SearchObjectOwner(SearchObjectLevel.SPWeb, val2.RootWeb));
					try
					{
						foreach (ManagedPropertyInfo item2 in source.Where((ManagedPropertyInfo prop) => prop.Refinable))
						{
							list.Add(item2);
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1388802u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ManagedPropertyInfoProvider::GetAllRefinableProperties: Got exception when trying to retrive schema for site Id='{0}' from search app '{1}' Ex: {2}-{3}", siteCollectionReference.Id, ((SPPersistedObject)searchServiceApplicationProxy).Name, ex2.GetType(), ex2.StackTrace);
						throw new SchemaUnavailableException(StringResourceManager.GetString(LocStringId.IBPC_RefinementUtilities_SchemaInformationUnavailable));
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static SearchServiceApplicationProxy GetSearchServiceApplicationProxy(SPSite site)
	{
		SPServiceContext context = SPServiceContext.GetContext(site);
		return context.GetDefaultProxy(typeof(SearchServiceApplicationProxy)) as SearchServiceApplicationProxy;
	}

	public IEnumerable<RefinableManagedPropertyInfo> GetRefinableManagedPropertyInfos(SiteCollectionReference siteCollectionReference, double percentageThreshold = 0.8, TermReference? termReference = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ManagedPropertyInfoProvider::GetRefinableManagedPropertyInfos");
		try
		{
			IEnumerable<ManagedPropertyInfo> enumerable = GetAllRefinableProperties(siteCollectionReference).ToList();
			if (!termReference.HasValue)
			{
				ULS.SendTraceTag(1388803u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ManagedPropertyInfoProvider::GetRefinableManagedPropertyInfos: Schema info only requested. Returning.", "ManagedProperties");
				return CreateRefinableManagedPropertyInfoList(enumerable);
			}
			IEnumerable<string> enumerable2 = enumerable.Select((ManagedPropertyInfo r) => r.Name).ToList();
			if (!enumerable2.Contains("ManagedProperties", StringComparer.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1388804u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ManagedPropertyInfoProvider::GetRefinableManagedPropertyInfos: Can not find managed property {0} in schema. Returning only refinable properties from schema.", "ManagedProperties");
				return CreateRefinableManagedPropertyInfoList(enumerable);
			}
			IEnumerable<Refinement> enumerable3;
			long hitCount;
			try
			{
				enumerable3 = GetValuesForRefinableProperty(siteCollectionReference, "ManagedProperties", termReference.Value, int.MaxValue, out hitCount).ToList();
			}
			catch (QueryFailedException ex)
			{
				ex.RefinablePropertiesFromSchema = CreateRefinableManagedPropertyInfoList(enumerable);
				throw;
			}
			if (hitCount == 0)
			{
				ULS.SendTraceTag(1388805u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ManagedPropertyInfoProvider::GetRefinableManagedPropertyInfos: Query returned 0 results. Returning only refinable properties from schema.");
				return CreateRefinableManagedPropertyInfoList(enumerable);
			}
			ULS.SendTraceTag(1388806u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ManagedPropertyInfoProvider::GetRefinableManagedPropertyInfos: Found {0} refinable properties with index values.", enumerable3.Count());
			long threshold = (long)Math.Round((double)hitCount * percentageThreshold);
			IEnumerable<string> enumerable4 = (from r in enumerable3
				where r.RefinementCount >= threshold
				select r.RefinementName).ToList();
			ULS.SendTraceTag(1388807u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ManagedPropertyInfoProvider::GetRefinableManagedPropertyInfos: Found {0} managed properties with values above threshold {1}", enumerable4.Count(), threshold);
			IEnumerable<string> enumerable5 = enumerable2.Intersect(enumerable4, StringComparer.OrdinalIgnoreCase).ToList();
			ULS.SendTraceTag(1388808u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ManagedPropertyInfoProvider::GetRefinableManagedPropertyInfos: Want to find entropy for {0} managed properties.", enumerable5.Count());
			IEnumerable<RefinerData> source;
			try
			{
				source = GetValuesForRefinableProperties(siteCollectionReference, enumerable5, termReference.Value, 100, out hitCount).ToList();
			}
			catch (QueryFailedException ex2)
			{
				ex2.RefinablePropertiesFromSchema = CreateRefinableManagedPropertyInfoList(enumerable);
				throw;
			}
			ULS.SendTraceTag(1388809u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ManagedPropertyInfoProvider::GetRefinableManagedPropertyInfos: Total hits in entropy query = {0} Number of refiners returned = {1}", hitCount, source.Count());
			Dictionary<string, RefinerData> suggestedRefiners = source.Where((RefinerData r) => r.Entropy > 0m).ToDictionary((RefinerData suggestedRefiner) => suggestedRefiner.RefinerName, (RefinerData r) => r, StringComparer.OrdinalIgnoreCase);
			return CreateRefinableManagedPropertyInfoList(suggestedRefiners, hitCount, enumerable3, enumerable);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public IEnumerable<Refinement> GetValuesForRefinableProperty(SPSite siteCollection, string managedPropertyName, KeywordQuery query, int maxItems, out long hitCount)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		hitCount = 0L;
		if (siteCollection == null || query == null || query.Site == null)
		{
			ULS.SendTraceTag(1352201u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "ManagedPropertyInfoProvider::GetValuesForRefinablePropertyWithQuery: Nothing to execute. Input has null values.");
			return null;
		}
		if (query.Site.ID != siteCollection.ID)
		{
			ULS.SendTraceTag(1352202u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "ManagedPropertyInfoProvider::GetValuesForRefinablePropertyWithQuery: Site collection {0} does not match the query {1}.", "<PII siteCollection.Url>", "<PII query.Site.Url>");
			return null;
		}
		SPMonitoredScope val = new SPMonitoredScope("ManagedPropertyInfoProvider::GetValuesForRefinablePropertyWithQuery");
		try
		{
			string refiners = string.Format(CultureInfo.InvariantCulture, "{0}(filter={1}/0/*)", new object[2] { managedPropertyName, maxItems });
			query.Refiners = refiners;
			query.EnableQueryRules = false;
			ULS.SendTraceTag(885405u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ManagedPropertyInfoProvider::GetValuesForRefinablePropertyWithQuery: Executing query to get values for refiner {0}, query is '{1}' refiner string is '{2}'", managedPropertyName, "<PII query.QueryText>", "<PII query.Refiners>");
			ResultTableCollection resultTableCollection = ExecuteQuery(query);
			ResultTable refinementDataTable = resultTableCollection.Filter("TableType", KnownTableTypes.RefinementResults).Single((ResultTable info) => info.QueryRuleId == Guid.Empty);
			ResultTable resultTable = resultTableCollection.Filter("TableType", KnownTableTypes.RelevantResults).Single((ResultTable info) => info.QueryRuleId == Guid.Empty);
			hitCount = resultTable?.TotalRows ?? 0;
			return (resultTable != null) ? FastResultExtractor.ParseRefinementResultTable(refinementDataTable) : new List<Refinement>();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public IEnumerable<Refinement> GetValuesForRefinableProperty(SiteCollectionReference siteCollectionReference, string managedPropertyName, TermReference term, int maxItems, out long hitCount)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ManagedPropertyInfoProvider::GetValuesForRefinableProperty");
		try
		{
			SPSite val2 = new SPSite(siteCollectionReference.Id);
			try
			{
				string queryText = string.Format(CultureInfo.InvariantCulture, " \"#{0}\"", new object[1] { term.Id });
				KeywordQuery keywordQuery = new KeywordQuery(val2);
				keywordQuery.QueryText = queryText;
				keywordQuery.RowLimit = 1;
				keywordQuery.TrimDuplicates = false;
				KeywordQuery query = keywordQuery;
				return GetValuesForRefinableProperty(val2, managedPropertyName, query, maxItems, out hitCount);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public IEnumerable<RefinerData> GetValuesForRefinableProperties(SiteCollectionReference siteCollectionReference, IEnumerable<string> refiners, TermReference term, int maxItems, out long hitCount)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		hitCount = 0L;
		if (refiners == null || refiners.Count() == 0)
		{
			return Enumerable.Empty<RefinerData>();
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string refiner in refiners)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}(filter={1}/0/*),", new object[2] { refiner, maxItems });
		}
		string refiners2 = ((stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == ',') ? stringBuilder.ToString(0, stringBuilder.Length - 1) : string.Empty);
		SPSite val = new SPSite(siteCollectionReference.Id);
		try
		{
			string queryText = string.Format(CultureInfo.InvariantCulture, " \"#{0}\"", new object[1] { term.Id });
			KeywordQuery keywordQuery = new KeywordQuery(val);
			keywordQuery.QueryText = queryText;
			keywordQuery.Refiners = refiners2;
			keywordQuery.RowLimit = 1;
			keywordQuery.TrimDuplicates = false;
			keywordQuery.EnableQueryRules = false;
			KeywordQuery query = keywordQuery;
			ULS.SendTraceTag(1388810u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ManagedPropertyInfoProvider::GetValuesForRefinableProperties: Executing query to get values for refiners. QueryText is '{0}' and Refiner string is '{1}'", "<PII query.QueryText>", "<PII query.Refiners>");
			ResultTableCollection resultTableCollection = ExecuteQuery(query);
			ResultTable refinementDataTable = resultTableCollection.Filter("TableType", KnownTableTypes.RefinementResults).Single((ResultTable info) => info.QueryRuleId == Guid.Empty);
			hitCount = resultTableCollection.Filter("TableType", KnownTableTypes.RelevantResults).Single((ResultTable info) => info.QueryRuleId == Guid.Empty)?.TotalRows ?? 0;
			return ParseRefinementResultTable(refinementDataTable);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public IEnumerable<object> GetSampleValuesForManagedProperty(string managedPropertyName, TermReference termReference, int numRowsToSampleFrom)
	{
		string queryText = string.Format(CultureInfo.InvariantCulture, " \"#{0}\"", new object[1] { termReference.Id });
		KeywordQuery keywordQuery = new KeywordQuery(SPContext.Current.Site);
		keywordQuery.QueryText = queryText;
		keywordQuery.RowLimit = numRowsToSampleFrom;
		keywordQuery.TrimDuplicates = false;
		KeywordQuery keywordQuery2 = keywordQuery;
		keywordQuery2.SelectProperties.Add(managedPropertyName);
		ULS.SendTraceTag(1680646u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ManagedPropertyInfoProvider::GetSampleValuesForManagedProperty: Executing query to get values for managed property '{0}'. QueryText is '{1}' and RowLimit is '{2}'", "<PII query.QueryText>", "<PII query.Refiners>", keywordQuery2.RowLimit);
		ResultTableCollection resultTableCollection = ExecuteQuery(keywordQuery2);
		ResultTable resultTable = resultTableCollection.Filter("TableType", KnownTableTypes.RelevantResults).FirstOrDefault();
		return GetManagedPropertyValuesFromResultTable(managedPropertyName, resultTable);
	}

	public AliasInfoCollection GetAllAliases(SiteCollectionReference siteCollectionReference)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPSite val = new SPSite(siteCollectionReference.Id);
		try
		{
			SearchServiceApplicationProxy searchServiceApplicationProxy = GetSearchServiceApplicationProxy(val);
			if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(2196050u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ManagedPropertyInfoProvider::GetAllAliases: No Search Service Application Proxy found for site with Id '{0}'", siteCollectionReference.Id);
				throw new SearchServiceNotFoundException(StringResourceManager.GetString(LocStringId.IBPC_RefinementUtilities_SchemaInformationUnavailable));
			}
			try
			{
				SchemaManager schemaManager = new SchemaManager(searchServiceApplicationProxy, new SearchObjectAccessChecker(), new SearchObjectOwner(SearchObjectLevel.SPWeb, val.RootWeb));
				return schemaManager.GetAllAliases();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2196051u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ManagedPropertyInfoProvider::GetAllAliases: Got exception when trying to retrive schema for site Id='{0}' from search app '{1}' Ex: {2}-{3}", siteCollectionReference.Id, ((SPPersistedObject)searchServiceApplicationProxy).Name, ex.GetType(), ex.StackTrace);
				throw new SchemaUnavailableException(StringResourceManager.GetString(LocStringId.IBPC_RefinementUtilities_SchemaInformationUnavailable));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static ResultTableCollection ExecuteQuery(KeywordQuery query)
	{
		SearchExecutor searchExecutor = new SearchExecutor();
		try
		{
			return searchExecutor.ExecuteQuery(query);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1388811u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ManagedPropertyInfoProvider::ExecuteQuery: Query failed with an exception. The exception was: {0}-{1}", ex.GetType(), ex.StackTrace);
			throw new QueryFailedException(StringResourceManager.GetString(LocStringId.IBPC_RefinementUtilities_QueryFailed), ex);
		}
		finally
		{
			query?.Dispose();
		}
	}

	private static IEnumerable<object> GetManagedPropertyValuesFromResultTable(string managedPropertyName, ResultTable resultTable)
	{
		HashSet<object> hashSet = new HashSet<object>();
		if (resultTable == null || resultTable.TotalRows == 0)
		{
			return hashSet;
		}
		while (resultTable.Read())
		{
			for (int i = 0; i < resultTable.FieldCount; i++)
			{
				if (!resultTable.IsDBNull(i))
				{
					string name = resultTable.GetName(i);
					if (name.Equals(managedPropertyName, StringComparison.OrdinalIgnoreCase))
					{
						hashSet.Add(resultTable.GetValue(i));
					}
				}
			}
		}
		return hashSet;
	}

	private static IEnumerable<RefinableManagedPropertyInfo> CreateRefinableManagedPropertyInfoList(IEnumerable<ManagedPropertyInfo> refinablePropertiesInSchema)
	{
		return refinablePropertiesInSchema.Select((ManagedPropertyInfo managedPropertyInfo) => new RefinableManagedPropertyInfo
		{
			ManagedPropertyInfo = managedPropertyInfo
		}).ToArray();
	}

	private static IEnumerable<RefinableManagedPropertyInfo> CreateRefinableManagedPropertyInfoList(IDictionary<string, RefinerData> suggestedRefiners, long queryResultTotalHits, IEnumerable<Refinement> refinablePropertiesWithIndexValues, IEnumerable<ManagedPropertyInfo> refinablePropertiesInSchema)
	{
		List<RefinableManagedPropertyInfo> list = new List<RefinableManagedPropertyInfo>();
		foreach (ManagedPropertyInfo managedPropertyInfo in refinablePropertiesInSchema)
		{
			RefinableManagedPropertyInfo refinableManagedPropertyInfo = new RefinableManagedPropertyInfo();
			refinableManagedPropertyInfo.HitCount = queryResultTotalHits;
			refinableManagedPropertyInfo.ManagedPropertyInfo = managedPropertyInfo;
			Func<Refinement, bool> predicate = (Refinement p) => p.RefinementName.Equals(managedPropertyInfo.Name, StringComparison.OrdinalIgnoreCase);
			refinableManagedPropertyInfo.PropertyHitCount = (from p in refinablePropertiesWithIndexValues.Where(predicate)
				select p.RefinementCount).FirstOrDefault();
			RefinableManagedPropertyInfo refinableManagedPropertyInfo2 = refinableManagedPropertyInfo;
			if (suggestedRefiners.ContainsKey(managedPropertyInfo.Name) && managedPropertyInfo.ManagedType.Equals(ManagedDataType.Text) && !managedPropertyInfo.Name.ToUpperInvariant().StartsWith("OWSTAXID") && !ExcludedSuggestedRefiners.Contains(managedPropertyInfo.Name, StringComparer.OrdinalIgnoreCase))
			{
				RefinerData refinerData = suggestedRefiners[managedPropertyInfo.Name];
				refinableManagedPropertyInfo2.Score = refinerData.Score;
				refinableManagedPropertyInfo2.Entropy = refinerData.Entropy;
				ULS.SendTraceTag(1388812u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ManagedPropertyInfoProvider::CreateRefinableManagedPropertyInfoList: Suggested refiner: {0} Score: {1} Entropy: {2}", managedPropertyInfo.Name, refinerData.Score, refinerData.Entropy);
			}
			list.Add(refinableManagedPropertyInfo2);
		}
		return list;
	}

	private static IEnumerable<RefinerData> ParseRefinementResultTable(ResultTable refinementDataTable)
	{
		List<RefinerData> list = new List<RefinerData>();
		if (refinementDataTable == null || refinementDataTable.Table == null || refinementDataTable.Table.Rows.Count == 0)
		{
			ULS.SendTraceTag(1388813u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ManagedPropertyInfoProvider::ParseRefinementResultTable: Refinement table to parse is either null or empty.");
			return list;
		}
		foreach (DataRow row in refinementDataTable.Table.Rows)
		{
			Func<RefinerData, bool> predicate = (RefinerData x) => x.RefinerName.Equals(row["RefinerName"]);
			RefinerData refinerData = list.SingleOrDefault(predicate);
			if (refinerData == null)
			{
				RefinerData refinerData2 = new RefinerData();
				refinerData2.RefinerName = row["RefinerName"] as string;
				refinerData2.RefinementEntries = new List<Refinement>();
				refinerData2.RefinerTotalCount = 0L;
				refinerData2.Score = 0m;
				refinerData = refinerData2;
				list.Add(refinerData);
			}
			try
			{
				Refinement refinement = new Refinement();
				refinement.RefinementName = (string)row["RefinementName"];
				refinement.RefinementValue = (string)row["RefinementValue"];
				refinement.RefinementToken = (string)row["RefinementToken"];
				refinement.RefinementCount = (long)row["RefinementCount"];
				Refinement refinement2 = refinement;
				refinerData.RefinerTotalCount += refinement2.RefinementCount;
				refinerData.Score = ((refinerData.Score > 0m) ? refinerData.Score : Convert.ToDecimal(row["Score"]));
				refinerData.Entropy = ((refinerData.Entropy > 0m) ? refinerData.Entropy : Convert.ToDecimal(row["Entropy"]));
				refinerData.RefinementEntries.Add(refinement2);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1388814u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ManagedPropertyInfoProvider::ParseRefinementResultTable: Exception parsing refinement data. Most likely a column in the refinement data table doesn't exist. The exception is: {0}", ex);
				throw new QueryFailedException(StringResourceManager.GetString(LocStringId.IBPC_RefinementUtilities_QueryFailed), ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1388815u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ManagedPropertyInfoProvider::ParseRefinementResultTable: Exception parsing refinement data. Most likely a data conversion failed. The exception is: {0}", ex2);
				throw new QueryFailedException(StringResourceManager.GetString(LocStringId.IBPC_RefinementUtilities_QueryFailed), ex2);
			}
		}
		foreach (RefinerData item in list)
		{
			foreach (Refinement refinementEntry in item.RefinementEntries)
			{
				if (item.RefinerTotalCount == 0)
				{
					refinementEntry.RefinementPct = 0f;
				}
				else
				{
					refinementEntry.RefinementPct = (float)refinementEntry.RefinementCount / (float)item.RefinerTotalCount;
				}
			}
		}
		return list;
	}

	private static IEnumerable<IndexedManagedPropertyInfo> AttachCounts(IEnumerable<ManagedPropertyInfo> managedProperties, IEnumerable<Refinement> refinements, long hitCount)
	{
		SearchFeaturesUtility.ConfirmNotNull(managedProperties, "managedProperties");
		SearchFeaturesUtility.ConfirmNotNull(refinements, "refinements");
		Dictionary<string, ManagedPropertyInfo> dictionary = managedProperties.ToDictionary((ManagedPropertyInfo info) => info.Name);
		List<IndexedManagedPropertyInfo> list = new List<IndexedManagedPropertyInfo>();
		foreach (Refinement refinement in refinements)
		{
			if (dictionary.ContainsKey(refinement.RefinementName))
			{
				list.Add(new IndexedManagedPropertyInfo
				{
					ManagedPropertyInfo = dictionary[refinement.RefinementName],
					PropertyHitCount = refinement.RefinementCount,
					HitCount = hitCount
				});
			}
		}
		return list;
	}
}
