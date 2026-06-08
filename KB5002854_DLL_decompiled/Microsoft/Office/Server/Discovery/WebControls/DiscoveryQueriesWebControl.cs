using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery.WebControls;

[DefaultProperty("Text")]
[ToolboxData("<{0}:DiscoverySourcesWebControl runat=server></{0}:DiscoverySourcesWebControl>")]
public class DiscoveryQueriesWebControl : DiscoveryWebControlBase
{
	[Serializable]
	internal class DisplaySourceInfo
	{
		public string Filter;

		public bool IsMailbox;

		public string Id;

		public DisplaySourceInfo(string id, string filter, bool isMailbox)
		{
			Id = id;
			Filter = filter;
			IsMailbox = isMailbox;
		}
	}

	private SavedSearch m_search;

	private HashSet<int> m_sourceIds;

	private Dictionary<Source, List<SourceInfo>> m_sourceInfos;

	private Guid sharePointSourceId = Guid.Empty;

	private Guid exchangeSourceId = Guid.Empty;

	private Dictionary<Source, List<SourceInfo>> m_friendlySourceInfos;

	private SavedSearch Search
	{
		get
		{
			if (m_search == null && base.ItemId != -1 && m_currentCase != null && !m_currentCase.TryGetSavedSearchById(base.ItemId, out m_search))
			{
				m_search = null;
			}
			return m_search;
		}
	}

	protected override SourceManagementType InitialSourceManagement
	{
		get
		{
			if (Search != null)
			{
				return Search.SourceManagement;
			}
			if (base.DiscoveryType == DiscoveryTypeOption.DlpType)
			{
				return SourceManagementType.SearchEverything;
			}
			return SourceManagementType.AllContent;
		}
	}

	protected override string InitialQuery => string.Empty;

	protected override List<int> InitialSelection
	{
		get
		{
			List<int> list = new List<int>();
			if (Search != null)
			{
				if (Search.SourceManagement == SourceManagementType.Source)
				{
					foreach (int sourceId in Search.SourceIds)
					{
						list.Add(sourceId);
					}
				}
				else if (Search.SourceManagement == SourceManagementType.SourceGroup)
				{
					foreach (int sourceGroupId in Search.SourceGroupIds)
					{
						list.Add(sourceGroupId);
					}
				}
				else if (Search.SourceManagement == SourceManagementType.SearchEverything && Search.SearchEverythingOptions != SearchEverythingOptions.None)
				{
					foreach (SearchEverythingOptions value in Enum.GetValues(typeof(SearchEverythingOptions)))
					{
						if (value != SearchEverythingOptions.None && Search.SearchEverythingOptions.HasFlag(value))
						{
							list.Add((int)value);
						}
					}
				}
			}
			return list;
		}
	}

	protected override double InitialTotalItemCount
	{
		get
		{
			if (Search != null)
			{
				return Search.ItemCount;
			}
			return double.MinValue;
		}
	}

	protected override double InitialTotalSizeCount
	{
		get
		{
			if (Search != null)
			{
				return Search.TotalSize;
			}
			return double.MinValue;
		}
	}

	protected override Guid SharePointSourceId
	{
		get
		{
			EnsureSourceInfoList();
			return sharePointSourceId;
		}
	}

	protected override Guid ExchangeSourceId
	{
		get
		{
			EnsureSourceInfoList();
			return exchangeSourceId;
		}
	}

	protected override string SharePointFilters => string.Empty;

	protected override string SharePointQuery => GenerateSharePointQueryFromSourceInfo(forDisplay: false);

	protected override string SharePointSourcesXml => GenerateSharePointQueryFromSourceInfo(forDisplay: true);

	protected override string ExchangeFilters => string.Empty;

	protected override string ExchangeQuery => BuildExchangeQuery(forDisplay: false);

	protected override string ExchangeQueryForDisplay => BuildExchangeQuery(forDisplay: true);

	protected override Uri ManageSourcesUrl => new Uri(SPUtility.GetWebLayoutsFolder(SPContext.Current.Web) + ((base.DiscoveryType == DiscoveryTypeOption.DlpType) ? "DlpManageQuerySources.aspx" : "ManageQuerySources.aspx"));

	protected override string ManageSourcesLink => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryQueriesAddNewLink;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	protected override string TooManySourcesErrorMessage => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryQueriesTooManySourcesWarning;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	protected override string TableCss => "discovery-query-table";

	protected override string ContainerCss => "queryPickerContainer";

	protected override string NoSourcesSelectedMessage => Utility.GetFormatedResxResourceString(SPContext.Current.Web, "$Resources:dlccore,EDiscoveryNoSourcesSelectedQueries;", ManageSourcesLink);

	protected override bool IncludePreservationStatus => false;

	protected override bool ShowSourceType => false;

	protected override string SourcesAdvancedSearchInfo
	{
		get
		{
			EnsureSourceInfoList();
			Dictionary<string, DisplaySourceInfo> dictionary = new Dictionary<string, DisplaySourceInfo>(m_friendlySourceInfos.Keys.Count);
			if (m_friendlySourceInfos.Count > 0)
			{
				foreach (Source key in m_friendlySourceInfos.Keys)
				{
					if (!dictionary.ContainsKey(key.ContainerId))
					{
						DisplaySourceInfo value = new DisplaySourceInfo(key.DisplayId, GetAdvancedQueryInfoForSource(key), key.IsMailbox);
						dictionary.Add(key.ContainerId, value);
					}
				}
			}
			else
			{
				if (IsSearchEverythingSelected(SearchEverythingOptions.Exchange))
				{
					DisplaySourceInfo displaySourceInfo = new DisplaySourceInfo(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExchangeSearchEverythingSourcePath;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), string.Empty, isMailbox: true);
					dictionary.Add(displaySourceInfo.Id, displaySourceInfo);
				}
				if (IsSearchEverythingSelected(SearchEverythingOptions.Sharepoint))
				{
					DisplaySourceInfo displaySourceInfo2 = new DisplaySourceInfo(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySharepointSearchEverythingSourcePath;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), string.Empty, isMailbox: false);
					dictionary.Add(displaySourceInfo2.Id, displaySourceInfo2);
				}
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Serialize(dictionary);
		}
	}

	protected override bool IncludeSource(Source source)
	{
		switch (base.SourceManagement)
		{
		case SourceManagementType.AllContent:
			return true;
		case SourceManagementType.Source:
			if (Page.IsPostBack)
			{
				return base.SelectedSources.Contains(source.ItemId);
			}
			return Search.SourceIds.Contains(source.ItemId);
		case SourceManagementType.SourceGroup:
			if (m_sourceIds == null)
			{
				IList<int> list = ((!Page.IsPostBack) ? Search.SourceGroupIds : base.SelectedSources);
				m_sourceIds = new HashSet<int>();
				foreach (int item in list)
				{
					if (!m_currentCase.TryGetSourceGroupById(item, out var sourceGroup))
					{
						continue;
					}
					foreach (Source source2 in sourceGroup.Sources)
					{
						m_sourceIds.Add(source2.ItemId);
					}
				}
			}
			return m_sourceIds.Contains(source.ItemId);
		default:
			return false;
		}
	}

	private void EnsureSourceInfoList()
	{
		if (m_sourceInfos == null || m_friendlySourceInfos == null)
		{
			m_sourceInfos = new Dictionary<Source, List<SourceInfo>>();
			m_friendlySourceInfos = new Dictionary<Source, List<SourceInfo>>();
			switch (base.SourceManagement)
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
		using IEnumerator<int> enumerator = base.SelectedSources.GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch ((SearchEverythingOptions)enumerator.Current)
			{
			case SearchEverythingOptions.Exchange:
				exchangeSourceId = DiscoveryHelper.GetExchangeFederationId();
				break;
			case SearchEverythingOptions.Sharepoint:
				sharePointSourceId = Source.LocalSharePointSourceGuid;
				break;
			}
		}
	}

	private bool IsSearchEverythingSelected(SearchEverythingOptions sourceOption)
	{
		bool result = false;
		if (base.SourceManagement == SourceManagementType.SearchEverything)
		{
			foreach (int selectedSource in base.SelectedSources)
			{
				if (selectedSource == (int)sourceOption)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private void EnsureSourceInfoListForAllContent()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected O, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Expected O, but got Unknown
		foreach (SourceGroup sourceGroup in m_currentCase.SourceGroups)
		{
			foreach (Source source in sourceGroup.Sources)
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
				SourceInfo val2 = new SourceInfo();
				if (source.IsLocation)
				{
					string sourceGroupProperties = (val2.SourceGroupProperties = sourceGroup.SPPropertiesFilter);
					val.SourceGroupProperties = sourceGroupProperties;
					sharePointSourceId = source.FederationId;
				}
				else
				{
					string sourceGroupProperties2 = (val2.SourceGroupProperties = sourceGroup.ExPropertiesFilter);
					val.SourceGroupProperties = sourceGroupProperties2;
					exchangeSourceId = source.FederationId;
				}
				string sourceFederationId = (val2.SourceFederationId = source.FederationId.ToString());
				val.SourceFederationId = sourceFederationId;
				val.SourceId = source.ContainerId;
				val2.SourceId = source.DisplayId;
				string sourceGroupId = (val2.SourceGroupId = sourceGroup.ItemId.ToString(CultureInfo.InvariantCulture));
				val.SourceGroupId = sourceGroupId;
				string sourceGroupKeywordQuery = (val2.SourceGroupKeywordQuery = sourceGroup.Query);
				val.SourceGroupKeywordQuery = sourceGroupKeywordQuery;
				if (!m_sourceInfos.ContainsKey(source))
				{
					m_sourceInfos[source] = new List<SourceInfo>();
				}
				if (!m_friendlySourceInfos.ContainsKey(source))
				{
					m_friendlySourceInfos[source] = new List<SourceInfo>();
				}
				m_sourceInfos[source].Add(val);
				m_friendlySourceInfos[source].Add(val2);
			}
		}
		foreach (Source source2 in m_currentCase.Sources)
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
				SourceInfo val3 = new SourceInfo();
				SourceInfo val4 = new SourceInfo();
				string sourceFederationId2 = (val4.SourceFederationId = source2.FederationId.ToString());
				val3.SourceFederationId = sourceFederationId2;
				val3.SourceId = source2.ContainerId;
				val4.SourceId = source2.DisplayId;
				string sourceGroupKeywordQuery2 = (val4.SourceGroupKeywordQuery = string.Empty);
				val3.SourceGroupKeywordQuery = sourceGroupKeywordQuery2;
				string sourceGroupId2 = (val4.SourceGroupId = string.Empty);
				val3.SourceGroupId = sourceGroupId2;
				string sourceGroupProperties3 = (val4.SourceGroupProperties = string.Empty);
				val3.SourceGroupProperties = sourceGroupProperties3;
				m_sourceInfos[source2] = new List<SourceInfo>();
				m_sourceInfos[source2].Add(val3);
				m_friendlySourceInfos[source2] = new List<SourceInfo>();
				m_friendlySourceInfos[source2].Add(val4);
			}
		}
	}

	private void EnsureSourceInfoListForSelectedSources()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		foreach (int selectedSource in base.SelectedSources)
		{
			if (m_currentCase.TryGetSourceById(selectedSource, out var source))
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
				SourceInfo val2 = new SourceInfo();
				val.SourceId = source.ContainerId;
				val2.SourceId = source.DisplayId;
				string sourceFederationId = (val2.SourceFederationId = source.FederationId.ToString());
				val.SourceFederationId = sourceFederationId;
				string sourceGroupKeywordQuery = (val2.SourceGroupKeywordQuery = string.Empty);
				val.SourceGroupKeywordQuery = sourceGroupKeywordQuery;
				string sourceGroupId = (val2.SourceGroupId = string.Empty);
				val.SourceGroupId = sourceGroupId;
				string sourceGroupProperties = (val2.SourceGroupProperties = string.Empty);
				val.SourceGroupProperties = sourceGroupProperties;
				m_sourceInfos[source] = new List<SourceInfo>();
				m_sourceInfos[source].Add(val);
				m_friendlySourceInfos[source] = new List<SourceInfo>();
				m_friendlySourceInfos[source].Add(val2);
			}
		}
	}

	private void EnsureSourceInfoListForSourceGroup()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		foreach (SourceGroup sourceGroup in m_currentCase.SourceGroups)
		{
			if (!base.SelectedSources.Contains(sourceGroup.ItemId))
			{
				continue;
			}
			foreach (Source source in sourceGroup.Sources)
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
				SourceInfo val2 = new SourceInfo();
				if (source.IsLocation)
				{
					sharePointSourceId = source.FederationId;
					string sourceGroupProperties = (val2.SourceGroupProperties = sourceGroup.SPPropertiesFilter);
					val.SourceGroupProperties = sourceGroupProperties;
				}
				else
				{
					exchangeSourceId = source.FederationId;
					string sourceGroupProperties2 = (val2.SourceGroupProperties = sourceGroup.ExPropertiesFilter);
					val.SourceGroupProperties = sourceGroupProperties2;
				}
				string sourceFederationId = (val2.SourceFederationId = source.FederationId.ToString());
				val.SourceFederationId = sourceFederationId;
				val.SourceId = source.ContainerId;
				val2.SourceId = source.DisplayId;
				string sourceGroupId = (val2.SourceGroupId = sourceGroup.ItemId.ToString(CultureInfo.InvariantCulture));
				val.SourceGroupId = sourceGroupId;
				string sourceGroupKeywordQuery = (val2.SourceGroupKeywordQuery = sourceGroup.Query);
				val.SourceGroupKeywordQuery = sourceGroupKeywordQuery;
				if (!m_sourceInfos.ContainsKey(source))
				{
					m_sourceInfos[source] = new List<SourceInfo>();
				}
				if (!m_friendlySourceInfos.ContainsKey(source))
				{
					m_friendlySourceInfos[source] = new List<SourceInfo>();
				}
				m_sourceInfos[source].Add(val);
				m_friendlySourceInfos[source].Add(val2);
			}
		}
	}

	protected override string SourceQuery(Source source)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		EnsureSourceInfoList();
		Sources val = new Sources();
		val.SourceType = (SourceTypes)(!source.IsLocation);
		if (m_sourceInfos.ContainsKey(source))
		{
			foreach (SourceInfo item in m_sourceInfos[source])
			{
				val.AddSource(item);
			}
		}
		if (source.IsLocation)
		{
			DiscoverySearchKQLQueryBuilder val2 = new DiscoverySearchKQLQueryBuilder((string)null, (List<string>)null, (List<string>)null, val.ToXml());
			return val2.GetDiscoverySearchKQLQuery();
		}
		return val.ToXml();
	}

	private string GenerateSharePointQueryFromSourceInfo(bool forDisplay)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		EnsureSourceInfoList();
		Sources val = new Sources();
		val.SourceType = (SourceTypes)0;
		bool flag = IsSearchEverythingSelected(SearchEverythingOptions.Sharepoint);
		if (flag)
		{
			val.SourceFederationId = SharePointSourceId.ToString();
			val.SearchEverything = true;
			if (forDisplay)
			{
				SourceInfo val2 = new SourceInfo();
				val2.SourceId = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySharepointSearchEverythingSourcePath;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				val2.SourceFederationId = val.SourceFederationId;
				val2.SourceGroupKeywordQuery = string.Empty;
				val2.SourceGroupId = string.Empty;
				val2.SourceGroupProperties = string.Empty;
				val.AddSource(val2);
			}
		}
		else
		{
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
		}
		if (val.SourceList.Count > 0 || flag)
		{
			if (forDisplay)
			{
				return val.ToXml();
			}
			DiscoverySearchKQLQueryBuilder val3 = new DiscoverySearchKQLQueryBuilder((string)null, (List<string>)null, (List<string>)null, val.ToXml());
			return val3.GetDiscoverySearchKQLQuery();
		}
		return string.Empty;
	}

	private string BuildExchangeQuery(bool forDisplay)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		EnsureSourceInfoList();
		Sources val = new Sources();
		val.SourceType = (SourceTypes)1;
		bool flag = IsSearchEverythingSelected(SearchEverythingOptions.Exchange);
		if (flag)
		{
			val.SourceFederationId = ExchangeSourceId.ToString();
			val.SearchEverything = true;
			if (forDisplay)
			{
				SourceInfo val2 = new SourceInfo();
				val2.SourceId = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExchangeSearchEverythingSourcePath;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				val2.SourceFederationId = val.SourceFederationId;
				val2.SourceGroupKeywordQuery = string.Empty;
				val2.SourceGroupId = string.Empty;
				val2.SourceGroupProperties = string.Empty;
				val.AddSource(val2);
			}
		}
		else
		{
			Dictionary<Source, List<SourceInfo>> dictionary = (forDisplay ? m_friendlySourceInfos : m_sourceInfos);
			foreach (Source key in dictionary.Keys)
			{
				if (!key.IsMailbox)
				{
					continue;
				}
				foreach (SourceInfo item in dictionary[key])
				{
					val.AddSource(item);
				}
			}
		}
		if (val.SourceList.Count > 0 || (flag && ExchangeSourceId != Guid.Empty))
		{
			return val.ToXml();
		}
		return string.Empty;
	}

	private string GetAdvancedQueryInfoForSource(Source source)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		Sources val = new Sources();
		foreach (SourceInfo item in m_friendlySourceInfos[source])
		{
			val.AddSource(item);
		}
		DiscoverySearchKQLQueryBuilder val2 = new DiscoverySearchKQLQueryBuilder(string.Empty, (List<string>)null, (List<string>)null, val.ToXml());
		return val2.GetDiscoverySearchKQLQuery(true);
	}
}
