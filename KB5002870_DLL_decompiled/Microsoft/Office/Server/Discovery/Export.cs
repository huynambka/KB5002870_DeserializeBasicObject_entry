using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Discovery.Internal;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery;

[ClientCallableType(ServerTypeId = "A0C1EA79-9E20-4F8E-96B7-B18956A5CFFB", FactoryType = typeof(DiscoveryObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class Export
{
	private class ExportSourceInfo
	{
		public bool IsMailbox { get; private set; }

		public bool IsLocation { get; private set; }

		public bool IsMembershipGroup { get; private set; }

		public Guid FederationId { get; private set; }

		public string DisplayId { get; private set; }

		public string ContainerId { get; private set; }

		public string Name { get; private set; }

		public int ItemId { get; private set; }

		public SourceType SourceType { get; private set; }

		public IList<Custodian> Custodians { get; private set; }

		public bool IsSearchEverything { get; set; }

		public ExportSourceInfo(Source source)
		{
			FederationId = source.FederationId;
			DisplayId = source.DisplayId;
			ContainerId = source.ContainerId;
			Name = source.Name;
			SourceType = source.SourceType;
			IsMembershipGroup = source.IsMembershipGroup;
			IsMailbox = source.IsMailbox;
			IsLocation = source.IsLocation;
			Custodians = source.Custodians;
			ItemId = source.ItemId;
		}

		public ExportSourceInfo(SourceValidation memberSourceValidation, ExportSourceInfo parentGroupSource)
		{
			if (!parentGroupSource.IsMembershipGroup)
			{
				throw new ArgumentException("!parentGroupSource.IsMembershipGroup");
			}
			FederationId = memberSourceValidation.FederationId;
			DisplayId = memberSourceValidation.DisplayId;
			ContainerId = memberSourceValidation.ContainerId;
			Name = memberSourceValidation.Title;
			SourceType = memberSourceValidation.SourceType;
			IsMembershipGroup = memberSourceValidation.IsMembershipGroup;
			IsMailbox = parentGroupSource.IsMailbox;
			IsLocation = parentGroupSource.IsLocation;
			Custodians = parentGroupSource.Custodians;
			ItemId = 0;
		}

		public ExportSourceInfo(Guid federationId, string displayId, string containerId, string name, SourceType sourceType, bool isMembershipGroup, bool isMailbox, bool isLocation, IList<Custodian> custodians, int itemId)
		{
			FederationId = federationId;
			DisplayId = displayId;
			ContainerId = containerId;
			Name = name;
			SourceType = sourceType;
			IsMembershipGroup = isMembershipGroup;
			IsMailbox = isMailbox;
			IsLocation = isLocation;
			Custodians = custodians;
			ItemId = itemId;
		}
	}

	private const string ExportContentFileName = "Export.xml";

	private const string DownloadManagerAppName = "DiscoveryDownloadManager.application";

	private const string LayoutsRelativeFolder = "ddm";

	private const string UrlQueryProp = "url";

	private const string ListIdQueryProp = "listId";

	private const string ItemIdQueryProp = "itemId";

	private const string DownloadQueryProp = "download";

	private const string SourceIdsQueryProp = "sourceIds";

	private const string ErrorsOnlyQueryProp = "errorsOnly";

	internal const int SOFT_MAX_SP_SOURCES = 100;

	internal const int SOFT_MAX_EX_SOURCES = 1500;

	internal const int HARD_MAX_SP_SOURCES = 100;

	internal const int HARD_MAX_EX_SOURCES = 1500;

	private const string CaseNameNodeName = "CaseName";

	private const string CaseIdNodeName = "CaseId";

	private const string CaseUrlNodeName = "CaseURL";

	private const string ExportUrlNodeName = "ExportURL";

	private const string ExportNameNodeName = "ExportName";

	private const string ExportIdNodeName = "ExportId";

	private const string ExportNodeName = "Export";

	private const string MetadataNodeName = "Metadata";

	private const string ExportStructureNodeName = "RemoveDuplicates";

	private const string RemoveRmsNodeName = "RemoveRms";

	private const string IncludeVersionsNodeName = "IncludeVersions";

	private const string IncludeUncrawlableContent = "IncludeUncrawlableContent";

	private const string EstimatedSizeNodeName = "EstimatedSize";

	private const string EstimatedItemsNodeName = "EstimatedItems";

	private const string QueryFilterNodeName = "QueryFilter";

	private const string SourcesNodeName = "Sources";

	private const string SourceNodeName = "Source";

	private const string SourceNameNodeName = "Name";

	private const string ServerSourceIdNodeName = "ServerSourceId";

	private const string CustodiansNodeName = "Custodians";

	private const string CustodianNodeName = "Custodian";

	private const string CustodianNameNodeName = "Name";

	private const string CustodianIdNodeName = "Id";

	private const string IdNodeName = "Id";

	private const string SourceFilterNodeName = "SourceFilter";

	private const string TypeNodeName = "Type";

	private const string SearchEverythingNodeName = "SearchEverything";

	private const string IsSPONodeName = "IsSPO";

	private const string EndPointNodeName = "Endpoint";

	private const string XmlNameSpaceAttribute = "xmlns";

	private const string ExportConfigSchemaNameSpace = "http://schemas.microsoft.com/Discovery/ExportConfigSchema";

	private Case m_parentCase;

	private SPListItem m_exportItem;

	private ExportStatus? m_lastExportStatus = null;

	private string m_exportContent;

	private string m_sharePointSearch;

	private string m_exchangeSources;

	private Guid m_sharePointSourceId;

	private Guid m_exchangeSourceId;

	public string DownloadLink => DownloadLinkBuilder(isDownload: true);

	public string ResultLink => DownloadLinkBuilder(isDownload: false);

	internal Case ParentCase
	{
		get
		{
			if (m_parentCase == null)
			{
				m_parentCase = new Case(m_exportItem.Web);
			}
			return m_parentCase;
		}
	}

	public string Name
	{
		get
		{
			return m_exportItem[DlcFieldIds.EDiscoveryName] as string;
		}
		set
		{
			m_exportItem[DlcFieldIds.EDiscoveryName] = value;
		}
	}

	public bool ExportStructure
	{
		get
		{
			if (m_exportItem[DlcFieldIds.EDiscoveryExportStructure] != null)
			{
				return (bool)m_exportItem[DlcFieldIds.EDiscoveryExportStructure];
			}
			return false;
		}
		internal set
		{
			m_exportItem[DlcFieldIds.EDiscoveryExportStructure] = value;
		}
	}

	public bool RightsManagement
	{
		get
		{
			if (m_exportItem[DlcFieldIds.EDiscoveryRightsManagement] != null)
			{
				return (bool)m_exportItem[DlcFieldIds.EDiscoveryRightsManagement];
			}
			return false;
		}
		internal set
		{
			m_exportItem[DlcFieldIds.EDiscoveryRightsManagement] = value;
		}
	}

	public bool IncludeVersions
	{
		get
		{
			if (m_exportItem[DlcFieldIds.EDiscoveryVersions] != null)
			{
				return (bool)m_exportItem[DlcFieldIds.EDiscoveryVersions];
			}
			return false;
		}
		internal set
		{
			m_exportItem[DlcFieldIds.EDiscoveryVersions] = value;
		}
	}

	public bool IncludeNonSearchableItems
	{
		get
		{
			if (m_exportItem[DlcFieldIds.EDiscoveryNonSearchableItems] != null)
			{
				return (bool)m_exportItem[DlcFieldIds.EDiscoveryNonSearchableItems];
			}
			return false;
		}
		internal set
		{
			m_exportItem[DlcFieldIds.EDiscoveryNonSearchableItems] = value;
		}
	}

	public double EstimatedItems
	{
		get
		{
			if (m_exportItem[DlcFieldIds.EDiscoveryItems] != null)
			{
				return (double)m_exportItem[DlcFieldIds.EDiscoveryItems];
			}
			return 0.0;
		}
		internal set
		{
			m_exportItem[DlcFieldIds.EDiscoveryItems] = value;
		}
	}

	public double EstimatedSize
	{
		get
		{
			if (m_exportItem[DlcFieldIds.EDiscoverySize] != null)
			{
				return (double)m_exportItem[DlcFieldIds.EDiscoverySize];
			}
			return 0.0;
		}
		internal set
		{
			m_exportItem[DlcFieldIds.EDiscoverySize] = value;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ExportStatus Status
	{
		get
		{
			ExportStatus result = ExportStatus.NotStarted;
			if (m_exportItem[DlcFieldIds.EDiscoveryRawStatus] != null)
			{
				result = (ExportStatus)m_exportItem[DlcFieldIds.EDiscoveryRawStatus];
			}
			return result;
		}
		set
		{
			if (!m_lastExportStatus.HasValue)
			{
				if (m_exportItem[DlcFieldIds.EDiscoveryRawStatus] == null)
				{
					m_lastExportStatus = null;
				}
				else
				{
					m_lastExportStatus = (ExportStatus)m_exportItem[DlcFieldIds.EDiscoveryRawStatus];
				}
			}
			m_exportItem[DlcFieldIds.EDiscoveryRawStatus] = (int)value;
			m_exportItem[DlcFieldIds.EDiscoveryExportStatus] = GetExportStatusAsString(value, m_exportItem.Web.Language);
		}
	}

	internal string StatusAsString => (string)m_exportItem[DlcFieldIds.EDiscoveryExportStatus];

	public string CanonicalId => DiscoveryObjectFactory.CreateObjectId(this);

	internal SPListItem Item => m_exportItem;

	internal int ItemId => ((SPItem)m_exportItem).ID;

	internal string SharePointQuery
	{
		get
		{
			GetExportContent();
			return m_sharePointSearch;
		}
	}

	internal Guid SharePointSourceId
	{
		get
		{
			GetExportContent();
			return m_sharePointSourceId;
		}
	}

	internal string ExchangeSourceInfo
	{
		get
		{
			GetExportContent();
			return m_exchangeSources;
		}
	}

	internal Guid ExchangeSourceId
	{
		get
		{
			GetExportContent();
			return m_exchangeSourceId;
		}
	}

	internal event EventHandler<EventArgs> Created;

	internal event EventHandler<EventArgs> Deleted;

	internal Export(SPListItem item, Case parentCase)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (!Case.IsValidFeature(item))
		{
			throw new ArgumentException("item.ParentList");
		}
		SPContentTypeId contentTypeId = item.ContentTypeId;
		if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.Export))
		{
			throw new ArgumentException("item.ContentTypeId");
		}
		m_exportItem = item;
		m_parentCase = parentCase;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Export(SPListItem item)
		: this(item, GetParentCase(item))
	{
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Update()
	{
		bool flag = false;
		if (((SPItem)m_exportItem).ID == 0)
		{
			flag = true;
			SPFieldLookupValueCollection queryLookupTyped = GetQueryLookupTyped();
			if (((List<SPFieldLookupValue>)(object)queryLookupTyped).Count == 0)
			{
				throw new DiscoveryException("Must populate searches before creating a new export");
			}
			((SPItem)m_exportItem).Update();
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			byte[] bytes = uTF8Encoding.GetBytes(GetExportContent());
			m_exportItem.Attachments.Add("Export.xml", bytes);
		}
		((SPItem)m_exportItem).Update();
		if (flag && this.Created != null)
		{
			this.Created(this, new EventArgs());
		}
		if (m_parentCase != null && m_lastExportStatus != Status && (m_lastExportStatus.HasValue || flag))
		{
			CaseStatistics caseStatistics = m_parentCase.CaseStatistics;
			if (m_lastExportStatus.HasValue)
			{
				caseStatistics.DecrementExportStatusCount(m_lastExportStatus.Value);
			}
			caseStatistics.IncrementExportStatusCount(Status);
		}
	}

	private string DownloadLinkBuilder(bool isDownload)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}?{3}={4}&{5}={6}&{7}={8}&{9}={10}", SPUrlUtility.CombineUrl(ParentCase.CaseWeb.Site.Url, SPUrlUtility.CombineUrl(SPUtility.GetLayoutsFolder(ParentCase.CaseWeb.Site), "ddm")), ParentCase.CaseWeb.Language.ToString(CultureInfo.InvariantCulture), "DiscoveryDownloadManager.application", "url", SPEncode.UrlEncodeAsUrl(ParentCase.CaseWeb.Url), "listId", SPEncode.UrlEncodeAsUrl(m_exportItem.ParentList.ID.ToString()), "itemId", ItemId.ToString(CultureInfo.InvariantCulture), "download", isDownload.ToString());
	}

	internal static string InMemoryDownloadLink(Case currentCase, string selectedSourceIds)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}?{3}={4}&{5}={6}&{7}={8}&{9}={10}", SPUrlUtility.CombineUrl(currentCase.CaseWeb.Site.Url, SPUrlUtility.CombineUrl(SPUtility.GetLayoutsFolder(currentCase.CaseWeb.Site), "ddm")), currentCase.CaseWeb.Language.ToString(CultureInfo.InvariantCulture), "DiscoveryDownloadManager.application", "url", SPEncode.UrlEncodeAsUrl(currentCase.CaseWeb.Url), "sourceIds", selectedSourceIds, "download", true.ToString(), "errorsOnly", true.ToString());
	}

	public void AddSearch(SavedSearch search)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (search == null)
		{
			throw new ArgumentException("search");
		}
		SPFieldLookupValueCollection queryLookupTyped = GetQueryLookupTyped();
		((List<SPFieldLookupValue>)(object)queryLookupTyped).Add(new SPFieldLookupValue(((SPItem)search.Item).ID, search.Name));
		m_exportItem[DlcFieldIds.EDiscoveryQueryLookup] = queryLookupTyped;
		m_sharePointSearch = string.Empty;
		m_exportContent = null;
	}

	public void Delete()
	{
		((SPItem)m_exportItem).Delete();
		if (this.Deleted != null)
		{
			this.Deleted(this, new EventArgs());
		}
	}

	internal SPFieldLookupValueCollection GetQueryLookupTyped()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		object obj = m_exportItem[DlcFieldIds.EDiscoveryQueryLookup];
		SPFieldLookupValueCollection val = (SPFieldLookupValueCollection)((obj is SPFieldLookupValueCollection) ? obj : null);
		if (val == null)
		{
			string text = m_exportItem[DlcFieldIds.EDiscoveryQueryLookup] as string;
			val = (string.IsNullOrEmpty(text) ? new SPFieldLookupValueCollection() : new SPFieldLookupValueCollection(text));
		}
		return val;
	}

	private static string GetExportStatusAsString(ExportStatus status, uint locale)
	{
		return status switch
		{
			ExportStatus.NotStarted => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryDownloadNotStarted;", (string)null, locale), 
			ExportStatus.Started => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryDownloadStarted;", (string)null, locale), 
			ExportStatus.Complete => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryDownloadComplete;", (string)null, locale), 
			ExportStatus.Failed => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryDownloadFailed;", (string)null, locale), 
			_ => throw new ArgumentException("status"), 
		};
	}

	internal bool PopulateSizeAndItemCountsViaSearch()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		SearchExecutor val = new SearchExecutor();
		KeywordQuery val2 = null;
		KeywordQuery val3 = null;
		Dictionary<string, ResultTableCollection> resultDictionary = null;
		Dictionary<string, Query> dictionary = new Dictionary<string, Query>();
		try
		{
			if (!SharePointSourceId.Equals(Guid.Empty))
			{
				val2 = new KeywordQuery(SPContext.Current.Site);
				((Query)val2).QueryText = SharePointQuery;
				((Query)val2).RowLimit = 1;
				val2.Refiners = "Size";
				((Query)val2).SourceId = SharePointSourceId;
				((Query)val2).TrimDuplicates = false;
				DiscoveryHelper.PopulateDiscoveryQueryDefaults(val2);
				dictionary.Add(((Query)val2).SourceId.ToString(), (Query)(object)val2);
			}
			if (!ExchangeSourceId.Equals(Guid.Empty))
			{
				val3 = new KeywordQuery(SPContext.Current.Site);
				((Query)val3).QueryText = string.Empty;
				((Query)val3).RowLimit = 1;
				((Query)val3).SourceId = ExchangeSourceId;
				((Query)val3).Properties["Discovery_Sources"] = ExchangeSourceInfo;
				DiscoveryHelper.PopulateDiscoveryQueryDefaults(val3);
				Utility.SetExchangeSettings(val3);
				dictionary.Add(((Query)val3).SourceId.ToString(), (Query)(object)val3);
			}
			resultDictionary = val.ExecuteQueries(dictionary, false);
		}
		catch (CommunicationException)
		{
		}
		finally
		{
			if (val2 != null)
			{
				((Query)val2).Dispose();
			}
			if (val3 != null)
			{
				((Query)val3).Dispose();
			}
		}
		DiscoveryHelper.GetStatisticsFromResultsCollection(resultDictionary, SharePointSourceId, ExchangeSourceId, out var count, out var size);
		EstimatedItems = count;
		EstimatedSize = (double)size / 1048576.0;
		return true;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string GetExportContent()
	{
		return GetExportContent(null);
	}

	internal string GetExportContent(SavedSearch inMemorySearch)
	{
		if (m_exportContent == null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.AppendChild(xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null));
			XmlNode xmlNode = xmlDocument.CreateElement("Export");
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("xmlns");
			xmlAttribute.Value = "http://schemas.microsoft.com/Discovery/ExportConfigSchema";
			xmlNode.Attributes.Append(xmlAttribute);
			xmlDocument.AppendChild(xmlNode);
			XmlNode xmlNode2 = xmlDocument.CreateElement("Metadata");
			XmlNode xmlNode3 = xmlDocument.CreateElement("CaseName");
			xmlNode3.InnerText = ParentCase.CaseWeb.Title;
			xmlNode2.AppendChild(xmlNode3);
			XmlNode xmlNode4 = xmlDocument.CreateElement("CaseId");
			xmlNode4.InnerText = ParentCase.Id.ToString();
			xmlNode2.AppendChild(xmlNode4);
			XmlNode xmlNode5 = xmlDocument.CreateElement("CaseURL");
			xmlNode5.InnerText = ParentCase.CaseWeb.Url;
			xmlNode2.AppendChild(xmlNode5);
			XmlNode xmlNode6 = xmlDocument.CreateElement("ExportURL");
			string text = null;
			if (m_exportItem.ContentType != null)
			{
				text = m_exportItem.ContentType.DisplayFormUrl;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = m_exportItem.ParentList.Forms[(PAGETYPE)4].Url;
			}
			text = string.Format(CultureInfo.InvariantCulture, "{0}?ID={1}&List={2}&Web={3}", SPUrlUtility.CombineUrl(ParentCase.CaseWeb.Url, text), ((SPItem)m_exportItem).ID.ToString(CultureInfo.InvariantCulture), m_exportItem.ParentList.ID.ToString(), m_exportItem.ParentList.ParentWeb.ID.ToString());
			xmlNode6.InnerText = text;
			xmlNode2.AppendChild(xmlNode6);
			XmlNode xmlNode7 = xmlDocument.CreateElement("ExportName");
			xmlNode7.InnerText = Name.ToString();
			xmlNode2.AppendChild(xmlNode7);
			XmlNode xmlNode8 = xmlDocument.CreateElement("ExportId");
			xmlNode8.InnerText = ItemId.ToString(CultureInfo.InvariantCulture);
			xmlNode2.AppendChild(xmlNode8);
			XmlNode xmlNode9 = xmlDocument.CreateElement("RemoveDuplicates");
			xmlNode9.InnerText = ExportStructure.ToString().ToLowerInvariant();
			xmlNode2.AppendChild(xmlNode9);
			XmlNode xmlNode10 = xmlDocument.CreateElement("RemoveRms");
			xmlNode10.InnerText = RightsManagement.ToString().ToLowerInvariant();
			xmlNode2.AppendChild(xmlNode10);
			XmlNode xmlNode11 = xmlDocument.CreateElement("IncludeVersions");
			xmlNode11.InnerText = IncludeVersions.ToString().ToLowerInvariant();
			xmlNode2.AppendChild(xmlNode11);
			XmlNode xmlNode12 = xmlDocument.CreateElement("IncludeUncrawlableContent");
			xmlNode12.InnerText = IncludeNonSearchableItems.ToString().ToLowerInvariant();
			xmlNode2.AppendChild(xmlNode12);
			XmlNode xmlNode13 = xmlDocument.CreateElement("EstimatedItems");
			xmlNode13.InnerText = EstimatedItems.ToString("f0", CultureInfo.InvariantCulture);
			xmlNode2.AppendChild(xmlNode13);
			XmlNode xmlNode14 = xmlDocument.CreateElement("EstimatedSize");
			xmlNode14.InnerText = EstimatedSize.ToString(CultureInfo.InvariantCulture);
			xmlNode2.AppendChild(xmlNode14);
			xmlNode.AppendChild(xmlNode2);
			xmlNode.AppendChild(GetSourcesNode(xmlDocument, inMemorySearch));
			m_exportContent = xmlDocument.OuterXml;
		}
		return m_exportContent;
	}

	private void PrepareDataForSourcesNode(Dictionary<string, Dictionary<SavedSearch, HashSet<SourceGroup>>> sourceQueryConfig, Dictionary<string, ExportSourceInfo> exportSourceInfoMap, Dictionary<string, List<ExportSourceInfo>> expandedGroupMembership, SavedSearch search)
	{
		switch (search.SourceManagement)
		{
		case SourceManagementType.Source:
			if (search.SourceManagement != SourceManagementType.Source)
			{
				break;
			}
			{
				foreach (int sourceId in search.SourceIds)
				{
					if (ParentCase.TryGetSourceById(sourceId, out var source))
					{
						SetupExportContentForSource(sourceQueryConfig, exportSourceInfoMap, expandedGroupMembership, search, source, null);
					}
				}
				break;
			}
		case SourceManagementType.AllContent:
			foreach (SourceGroup sourceGroup2 in ParentCase.SourceGroups)
			{
				SetupExportContentForSourceGroup(sourceQueryConfig, exportSourceInfoMap, expandedGroupMembership, search, sourceGroup2);
			}
			{
				foreach (Source source2 in ParentCase.Sources)
				{
					SetupExportContentForSource(sourceQueryConfig, exportSourceInfoMap, expandedGroupMembership, search, source2, null);
				}
				break;
			}
		case SourceManagementType.SourceGroup:
		{
			foreach (int sourceGroupId in search.SourceGroupIds)
			{
				if (ParentCase.TryGetSourceGroupById(sourceGroupId, out var sourceGroup))
				{
					SetupExportContentForSourceGroup(sourceQueryConfig, exportSourceInfoMap, expandedGroupMembership, search, sourceGroup);
				}
			}
			break;
		}
		case SourceManagementType.SearchEverything:
			if (search.SearchEverythingOptions.HasFlag(SearchEverythingOptions.Sharepoint))
			{
				SetupExportContentForSearchEverything(sourceQueryConfig, exportSourceInfoMap, expandedGroupMembership, search);
			}
			break;
		}
	}

	private XmlNode GetSourcesNode(XmlDocument doc, SavedSearch inMemorySearch)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		string text = string.Empty;
		Dictionary<string, Dictionary<SavedSearch, HashSet<SourceGroup>>> dictionary = new Dictionary<string, Dictionary<SavedSearch, HashSet<SourceGroup>>>();
		Dictionary<string, ExportSourceInfo> dictionary2 = new Dictionary<string, ExportSourceInfo>();
		Dictionary<string, List<ExportSourceInfo>> expandedGroupMembership = new Dictionary<string, List<ExportSourceInfo>>();
		if (inMemorySearch != null)
		{
			PrepareDataForSourcesNode(dictionary, dictionary2, expandedGroupMembership, inMemorySearch);
		}
		foreach (SPFieldLookupValue item in (List<SPFieldLookupValue>)(object)GetQueryLookupTyped())
		{
			if (ParentCase.TryGetSavedSearchById(item.LookupId, out var savedSearch))
			{
				PrepareDataForSourcesNode(dictionary, dictionary2, expandedGroupMembership, savedSearch);
			}
		}
		XmlNode xmlNode = doc.CreateElement("Sources");
		List<string> list = new List<string>();
		m_sharePointSourceId = Guid.Empty;
		m_exchangeSourceId = Guid.Empty;
		Sources val = new Sources();
		val.SourceType = (SourceTypes)1;
		foreach (string key in dictionary.Keys)
		{
			ExportSourceInfo exportSourceInfo = dictionary2[key];
			if (exportSourceInfo.IsMailbox && string.IsNullOrEmpty(text))
			{
				SourceValidation sourceValidation = Source.ValidateMailbox(ParentCase, exportSourceInfo.DisplayId);
				if (sourceValidation.IsValid)
				{
					text = sourceValidation.ExternalEndPoint;
				}
			}
			xmlNode.AppendChild(BuildSourceNode(exportSourceInfo, dictionary[key], doc, text, out var sourceFilter));
			if (exportSourceInfo.IsMailbox)
			{
				m_exchangeSourceId = exportSourceInfo.FederationId;
				SourceInfo val2 = new SourceInfo();
				val2.SourceFederationId = exportSourceInfo.FederationId.ToString();
				val2.SourceId = exportSourceInfo.ContainerId;
				val2.SourceGroupProperties = sourceFilter;
				val.AddSource(val2);
			}
			else
			{
				list.Add(sourceFilter);
				m_sharePointSourceId = exportSourceInfo.FederationId;
			}
		}
		m_sharePointSearch = DiscoverySearchKQLQueryBuilder.ConcatenateQueries(list);
		m_exchangeSources = val.ToXml();
		return xmlNode;
	}

	private static Case GetParentCase(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return new Case(item.Web);
	}

	private void SetupExportContentForSourceGroup(Dictionary<string, Dictionary<SavedSearch, HashSet<SourceGroup>>> sourceQueryConfig, Dictionary<string, ExportSourceInfo> exportSourceInfoMap, Dictionary<string, List<ExportSourceInfo>> expandedGroupMembership, SavedSearch search, SourceGroup sourceGroup)
	{
		foreach (Source source in sourceGroup.Sources)
		{
			SetupExportContentForSource(sourceQueryConfig, exportSourceInfoMap, expandedGroupMembership, search, source, sourceGroup);
		}
	}

	private static string GetSourceTypeAsString(SourceType sourceType)
	{
		switch (sourceType)
		{
		case SourceType.SharePointLegacy:
		case SourceType.SharePoint15:
			return "SharePoint";
		case SourceType.Exchange:
			return "Exchange";
		case SourceType.FileShare:
			return "FileShare";
		default:
			return sourceType.ToString("G");
		}
	}

	private static XmlNode BuildSourceNode(ExportSourceInfo exportSourceInfo, Dictionary<SavedSearch, HashSet<SourceGroup>> searches, XmlDocument doc, string endPoint, out string sourceFilter)
	{
		XmlNode xmlNode = doc.CreateElement("Source");
		XmlNode xmlNode2 = doc.CreateElement("Id");
		if (exportSourceInfo.IsMailbox)
		{
			xmlNode2.InnerText = exportSourceInfo.DisplayId + ';' + exportSourceInfo.ContainerId;
		}
		else
		{
			xmlNode2.InnerText = exportSourceInfo.ContainerId;
		}
		xmlNode.AppendChild(xmlNode2);
		XmlNode xmlNode3 = doc.CreateElement("Name");
		xmlNode3.InnerText = exportSourceInfo.Name;
		xmlNode.AppendChild(xmlNode3);
		XmlNode xmlNode4 = doc.CreateElement("ServerSourceId");
		xmlNode4.InnerText = exportSourceInfo.ItemId.ToString(CultureInfo.InvariantCulture);
		xmlNode.AppendChild(xmlNode4);
		XmlNode xmlNode5 = doc.CreateElement("SourceFilter");
		sourceFilter = BuildFilterString(exportSourceInfo, searches);
		xmlNode5.InnerText = sourceFilter;
		xmlNode.AppendChild(xmlNode5);
		XmlNode xmlNode6 = doc.CreateElement("Type");
		xmlNode6.InnerText = GetSourceTypeAsString(exportSourceInfo.SourceType);
		xmlNode.AppendChild(xmlNode6);
		if (exportSourceInfo.IsMailbox)
		{
			XmlNode xmlNode7 = doc.CreateElement("Endpoint");
			xmlNode7.InnerText = endPoint;
			xmlNode.AppendChild(xmlNode7);
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EDiscoverySearchEverythingSharePointExport))
		{
			XmlNode xmlNode8 = doc.CreateElement("SearchEverything");
			xmlNode8.InnerText = exportSourceInfo.IsSearchEverything.ToString().ToLowerInvariant();
			xmlNode.AppendChild(xmlNode8);
			XmlNode xmlNode9 = doc.CreateElement("IsSPO");
			xmlNode9.InnerText = SPGlobal.IsSPO.ToString().ToLowerInvariant();
			xmlNode.AppendChild(xmlNode9);
		}
		XmlNode xmlNode10 = doc.CreateElement("Custodians");
		foreach (Custodian custodian in exportSourceInfo.Custodians)
		{
			XmlNode xmlNode11 = doc.CreateElement("Custodian");
			XmlNode xmlNode12 = doc.CreateElement("Name");
			xmlNode12.InnerText = custodian.Name;
			xmlNode11.AppendChild(xmlNode12);
			XmlNode xmlNode13 = doc.CreateElement("Id");
			xmlNode13.InnerText = custodian.Id.ToString(CultureInfo.InvariantCulture);
			xmlNode11.AppendChild(xmlNode13);
			xmlNode10.AppendChild(xmlNode11);
		}
		xmlNode.AppendChild(xmlNode10);
		return xmlNode;
	}

	private static string BuildFilterString(ExportSourceInfo exportSourceInfo, Dictionary<SavedSearch, HashSet<SourceGroup>> searches)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		List<string> list = new List<string>();
		foreach (SavedSearch key in searches.Keys)
		{
			Sources val = new Sources();
			val.SourceType = (SourceTypes)(!exportSourceInfo.IsLocation);
			if (key.SourceManagement == SourceManagementType.SearchEverything)
			{
				val.SourceFederationId = exportSourceInfo.FederationId.ToString();
				val.SearchEverything = true;
			}
			else if (key.SourceManagement == SourceManagementType.Source || searches[key].Count == 0)
			{
				SourceInfo val2 = new SourceInfo();
				val2.SourceFederationId = exportSourceInfo.FederationId.ToString();
				val2.SourceFederationEndPoint = string.Empty;
				if (exportSourceInfo.IsLocation)
				{
					val2.SourceId = exportSourceInfo.ContainerId;
				}
				val.AddSource(val2);
			}
			else
			{
				foreach (SourceGroup item in searches[key])
				{
					SourceInfo val3 = new SourceInfo();
					val3.SourceFederationId = exportSourceInfo.FederationId.ToString();
					val3.SourceFederationEndPoint = string.Empty;
					if (exportSourceInfo.IsLocation)
					{
						val3.SourceId = exportSourceInfo.ContainerId;
						val3.SourceGroupProperties = item.SPPropertiesFilter;
					}
					else
					{
						val3.SourceGroupProperties = item.ExPropertiesFilter;
					}
					val3.SourceGroupId = item.ItemId.ToString(CultureInfo.InvariantCulture);
					val3.SourceGroupKeywordQuery = item.Query;
					val.AddSource(val3);
				}
			}
			List<string> refiners = new List<string>();
			List<string> properties = new List<string>();
			if (exportSourceInfo.IsLocation)
			{
				DiscoveryHelper.AppendToRefinersList(key.SPRefinements, ref refiners, useDisplayValue: true);
				DiscoveryHelper.AppendToPropertiesList(key.SPFilters, ref properties);
			}
			else
			{
				DiscoveryHelper.AppendToRefinersList(key.EXRefinements, ref refiners);
				DiscoveryHelper.AppendToPropertiesList(key.EXFilters, ref properties);
			}
			string text = val.ToXml();
			DiscoverySearchKQLQueryBuilder val4 = new DiscoverySearchKQLQueryBuilder(key.Query, properties, refiners, text);
			list.Add(val4.GetDiscoverySearchKQLQuery());
		}
		return DiscoverySearchKQLQueryBuilder.ConcatenateQueries(list);
	}

	private void SetupExportContentForSearchEverything(Dictionary<string, Dictionary<SavedSearch, HashSet<SourceGroup>>> sourceQueryConfig, Dictionary<string, ExportSourceInfo> exportSourceInfoMap, Dictionary<string, List<ExportSourceInfo>> expandedGroupMembership, SavedSearch search)
	{
		List<ExportSourceInfo> list = new List<ExportSourceInfo>();
		string localizedString = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySearchEverythingSharePointSourceName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		string localizedString2 = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySearchEverythingFileShareSourceName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		ExportSourceInfo exportSourceInfo = new ExportSourceInfo(Source.LocalSharePointSourceGuid, localizedString, localizedString, localizedString, SourceType.SharePoint15, isMembershipGroup: false, isMailbox: false, isLocation: true, new List<Custodian>(), 0);
		exportSourceInfo.IsSearchEverything = true;
		list.Add(exportSourceInfo);
		if (!SPGlobal.IsSPO)
		{
			ExportSourceInfo exportSourceInfo2 = new ExportSourceInfo(Source.LocalSharePointSourceGuid, localizedString2, localizedString2, localizedString2, SourceType.FileShare, isMembershipGroup: false, isMailbox: false, isLocation: true, new List<Custodian>(), 0);
			exportSourceInfo2.IsSearchEverything = true;
			list.Add(exportSourceInfo2);
		}
		foreach (ExportSourceInfo item in list)
		{
			SetupExportContentForSource(sourceQueryConfig, exportSourceInfoMap, expandedGroupMembership, search, item, null);
		}
	}

	private void SetupExportContentForSource(Dictionary<string, Dictionary<SavedSearch, HashSet<SourceGroup>>> sourceQueryConfig, Dictionary<string, ExportSourceInfo> exportSourceInfoMap, Dictionary<string, List<ExportSourceInfo>> expandedGroupMembership, SavedSearch search, Source source, SourceGroup sourceGroup)
	{
		ExportSourceInfo exportSourceInfo = new ExportSourceInfo(source);
		SetupExportContentForSource(sourceQueryConfig, exportSourceInfoMap, expandedGroupMembership, search, exportSourceInfo, sourceGroup);
	}

	private void SetupExportContentForSource(Dictionary<string, Dictionary<SavedSearch, HashSet<SourceGroup>>> sourceQueryConfig, Dictionary<string, ExportSourceInfo> exportSourceInfoMap, Dictionary<string, List<ExportSourceInfo>> expandedGroupMembership, SavedSearch search, ExportSourceInfo exportSourceInfo, SourceGroup sourceGroup)
	{
		AddToExportSourceInfoMap(exportSourceInfoMap, exportSourceInfo);
		if (exportSourceInfo.IsMembershipGroup)
		{
			List<ExportSourceInfo> groupMembers = GetGroupMembers(expandedGroupMembership, exportSourceInfo);
			{
				foreach (ExportSourceInfo item in groupMembers)
				{
					AddToExportSourceInfoMap(exportSourceInfoMap, item);
					AddToSourceQueryConfig(sourceQueryConfig, item.DisplayId, search, sourceGroup);
				}
				return;
			}
		}
		AddToSourceQueryConfig(sourceQueryConfig, exportSourceInfo.DisplayId, search, sourceGroup);
	}

	private static void AddToSourceQueryConfig(Dictionary<string, Dictionary<SavedSearch, HashSet<SourceGroup>>> sourceQueryConfig, string sourceDisplayId, SavedSearch search, SourceGroup sourceGroup)
	{
		if (!sourceQueryConfig.TryGetValue(sourceDisplayId, out var value))
		{
			value = (sourceQueryConfig[sourceDisplayId] = new Dictionary<SavedSearch, HashSet<SourceGroup>>());
		}
		if (!value.TryGetValue(search, out var value2))
		{
			value2 = (value[search] = new HashSet<SourceGroup>());
		}
		if (sourceGroup != null)
		{
			value2.Add(sourceGroup);
		}
	}

	private static void AddToExportSourceInfoMap(Dictionary<string, ExportSourceInfo> exportSourceInfoMap, ExportSourceInfo exportSourceInfo)
	{
		if (!exportSourceInfoMap.TryGetValue(exportSourceInfo.DisplayId, out var value) || (value.ItemId == 0 && exportSourceInfo.ItemId != 0))
		{
			exportSourceInfoMap[exportSourceInfo.DisplayId] = exportSourceInfo;
		}
	}

	private List<ExportSourceInfo> GetGroupMembers(Dictionary<string, List<ExportSourceInfo>> expandedGroupMembership, ExportSourceInfo group)
	{
		if (!expandedGroupMembership.TryGetValue(group.DisplayId, out var value))
		{
			SourceValidation sourceValidation = Source.ValidateMailbox(ParentCase, group.DisplayId);
			if (sourceValidation.IsValid)
			{
				value = (from member in Source.GetMembership(ParentCase, sourceValidation)
					select new ExportSourceInfo(member, @group)).ToList();
				expandedGroupMembership[group.DisplayId] = value;
			}
			else
			{
				value = new List<ExportSourceInfo>();
			}
		}
		return value;
	}
}
