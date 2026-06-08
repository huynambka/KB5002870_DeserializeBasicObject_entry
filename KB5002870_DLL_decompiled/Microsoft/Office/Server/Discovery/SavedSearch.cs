using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Web.Script.Serialization;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Discovery.Internal;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery;

public class SavedSearch
{
	private const bool SharePointTrimDuplicates = false;

	private Case parentCase;

	private SPListItem listItem;

	private Dictionary<Source, List<SourceInfo>> m_sourceInfos;

	private Guid sharePointSourceId = Guid.Empty;

	private Guid exchangeSourceId = Guid.Empty;

	private List<int> sourceIds;

	private List<int> sourceGroupIds;

	public string CanonicalId => DiscoveryObjectFactory.CreateObjectId(this);

	internal static SavedSearch Current
	{
		get
		{
			SPListItem val = SPContext.Current.ListItem;
			if (val != null)
			{
				return new SavedSearch(val);
			}
			return Case.Current.CreateSavedSearch();
		}
	}

	public string Name
	{
		get
		{
			return (string)listItem[DlcFieldIds.EDiscoveryName];
		}
		set
		{
			listItem[DlcFieldIds.EDiscoveryName] = value;
			listItem[SPBuiltInFieldId.Title] = value;
		}
	}

	public bool Deduplication
	{
		get
		{
			if (listItem[DlcFieldIds.EDiscoveryDeduplication] != null)
			{
				return (bool)listItem[DlcFieldIds.EDiscoveryDeduplication];
			}
			return false;
		}
		set
		{
			listItem[DlcFieldIds.EDiscoveryDeduplication] = value;
		}
	}

	internal bool Stemming
	{
		get
		{
			return false;
		}
		set
		{
			listItem[DlcFieldIds.EDiscoveryStemming] = value;
		}
	}

	internal List<PickerEntity> AuthorFilter
	{
		get
		{
			return DiscoveryHelper.GetAuthorFilter(listItem, ParentCase.CaseWeb);
		}
		set
		{
			DiscoveryHelper.SetAuthorFilter(listItem, ParentCase.CaseWeb, value);
		}
	}

	public DateTime DateStartFilter
	{
		get
		{
			if (listItem[DlcFieldIds.EDiscoveryStartDateId] == null)
			{
				return DateTime.MinValue;
			}
			return (DateTime)listItem[DlcFieldIds.EDiscoveryStartDateId];
		}
		set
		{
			if (value == DateTime.MinValue)
			{
				listItem[DlcFieldIds.EDiscoveryStartDateId] = null;
			}
			else
			{
				listItem[DlcFieldIds.EDiscoveryStartDateId] = value;
			}
		}
	}

	public DateTime DateEndFilter
	{
		get
		{
			if (listItem[DlcFieldIds.EDiscoveryEndDateId] == null)
			{
				return DateTime.MinValue;
			}
			return (DateTime)listItem[DlcFieldIds.EDiscoveryEndDateId];
		}
		set
		{
			if (value == DateTime.MinValue)
			{
				listItem[DlcFieldIds.EDiscoveryEndDateId] = null;
			}
			else
			{
				listItem[DlcFieldIds.EDiscoveryEndDateId] = value;
			}
		}
	}

	public string SPRefinements
	{
		get
		{
			return (string)listItem[DlcFieldIds.EDiscoverySPRefinersId];
		}
		set
		{
			listItem[DlcFieldIds.EDiscoverySPRefinersId] = value;
		}
	}

	public string EXRefinements
	{
		get
		{
			return (string)listItem[DlcFieldIds.EDiscoveryEXRefinersId];
		}
		set
		{
			listItem[DlcFieldIds.EDiscoveryEXRefinersId] = value;
		}
	}

	public string SPFilters => DiscoveryHelper.BuildSPFilter(AuthorFilter, DateStartFilter, DateEndFilter, ParentCase.CaseWeb.Locale);

	public string EXFilters => DiscoveryHelper.BuildExFilter(AuthorFilter, DateStartFilter, DateEndFilter, string.Empty, ParentCase.CaseWeb.Locale);

	public IList<int> SourceIds
	{
		get
		{
			if (sourceIds == null)
			{
				List<int> list = new List<int>();
				object obj = listItem[DlcFieldIds.EDiscoverySourceLookup];
				SPFieldLookupValueCollection val = (SPFieldLookupValueCollection)((obj is SPFieldLookupValueCollection) ? obj : null);
				if (val != null)
				{
					foreach (SPFieldLookupValue item in (List<SPFieldLookupValue>)(object)val)
					{
						list.Add(item.LookupId);
					}
				}
				sourceIds = list;
			}
			return sourceIds;
		}
	}

	public IList<int> SourceGroupIds
	{
		get
		{
			if (sourceGroupIds == null)
			{
				List<int> list = new List<int>();
				object obj = listItem[DlcFieldIds.EDiscoverySourceGroupLookup];
				SPFieldLookupValueCollection val = (SPFieldLookupValueCollection)((obj is SPFieldLookupValueCollection) ? obj : null);
				if (val != null)
				{
					foreach (SPFieldLookupValue item in (List<SPFieldLookupValue>)(object)val)
					{
						list.Add(item.LookupId);
					}
				}
				sourceGroupIds = list;
			}
			return sourceGroupIds;
		}
	}

	public SearchEverythingOptions SearchEverythingOptions
	{
		get
		{
			bool flag = DiscoveryHelper.IsFlightedFeatureEnabled(DiscoveryHelper.FlightedFeatures.EnableSearchEverything);
			if (listItem[DlcFieldIds.EDiscoverySearchEverythingOptions] == null || !flag)
			{
				return SearchEverythingOptions.None;
			}
			return (SearchEverythingOptions)listItem[DlcFieldIds.EDiscoverySearchEverythingOptions];
		}
		set
		{
			listItem[DlcFieldIds.EDiscoverySearchEverythingOptions] = (int)value;
		}
	}

	public string Query
	{
		get
		{
			return (string)listItem[DlcFieldIds.EDiscoveryQuery];
		}
		set
		{
			listItem[DlcFieldIds.EDiscoveryQuery] = value;
		}
	}

	internal SPListItem Item => listItem;

	internal int ItemId => ((SPItem)listItem).ID;

	internal Case ParentCase
	{
		get
		{
			if (parentCase == null)
			{
				parentCase = new Case(listItem.Web);
			}
			return parentCase;
		}
	}

	public double ItemCount
	{
		get
		{
			if (listItem[DlcFieldIds.EDiscoveryItems] != null)
			{
				return (double)listItem[DlcFieldIds.EDiscoveryItems];
			}
			return 0.0;
		}
		set
		{
			listItem[DlcFieldIds.EDiscoveryItems] = value;
		}
	}

	public SourceManagementType SourceManagement
	{
		get
		{
			SourceManagementType sourceManagementType = SourceManagementType.AllContent;
			if (!string.IsNullOrEmpty((string)listItem[DlcFieldIds.EDiscoverySourceManagement]))
			{
				sourceManagementType = (SourceManagementType)Enum.Parse(typeof(SourceManagementType), (string)listItem[DlcFieldIds.EDiscoverySourceManagement]);
			}
			if (sourceManagementType == SourceManagementType.SearchEverything && !DiscoveryHelper.IsFlightedFeatureEnabled(DiscoveryHelper.FlightedFeatures.EnableSearchEverything))
			{
				sourceManagementType = SourceManagementType.AllContent;
			}
			return sourceManagementType;
		}
		set
		{
			listItem[DlcFieldIds.EDiscoverySourceManagement] = value.ToString();
		}
	}

	public double TotalSize
	{
		get
		{
			if (listItem[DlcFieldIds.EDiscoverySize] != null)
			{
				return (double)listItem[DlcFieldIds.EDiscoverySize];
			}
			return 0.0;
		}
		set
		{
			listItem[DlcFieldIds.EDiscoverySize] = value;
		}
	}

	internal string SharePointQuery
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Expected O, but got Unknown
			EnsureSourceInfoList();
			Sources val = new Sources();
			val.SourceType = (SourceTypes)0;
			bool flag = SearchEverythingOptions.HasFlag(SearchEverythingOptions.Sharepoint);
			if (flag)
			{
				val.SourceFederationId = SharePointSourceId.ToString();
				val.SearchEverything = true;
			}
			foreach (Source key in m_sourceInfos.Keys)
			{
				if (!key.IsLocation)
				{
					continue;
				}
				foreach (SourceInfo item in m_sourceInfos[key])
				{
					val.AddSource(item);
				}
			}
			if (val.SourceList.Count > 0 || flag)
			{
				List<string> refiners = new List<string>();
				List<string> properties = new List<string>();
				DiscoveryHelper.AppendToRefinersList(SPRefinements, ref refiners, useDisplayValue: true);
				DiscoveryHelper.AppendToPropertiesList(SPFilters, ref properties);
				DiscoverySearchKQLQueryBuilder val2 = new DiscoverySearchKQLQueryBuilder(Query, properties, refiners, val.ToXml());
				return val2.GetDiscoverySearchKQLQuery();
			}
			return string.Empty;
		}
	}

	internal string ExchangeQuery => Query;

	internal string ExchangeSources
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			EnsureSourceInfoList();
			Sources val = new Sources();
			val.SourceType = (SourceTypes)1;
			bool flag = SearchEverythingOptions.HasFlag(SearchEverythingOptions.Exchange);
			if (flag)
			{
				val.SourceFederationId = ExchangeSourceId.ToString();
				val.SearchEverything = true;
			}
			foreach (Source key in m_sourceInfos.Keys)
			{
				if (!key.IsMailbox)
				{
					continue;
				}
				foreach (SourceInfo item in m_sourceInfos[key])
				{
					val.AddSource(item);
				}
			}
			if (val.SourceList.Count > 0 || flag)
			{
				return val.ToXml();
			}
			return string.Empty;
		}
	}

	internal Guid SharePointSourceId
	{
		get
		{
			EnsureSourceInfoList();
			return sharePointSourceId;
		}
	}

	internal Guid ExchangeSourceId
	{
		get
		{
			EnsureSourceInfoList();
			return exchangeSourceId;
		}
	}

	internal event EventHandler<EventArgs> Created;

	internal event EventHandler<EventArgs> Deleting;

	public SavedSearch(SPListItem listItem)
	{
		this.listItem = listItem;
	}

	internal void RemoveSource(Source source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (SourceManagement != SourceManagementType.Source)
		{
			throw new InvalidOperationException("SavedSearch must have Source as SourceManagement type");
		}
		SourceIds.Remove(source.ItemId);
	}

	internal void AddSource(Source source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (SourceManagement != SourceManagementType.Source)
		{
			throw new InvalidOperationException("SavedSearch must have Source as SourceManagement type");
		}
		SourceIds.Add(source.ItemId);
	}

	internal void RemoveSourceGroup(SourceGroup sourceGroup)
	{
		if (sourceGroup == null)
		{
			throw new ArgumentNullException("sourceGroup");
		}
		if (SourceManagement != SourceManagementType.SourceGroup)
		{
			throw new InvalidOperationException("SavedSearch must be have SourceGroup as SourceManagement type");
		}
		SourceGroupIds.Remove(sourceGroup.ItemId);
	}

	internal void AddSourceGroup(SourceGroup sourceGroup)
	{
		if (sourceGroup == null)
		{
			throw new ArgumentNullException("sourceGroup");
		}
		if (SourceManagement != SourceManagementType.SourceGroup)
		{
			throw new InvalidOperationException("SavedSearch must be have SourceGroup as SourceManagement type");
		}
		SourceGroupIds.Add(sourceGroup.ItemId);
	}

	public void Update()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		if (sourceIds != null)
		{
			SPFieldLookupValueCollection val = new SPFieldLookupValueCollection();
			foreach (int sourceId in sourceIds)
			{
				((List<SPFieldLookupValue>)(object)val).Add(new SPFieldLookupValue(sourceId, ""));
			}
			listItem[DlcFieldIds.EDiscoverySourceLookup] = val;
		}
		if (sourceGroupIds != null)
		{
			SPFieldLookupValueCollection val2 = new SPFieldLookupValueCollection();
			foreach (int sourceGroupId in sourceGroupIds)
			{
				((List<SPFieldLookupValue>)(object)val2).Add(new SPFieldLookupValue(sourceGroupId, ""));
			}
			listItem[DlcFieldIds.EDiscoverySourceGroupLookup] = val2;
		}
		bool flag = false;
		if (((SPItem)listItem).ID == 0)
		{
			flag = true;
		}
		((SPItem)listItem).Update();
		if (flag && this.Created != null)
		{
			this.Created(this, new EventArgs());
		}
	}

	public void Delete()
	{
		if (this.Deleting != null)
		{
			this.Deleting(this, new EventArgs());
		}
		((SPItem)listItem).Delete();
	}

	public void UpdateStatistics()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		KeywordQuery val = null;
		KeywordQuery val2 = null;
		Dictionary<string, ResultTableCollection> resultDictionary = null;
		Dictionary<string, Query> dictionary = new Dictionary<string, Query>();
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			if (!SharePointSourceId.Equals(Guid.Empty))
			{
				val = new KeywordQuery(SPContext.Current.Site);
				((Query)val).QueryText = SharePointQuery;
				((Query)val).RowLimit = 1;
				val.Refiners = "Size";
				((Query)val).SourceId = SharePointSourceId;
				((Query)val).EnableStemming = Stemming;
				((Query)val).TrimDuplicates = false;
				DiscoveryHelper.PopulateDiscoveryQueryDefaults(val);
				dictionary.Add(((Query)val).SourceId.ToString(), (Query)(object)val);
			}
			if (!ExchangeSourceId.Equals(Guid.Empty))
			{
				val2 = new KeywordQuery(SPContext.Current.Site);
				((Query)val2).QueryText = ExchangeQuery;
				if (!string.IsNullOrEmpty(EXRefinements))
				{
					List<RefinementCategory> list = javaScriptSerializer.Deserialize<List<RefinementCategory>>(EXRefinements);
					foreach (RefinementCategory item in list)
					{
						val2.RefinementFilters.Add(DiscoveryHelper.propertyConverter.Replace(((object)item).ToString(), ":$1"));
					}
				}
				if (!string.IsNullOrEmpty(EXFilters))
				{
					((Query)val2).Properties["Discovery_Properties"] = EXFilters;
				}
				((Query)val2).RowLimit = 1;
				((Query)val2).SourceId = ExchangeSourceId;
				((Query)val2).Properties["Discovery_Sources"] = ExchangeSources;
				((Query)val2).EnableStemming = Stemming;
				((Query)val2).TrimDuplicates = Deduplication;
				DiscoveryHelper.PopulateDiscoveryQueryDefaults(val2);
				Utility.SetExchangeSettings(val2);
				dictionary.Add(((Query)val2).SourceId.ToString(), (Query)(object)val2);
			}
			resultDictionary = ExecuteSearchQueries(dictionary, handleExceptions: false);
		}
		catch (CommunicationException)
		{
		}
		finally
		{
			if (val != null)
			{
				((Query)val).Dispose();
			}
			if (val2 != null)
			{
				((Query)val2).Dispose();
			}
		}
		DiscoveryHelper.GetStatisticsFromResultsCollection(resultDictionary, SharePointSourceId, ExchangeSourceId, out var count, out var size);
		ItemCount = count;
		TotalSize = (double)size / 1048576.0;
		Update();
	}

	private static Dictionary<string, ResultTableCollection> ExecuteSearchQueries(Dictionary<string, Query> queries, bool handleExceptions)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SearchExecutor val = new SearchExecutor();
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			return val.ExecuteQueries(queries, handleExceptions);
		}
		return val.ExecuteQueries_Client(queries.Keys.ToArray(), queries.Values.ToArray(), handleExceptions);
	}

	public SavedSearch Copy()
	{
		SavedSearch savedSearch = ParentCase.CreateSavedSearch();
		savedSearch.Query = Query;
		savedSearch.Name = GetUniqueCopyName();
		savedSearch.TotalSize = TotalSize;
		savedSearch.ItemCount = ItemCount;
		savedSearch.listItem[DlcFieldIds.EDiscoverySourceLookup] = listItem[DlcFieldIds.EDiscoverySourceLookup];
		savedSearch.SourceManagement = SourceManagement;
		savedSearch.listItem[DlcFieldIds.EDiscoverySourceGroupLookup] = listItem[DlcFieldIds.EDiscoverySourceGroupLookup];
		savedSearch.DateStartFilter = DateStartFilter;
		savedSearch.DateEndFilter = DateEndFilter;
		savedSearch.AuthorFilter = AuthorFilter;
		savedSearch.Stemming = Stemming;
		savedSearch.Deduplication = Deduplication;
		savedSearch.SPRefinements = SPRefinements;
		savedSearch.EXRefinements = EXRefinements;
		savedSearch.Update();
		return savedSearch;
	}

	private string GetUniqueCopyName()
	{
		string formatedResxResourceString = Utility.GetFormatedResxResourceString(ParentCase.CaseWeb, "$Resources:dlccore,EDiscoverySavedSearchCopyName;", Name);
		int num = 1;
		while (ParentCase.NameExists(formatedResxResourceString))
		{
			formatedResxResourceString = Utility.GetFormatedResxResourceString(ParentCase.CaseWeb, "$Resources:dlccore,EDiscoverySavedSearchCopyNameUnique;", Name, num.ToString(CultureInfo.CurrentCulture));
			num++;
		}
		return formatedResxResourceString;
	}

	private void EnsureSourceInfoList()
	{
		if (m_sourceInfos == null)
		{
			m_sourceInfos = new Dictionary<Source, List<SourceInfo>>();
			switch (SourceManagement)
			{
			case SourceManagementType.AllContent:
				EnsureSourceInfoListForAllContent();
				break;
			case SourceManagementType.Source:
				EnsureSourceInfoListForSelectedSources();
				break;
			case SourceManagementType.SourceGroup:
				EnsureSourceInfoListForSourceGroup();
				break;
			case SourceManagementType.SearchEverything:
				EnsureSourceIdForSearchEverything();
				break;
			}
		}
	}

	private void EnsureSourceIdForSearchEverything()
	{
		if (SearchEverythingOptions.HasFlag(SearchEverythingOptions.Exchange))
		{
			exchangeSourceId = DiscoveryHelper.GetExchangeFederationId();
		}
		if (SearchEverythingOptions.HasFlag(SearchEverythingOptions.Sharepoint))
		{
			sharePointSourceId = Source.LocalSharePointSourceGuid;
		}
	}

	private void EnsureSourceInfoListForSourceGroup()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		foreach (SourceGroup sourceGroup in ParentCase.SourceGroups)
		{
			if (!SourceGroupIds.Contains(sourceGroup.ItemId))
			{
				continue;
			}
			foreach (Source source in sourceGroup.Sources)
			{
				SourceInfo val = new SourceInfo();
				if (source.IsLocation)
				{
					val.SourceGroupProperties = sourceGroup.SPPropertiesFilter;
					sharePointSourceId = source.FederationId;
				}
				else
				{
					val.SourceGroupProperties = sourceGroup.ExPropertiesFilter;
					exchangeSourceId = source.FederationId;
				}
				val.SourceFederationId = source.FederationId.ToString();
				val.SourceId = source.ContainerId;
				val.SourceGroupId = sourceGroup.ItemId.ToString(CultureInfo.InvariantCulture);
				val.SourceGroupKeywordQuery = sourceGroup.Query;
				if (!m_sourceInfos.ContainsKey(source))
				{
					m_sourceInfos[source] = new List<SourceInfo>();
				}
				m_sourceInfos[source].Add(val);
			}
		}
	}

	private void EnsureSourceInfoListForSelectedSources()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		foreach (int sourceId in SourceIds)
		{
			if (ParentCase.TryGetSourceById(sourceId, out var source))
			{
				if (source.IsLocation)
				{
					sharePointSourceId = source.FederationId;
				}
				else
				{
					exchangeSourceId = source.FederationId;
				}
				SourceInfo val = new SourceInfo();
				val.SourceId = source.ContainerId;
				val.SourceFederationId = source.FederationId.ToString();
				val.SourceGroupKeywordQuery = string.Empty;
				val.SourceGroupId = string.Empty;
				val.SourceGroupProperties = string.Empty;
				m_sourceInfos[source] = new List<SourceInfo>();
				m_sourceInfos[source].Add(val);
			}
		}
	}

	private void EnsureSourceInfoListForAllContent()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		foreach (SourceGroup sourceGroup in ParentCase.SourceGroups)
		{
			foreach (Source source in sourceGroup.Sources)
			{
				SourceInfo val = new SourceInfo();
				if (source.IsLocation)
				{
					sharePointSourceId = source.FederationId;
					val.SourceGroupProperties = sourceGroup.SPPropertiesFilter;
				}
				else
				{
					exchangeSourceId = source.FederationId;
					val.SourceGroupProperties = sourceGroup.ExPropertiesFilter;
				}
				val.SourceFederationId = source.FederationId.ToString();
				val.SourceId = source.ContainerId;
				val.SourceGroupId = sourceGroup.ItemId.ToString(CultureInfo.InvariantCulture);
				val.SourceGroupKeywordQuery = sourceGroup.Query;
				if (!m_sourceInfos.ContainsKey(source))
				{
					m_sourceInfos[source] = new List<SourceInfo>();
				}
				m_sourceInfos[source].Add(val);
			}
		}
		foreach (Source source2 in ParentCase.Sources)
		{
			if (!m_sourceInfos.ContainsKey(source2))
			{
				if (source2.IsLocation)
				{
					sharePointSourceId = source2.FederationId;
				}
				else
				{
					exchangeSourceId = source2.FederationId;
				}
				SourceInfo val2 = new SourceInfo();
				val2.SourceFederationId = source2.FederationId.ToString();
				val2.SourceId = source2.ContainerId;
				val2.SourceGroupKeywordQuery = string.Empty;
				val2.SourceGroupId = string.Empty;
				val2.SourceGroupProperties = string.Empty;
				m_sourceInfos[source2] = new List<SourceInfo>();
				m_sourceInfos[source2].Add(val2);
			}
		}
	}
}
