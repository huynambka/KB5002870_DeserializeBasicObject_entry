using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.ServiceModel;
using System.Text;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Discovery.Internal;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery;

internal abstract class BaseSource
{
	internal const string FileSharePrefix = "file:";

	internal const string PathMatchFormat = "Path=\"{0}\"";

	internal const string PathDoubleMatchFormat = "(Path=\"{0}\" OR Path=\"{1}\")";

	internal const string PathStartsWithMatchFormat = "Path:\"{0}\"";

	internal const string WebExactMatchFormat = "WebId:\"{0}\" AND (contentclass=\"STS_Web\" OR contentclass=\"STS_Site\")";

	internal const string SiteAndWebExactMatchFormat = "SiteId:\"{0}\" AND WebId:\"{1}\" AND (contentclass=\"STS_Web\" OR contentclass=\"STS_Site\")";

	internal const string MultipleSiteCollectionSearch = "Path:\"{0}\" AND contentclass=\"STS_Site\"";

	internal const string WebContentClass = "STS_Web";

	internal const string SiteContentClass = "STS_Site";

	internal const string ExchangeSourceType = "exchange";

	private Case m_parentCase;

	private SPListItem m_sourceItem;

	private List<Custodian> m_custodianList;

	private Source m_parent;

	private bool? m_hasSiteIdField = null;

	internal string PreservationStatus => (string)m_sourceItem[DlcFieldIds.EDiscoveryPreservationStatus];

	internal DiscoveryStatus PreservationStatusTyped => (DiscoveryStatus)m_sourceItem[DlcFieldIds.EDiscoveryRawStatus];

	internal bool IsMailbox
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			SPContentTypeId contentTypeId = m_sourceItem.ContentTypeId;
			return ((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.Mailbox);
		}
	}

	internal bool IsLocation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			SPContentTypeId contentTypeId = m_sourceItem.ContentTypeId;
			return ((SPContentTypeId)(ref contentTypeId)).IsChildOf(LocationContentTypeId);
		}
	}

	internal abstract SPContentTypeId LocationContentTypeId { get; }

	internal Case ParentCase
	{
		get
		{
			if (m_parentCase == null)
			{
				m_parentCase = new Case(m_sourceItem.Web);
			}
			return m_parentCase;
		}
	}

	internal string Name
	{
		get
		{
			return m_sourceItem[DlcFieldIds.EDiscoveryName] as string;
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoveryName] = value;
		}
	}

	internal string DisplayId
	{
		get
		{
			return m_sourceItem[DlcFieldIds.EDiscoveryDisplayId] as string;
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoveryDisplayId] = value;
		}
	}

	internal string ContainerId
	{
		get
		{
			return m_sourceItem[DlcFieldIds.EDiscoveryContainer] as string;
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoveryContainer] = value;
		}
	}

	internal Guid SiteId
	{
		get
		{
			if (IsLocation && HasSiteIdField)
			{
				return new Guid((string)m_sourceItem[DlcFieldIds.EDiscoverySiteId]);
			}
			return Guid.Empty;
		}
		set
		{
			if (IsLocation)
			{
				if (HasSiteIdField)
				{
					m_sourceItem[DlcFieldIds.EDiscoverySiteId] = value.ToString();
				}
				return;
			}
			throw new InvalidOperationException("SiteId is only settable on a Location");
		}
	}

	internal Guid WebId
	{
		get
		{
			if (IsLocation)
			{
				return new Guid((string)m_sourceItem[DlcFieldIds.EDiscoveryWebId]);
			}
			return Guid.Empty;
		}
		set
		{
			if (IsLocation)
			{
				m_sourceItem[DlcFieldIds.EDiscoveryWebId] = value.ToString();
				return;
			}
			throw new InvalidOperationException("WebId is only settable on a Location");
		}
	}

	internal Guid FederationId
	{
		get
		{
			return new Guid((string)m_sourceItem[DlcFieldIds.EDiscoveryFederationId]);
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoveryFederationId] = value.ToString();
		}
	}

	internal Guid ExternalFederationId
	{
		get
		{
			return new Guid((string)m_sourceItem[DlcFieldIds.EDiscoveryExternalFederationId]);
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoveryExternalFederationId] = value.ToString();
		}
	}

	internal string SourceTypeDisplayName => (string)m_sourceItem[DlcFieldIds.EDiscoverySourceType];

	internal string PreservationHistory
	{
		get
		{
			return (string)m_sourceItem[DlcFieldIds.EDiscoveryErrorLog];
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoveryErrorLog] = value;
		}
	}

	internal Guid SourceId => m_sourceItem.UniqueId;

	internal DateTime LastIndexedTime
	{
		get
		{
			object obj = m_sourceItem[DlcFieldIds.EDiscoveryLastIndexedTime];
			if (obj != null)
			{
				return (DateTime)m_sourceItem[DlcFieldIds.EDiscoveryLastIndexedTime];
			}
			return DateTime.MinValue;
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoveryLastIndexedTime] = value;
		}
	}

	internal string ItemErrors
	{
		get
		{
			return (string)m_sourceItem[DlcFieldIds.EDiscoveryItemErrors];
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoveryItemErrors] = value;
		}
	}

	internal string SharePointSiteErrors
	{
		get
		{
			return (string)m_sourceItem[DlcFieldIds.EDiscoverySharePointSiteErrors];
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoverySharePointSiteErrors] = value;
		}
	}

	internal string CrawlErrorPercent
	{
		get
		{
			return (string)m_sourceItem[DlcFieldIds.EDiscoveryCrawlErrorPercent];
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoveryCrawlErrorPercent] = value;
		}
	}

	internal bool IsMembershipGroup
	{
		get
		{
			if (m_sourceItem.ParentList.TemplateFeatureId != DlcFeatureIds.EDiscoveryDataLossPrevention && m_sourceItem[DlcFieldIds.EDiscoveryIsMembershipGroup] != null)
			{
				return (bool)m_sourceItem[DlcFieldIds.EDiscoveryIsMembershipGroup];
			}
			return false;
		}
		set
		{
			m_sourceItem[DlcFieldIds.EDiscoveryIsMembershipGroup] = value;
		}
	}

	internal virtual IList<Custodian> Custodians
	{
		get
		{
			EnsureCustodians();
			return m_custodianList.AsReadOnly();
		}
	}

	internal virtual CustodianCollection Custodians_Client => (CustodianCollection)Custodians;

	internal SourceType SourceType => (SourceType)m_sourceItem[DlcFieldIds.EDiscoveryRawSourceType];

	public string CanonicalId => DiscoveryObjectFactory.CreateObjectId(m_parent);

	internal bool BlockDelete
	{
		get
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and I4
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Invalid comparison between Unknown and I4
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Invalid comparison between Unknown and I4
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Invalid comparison between Unknown and I4
			bool returnValue = (int)PreservationStatusTyped == 3 || (int)PreservationStatusTyped == 2 || (int)PreservationStatusTyped == 6 || (int)PreservationStatusTyped == 4 || (int)PreservationStatusTyped == 5;
			if (!returnValue && (int)PreservationStatusTyped == 7)
			{
				SPQuery val = new SPQuery();
				StringBuilder stringBuilder = new StringBuilder("<View Scope=\"RecursiveAll\"><Query><Where><Eq><FieldRef ID=\"");
				stringBuilder.Append(DlcFieldIds.EDiscoverySourceId);
				stringBuilder.Append("\"></FieldRef><Value Type=\"Integer\">");
				stringBuilder.Append(ItemId.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("</Value></Eq></Where>");
				stringBuilder.Append(ContentIterator.ItemEnumerationOrderByIDDesc);
				stringBuilder.Append("</Query></View>");
				val.ViewXml = stringBuilder.ToString();
				Dictionary<Guid, bool> processedHolds = new Dictionary<Guid, bool>();
				ContentIterator ci = new ContentIterator();
				ci.ProcessListItems(ParentCase.SourceInstanceList, val, delegate(SPListItem item)
				{
					Guid key = new Guid((string)item[DlcFieldIds.EDiscoveryHoldId]);
					if (!processedHolds.ContainsKey(key) && int.TryParse(item[DlcFieldIds.EDiscoveryPreservationStatus] as string, out var result) && (result == 5 || result == 3 || result == 2 || result == 6 || result == 4))
					{
						returnValue = true;
						ci.Cancel = true;
					}
					processedHolds[key] = true;
				}, null);
			}
			return returnValue;
		}
	}

	internal SPListItem Item => m_sourceItem;

	internal int ItemId => ((SPItem)m_sourceItem).ID;

	internal bool HasSiteIdField
	{
		get
		{
			if (!m_hasSiteIdField.HasValue)
			{
				m_hasSiteIdField = m_sourceItem.ParentList.Fields.Contains(DlcFieldIds.EDiscoverySiteId);
			}
			return m_hasSiteIdField.Value;
		}
	}

	private bool IsUnique
	{
		get
		{
			Source source;
			if (IsLocation)
			{
				if (WebId != Guid.Empty)
				{
					return !ParentCase.TryGetLocationBySiteIdAndWebId(SiteId, WebId, out source);
				}
				return !ParentCase.TryGetSourceByContainerId(ContainerId, out source);
			}
			return !ParentCase.TryGetSourceByContainerId(ContainerId, out source);
		}
	}

	private SPQuery QueryForAllStatus
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPQuery val = new SPQuery();
			StringBuilder stringBuilder = new StringBuilder("<View Scope=\"RecursiveAll\"><Query><Where><Eq><FieldRef ID=\"");
			stringBuilder.Append(DlcFieldIds.EDiscoverySourceId);
			stringBuilder.Append("\"></FieldRef><Value Type=\"Integer\">");
			stringBuilder.Append(ItemId.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("</Value></Eq></Where>");
			stringBuilder.Append(ContentIterator.ItemEnumerationOrderByIDDesc);
			stringBuilder.Append("</Query></View>");
			val.ViewXml = stringBuilder.ToString();
			return val;
		}
	}

	internal BaseSource(SPListItem item, Case parentCase, Source parent)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		m_parent = parent;
		m_sourceItem = item;
		m_parentCase = parentCase;
	}

	internal void Update()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (((SPItem)m_sourceItem).ID == 0)
		{
			flag = true;
			ParentCase.CaseStatistics.IncrementSourceStatusCount(PreservationStatusTyped);
			if (!IsUnique)
			{
				throw new DiscoveryDuplicateSourceException();
			}
			UpdateErrorInfo();
		}
		((SPItem)m_sourceItem).Update();
		if (flag)
		{
			m_parent.SourceCreated();
		}
	}

	internal void Delete()
	{
		if (BlockDelete)
		{
			throw new DiscoveryException("Cannot delete if BlockDelete is true");
		}
		m_parent.SourceDeleting();
		((SPItem)m_sourceItem).Delete();
	}

	internal virtual void AddCustodian(Custodian custodianToAdd)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (custodianToAdd == null)
		{
			throw new ArgumentNullException("custodianToAdd");
		}
		SPFieldLookupValueCollection val = GetCustodianLookupTyped();
		if (val != null)
		{
			if (val.ContainsId(custodianToAdd.Id))
			{
				return;
			}
		}
		else
		{
			val = new SPFieldLookupValueCollection();
		}
		SPFieldLookupValue item = new SPFieldLookupValue(custodianToAdd.Id, string.Empty);
		((List<SPFieldLookupValue>)(object)val).Add(item);
		m_sourceItem[DlcFieldIds.EDiscoveryCustodians] = val;
		m_custodianList = null;
	}

	internal void UpdateErrorInfo()
	{
		if (IsLocation)
		{
			UpdateSharePointErrorInfo();
		}
	}

	private void UpdateSharePointErrorInfo()
	{
		SearchServiceApplicationProxy searchApplicationProxy = Microsoft.Office.DocumentManagement.CommonUtility.GetSearchApplicationProxy(ParentCase.DiscoveryConsole);
		try
		{
			Guid value = SPServiceApplicationUtilities.DefaultPartitionId;
			if (!ContainerId.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
			{
				value = ((SPContext.Current.Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(SPContext.Current.Site.SiteSubscription.Id) : SPServiceApplicationUtilities.DefaultPartitionId);
			}
			DataTable crawledUrls = searchApplicationProxy.GetCrawledUrls((Guid?)value, true, 2147483647L, ContainerId, true, -1, 2, -1, DateTime.MinValue, DateTime.MaxValue);
			DataTable crawledUrls2 = searchApplicationProxy.GetCrawledUrls((Guid?)value, true, 2147483647L, ContainerId, true, -1, 1, -1, DateTime.MinValue, DateTime.MaxValue);
			DataTable crawledUrls3 = searchApplicationProxy.GetCrawledUrls((Guid?)value, true, 2147483647L, ContainerId, true, -1, -1, -1, DateTime.MinValue, DateTime.MaxValue);
			DataTable crawledUrls4 = searchApplicationProxy.GetCrawledUrls((Guid?)value, true, 2147483647L, ContainerId, true, -1, 4, -1, DateTime.MinValue, DateTime.MaxValue);
			int num = 0;
			int count;
			bool crawledUrlsCount = GetCrawledUrlsCount(crawledUrls, out count);
			int count2;
			bool crawledUrlsCount2 = GetCrawledUrlsCount(crawledUrls2, out count2);
			if (crawledUrlsCount && crawledUrlsCount2)
			{
				num = count + count2;
				ItemErrors = num.ToString(CultureInfo.CurrentCulture);
			}
			else
			{
				ItemErrors = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCrawlLogReadError;", (string)null, m_sourceItem.Web.Language);
			}
			int count3;
			bool crawledUrlsCount3 = GetCrawledUrlsCount(crawledUrls3, out count3);
			if (crawledUrlsCount && crawledUrlsCount2 && crawledUrlsCount3)
			{
				double num2 = 0.0;
				if (count3 > 0)
				{
					num2 = (double)num / (double)count3 * 100.0;
				}
				CrawlErrorPercent = num2.ToString("N2", CultureInfo.CurrentCulture);
			}
			else
			{
				CrawlErrorPercent = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCrawlLogReadError;", (string)null, m_sourceItem.Web.Language);
			}
			if (GetCrawledUrlsCount(crawledUrls4, out var count4))
			{
				SharePointSiteErrors = count4.ToString(CultureInfo.CurrentCulture);
			}
			else
			{
				SharePointSiteErrors = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCrawlLogReadError;", (string)null, m_sourceItem.Web.Language);
			}
			DataTable crawledUrls5 = searchApplicationProxy.GetCrawledUrls((Guid?)value, false, 1L, ContainerId, true, -1, -1, -1, DateTime.MinValue, DateTime.MaxValue);
			if (crawledUrls5 != null && crawledUrls5.Rows.Count > 0)
			{
				try
				{
					int result = 0;
					bool flag = int.TryParse(crawledUrls5.Rows[0]["ContentSourceID"].ToString(), out result);
					if (flag && result > 0)
					{
						crawledUrls5 = searchApplicationProxy.GetCrawledUrls((Guid?)value, false, 1L, ContainerId, true, result, -1, -1, DateTime.MinValue, DateTime.MaxValue);
						if (crawledUrls5 != null && crawledUrls5.Rows.Count == 1 && DateTime.TryParse(crawledUrls5.Rows[0]["TimeStamp"].ToString(), out var result2))
						{
							LastIndexedTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(result2);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(4059875u, ULSCat.msoulscat_DLC_Discovery, ex, "Error while parsing LastCrawlTime {0}", crawledUrls5.Rows[0]["TimeStamp"].ToString());
				}
			}
		}
		catch (Exception ex2)
		{
			CrawlErrorPercent = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCrawlLogReadError;", (string)null, m_sourceItem.Web.Language);
			ItemErrors = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCrawlLogReadError;", (string)null, m_sourceItem.Web.Language);
			SharePointSiteErrors = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCrawlLogReadError;", (string)null, m_sourceItem.Web.Language);
			ULS.SendExceptionTag(4059904u, ULSCat.msoulscat_DLC_Discovery, ex2, "{0}", "Error while updating crawl log error info");
		}
		((SPItem)m_sourceItem).Update();
	}

	internal virtual void RemoveCustodian(Custodian custodianToRemove)
	{
		if (custodianToRemove == null)
		{
			throw new ArgumentNullException("custodianToRemove");
		}
		SPFieldLookupValueCollection custodianLookupTyped = GetCustodianLookupTyped();
		if (custodianLookupTyped == null)
		{
			return;
		}
		for (int i = 0; i < ((List<SPFieldLookupValue>)(object)custodianLookupTyped).Count; i++)
		{
			if (((List<SPFieldLookupValue>)(object)custodianLookupTyped)[i].LookupId == custodianToRemove.Id)
			{
				((List<SPFieldLookupValue>)(object)custodianLookupTyped).RemoveAt(i);
				m_sourceItem[DlcFieldIds.EDiscoveryCustodians] = custodianLookupTyped;
				break;
			}
		}
	}

	internal void RetryFailedRequests()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((int)PreservationStatusTyped != 7)
		{
			throw new InvalidOperationException("Source has no failed requests");
		}
		ULS.SendTraceTag(7647631u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Retrying Failed Sources");
		Dictionary<Guid, bool> processedHolds = new Dictionary<Guid, bool>();
		SearchServiceApplicationProxy proxy = Microsoft.Office.DocumentManagement.CommonUtility.GetSearchApplicationProxy(Item.Web.Site);
		if ((SPPersistedObject)(object)proxy != (SPPersistedObject)null)
		{
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(ParentCase.SourceInstanceList, QueryForAllStatus, delegate(SPListItem item)
			{
				//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c3: Expected I4, but got Unknown
				//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
				//IL_01de: Unknown result type (might be due to invalid IL or missing references)
				Guid holdId = default(Guid);
				ref Guid reference = ref holdId;
				reference = new Guid((string)item[DlcFieldIds.EDiscoveryHoldId]);
				if (!processedHolds.ContainsKey(holdId))
				{
					ULS.SendTraceTag(7647632u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Retry: Processing Hold Id: {0}", holdId);
					if (int.TryParse(item[DlcFieldIds.EDiscoveryPreservationStatus] as string, out var result) && result == 7)
					{
						if (ParentCase.TryGetSourceGroupByHoldId(holdId, out var sourceGroup))
						{
							ULS.SendTraceTag(7647633u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Retry: Processing Souce Group for HoldId: {0}", holdId);
							List<DiscoveryAction> list = new List<DiscoveryAction>();
							SPListItem item2;
							DiscoveryAction discoveryAction = sourceGroup.GetDiscoveryAction((DiscoveryActionType)item[DlcFieldIds.EDiscoveryActionType], m_parent, out item2);
							list.Add(discoveryAction);
							DiscoveryActionStatus[] array = null;
							try
							{
								array = proxy.InvokeDiscoveryActions(ParentCase.DiscoveryConsole, list.ToArray());
							}
							catch (CommunicationException ex)
							{
								ULS.SendTraceTag(4059905u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Retry: Failed to connect to search service: {0}", ex.ToString());
							}
							bool flag = false;
							if (array != null)
							{
								ULS.SendTraceTag(4059906u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Retry: {0} results returned from discovery web service", array.Length);
								DiscoveryActionStatus[] array2 = array;
								foreach (DiscoveryActionStatus val in array2)
								{
									item2[DlcFieldIds.EDiscoveryPreservationStatus] = (int)val.Status;
									((SPItem)item2).Update();
									UpdateLogAndPreservationStatus(sourceGroup, discoveryAction.ActionType, val.Status, val.ErrorMessage);
									flag = true;
								}
							}
							else
							{
								ULS.SendTraceTag(7647634u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Retry: Got empty status for HoldId: {0}", holdId);
							}
							if (!flag)
							{
								ULS.SendTraceTag(4059907u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "InvokeDiscoveryActions returned null");
								item2[DlcFieldIds.EDiscoveryPreservationStatus] = 7;
								((SPItem)item2).Update();
							}
						}
						else
						{
							ULS.SendTraceTag(7647635u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Retry: Unable to find Source Group for HoldId: {0}", holdId);
							string errorMessage2 = string.Empty;
							CultureUtility.RunWithWebCulture(ParentCase.CaseWeb, delegate
							{
								errorMessage2 = Utility.GetFormatedResxResourceString(m_sourceItem.Web, "$Resources:dlccore,EdiscoverySourceGroupDoesNotExistError;", holdId);
							});
							AppendFailedRetryHoldMessage(errorMessage2);
						}
					}
					else
					{
						ULS.SendTraceTag(7647636u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Retry: Skip processing Source since it's not failed for HoldId: {0}", holdId);
					}
				}
				processedHolds[holdId] = true;
			}, null);
			if (processedHolds.Count == 0)
			{
				ULS.SendTraceTag(7647637u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Retry: No Holds were retried");
			}
		}
		else
		{
			ULS.SendTraceTag(4059908u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Could not retry preservation because proxy is null");
			string errorMessage = string.Empty;
			CultureUtility.RunWithWebCulture(ParentCase.CaseWeb, delegate
			{
				errorMessage = Utility.GetFormatedResxResourceString(m_sourceItem.Web, "$Resources:dlccore,EDiscoveryFailedToConnectToSearch;");
			});
			AppendFailedRetryHoldMessage(errorMessage);
		}
	}

	internal void SetFieldValue(string fieldName, object value)
	{
		((SPItem)m_sourceItem)[fieldName] = value;
	}

	internal void UpdateLogAndPreservationStatus(SourceGroup collectionCausingUpdate, DiscoveryActionType actionType, DiscoveryStatus currentStatus, string errorMessage)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(4059909u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Beginning update on log and preservation status");
		DiscoveryStatus highestStatus = (DiscoveryStatus)1;
		Dictionary<Guid, bool> processedHolds = new Dictionary<Guid, bool>();
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(ParentCase.SourceInstanceList, QueryForAllStatus, delegate(SPListItem item)
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Invalid comparison between I4 and Unknown
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			Guid guid = new Guid((string)item[DlcFieldIds.EDiscoveryHoldId]);
			ULS.SendTraceTag(4059910u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Item Found, Hold: {0}, Value: {1}, ID: {2}", guid, item[DlcFieldIds.EDiscoveryPreservationStatus], ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture));
			if (!processedHolds.ContainsKey(guid) && int.TryParse(item[DlcFieldIds.EDiscoveryPreservationStatus] as string, out var result) && result > (int)highestStatus)
			{
				highestStatus = (DiscoveryStatus)result;
			}
			processedHolds[guid] = true;
		}, null);
		ULS.SendTraceTag(4059911u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Trying to set status to {0}", ((object)highestStatus).ToString());
		SetPreservationStatus(highestStatus);
		AppendPreservationMessage(collectionCausingUpdate, actionType, currentStatus, errorMessage, highestStatus);
		Update();
		ULS.SendTraceTag(4059912u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Ending update on log and preservation status");
	}

	internal void SetSourceType(SourceType type)
	{
		m_sourceItem[DlcFieldIds.EDiscoveryRawSourceType] = (int)type;
		switch (type)
		{
		case SourceType.Exchange:
			m_sourceItem[DlcFieldIds.EDiscoverySourceType] = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExchangeSourceType;", (string)null, m_sourceItem.Web.Language);
			break;
		case SourceType.SharePointLegacy:
			m_sourceItem[DlcFieldIds.EDiscoverySourceType] = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySharePointLegacySourceType;", (string)null, m_sourceItem.Web.Language);
			break;
		case SourceType.SharePoint15:
			m_sourceItem[DlcFieldIds.EDiscoverySourceType] = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySharePoint15SourceType;", (string)null, m_sourceItem.Web.Language);
			break;
		case SourceType.FileShare:
			m_sourceItem[DlcFieldIds.EDiscoverySourceType] = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFileShareSourceType;", (string)null, m_sourceItem.Web.Language);
			break;
		default:
			throw new ArgumentException("type");
		}
	}

	internal void SetPreservationStatus(DiscoveryStatus status)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected I4, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between I4 and Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (((SPItem)m_sourceItem).ID != 0 && m_sourceItem[DlcFieldIds.EDiscoveryRawStatus] != null && (int)m_sourceItem[DlcFieldIds.EDiscoveryRawStatus] != (int)status)
		{
			DiscoveryStatus val = (DiscoveryStatus)m_sourceItem[DlcFieldIds.EDiscoveryRawStatus];
			ParentCase.CaseStatistics.DecrementSourceStatusCount(val);
			ParentCase.CaseStatistics.IncrementSourceStatusCount(status);
			ULS.SendTraceTag(7200776u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Updating status from {0} to {1}", ((object)val).ToString(), ((object)status).ToString());
		}
		m_sourceItem[DlcFieldIds.EDiscoveryPreservationStatus] = GetDiscoveryStatusAsString(status, m_sourceItem.Web.Language);
		m_sourceItem[DlcFieldIds.EDiscoveryRawStatus] = (int)status;
	}

	private static string GetDiscoveryStatusAsString(DiscoveryStatus status, uint locale)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected I4, but got Unknown
		switch ((int)status)
		{
		case 0:
			return SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCannotPreserve;", (string)null, locale);
		case 7:
			return SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFailedPreserve;", (string)null, locale);
		case 2:
		case 3:
			return SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryInProgress;", (string)null, locale);
		case 1:
			return SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryNotPreserved;", (string)null, locale);
		case 6:
			return SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryPartiallyPreserved;", (string)null, locale);
		case 4:
			return SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFilteredPreserved;", (string)null, locale);
		case 5:
			return SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryPreserved;", (string)null, locale);
		case 8:
			return SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryTimedOut;", (string)null, locale);
		default:
			throw new ArgumentException("status");
		}
	}

	private static string GetDiscoveryActionTypeAsString(DiscoveryActionType actionType, uint locale)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return (int)actionType switch
		{
			0 => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCreateHold;", (string)null, locale), 
			2 => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryReleaseHold;", (string)null, locale), 
			1 => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryUpdateHold;", (string)null, locale), 
			_ => throw new ArgumentException("actionType"), 
		};
	}

	private void EnsureCustodians()
	{
		if (m_custodianList != null)
		{
			return;
		}
		m_custodianList = new List<Custodian>();
		SPFieldLookupValueCollection custodianLookupTyped = GetCustodianLookupTyped();
		if (custodianLookupTyped == null)
		{
			return;
		}
		foreach (SPFieldLookupValue item in (List<SPFieldLookupValue>)(object)custodianLookupTyped)
		{
			if (ParentCase.TryGetCustodianById(item.LookupId, out var custodian))
			{
				m_custodianList.Add(custodian);
				continue;
			}
			ULS.SendTraceTag(4059913u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Source has custodian that no longer exists: Case {0}, Source {1}", ParentCase.Id.ToString(), ItemId.ToString(CultureInfo.CurrentCulture));
		}
	}

	private SPFieldLookupValueCollection GetCustodianLookupTyped()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (m_sourceItem.ParentList.TemplateFeatureId == DlcFeatureIds.EDiscoveryDataLossPrevention)
		{
			return new SPFieldLookupValueCollection();
		}
		object obj = m_sourceItem[DlcFieldIds.EDiscoveryCustodians];
		SPFieldLookupValueCollection val = (SPFieldLookupValueCollection)((obj is SPFieldLookupValueCollection) ? obj : null);
		if (val == null)
		{
			string text = m_sourceItem[DlcFieldIds.EDiscoveryCustodians] as string;
			val = (string.IsNullOrEmpty(text) ? new SPFieldLookupValueCollection() : new SPFieldLookupValueCollection(text));
		}
		return val;
	}

	private void AppendFailedRetryHoldMessage(string errorMessage)
	{
		ULS.SendTraceTag(7946574u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Failed to retry preservation for source.  CaseId: {0} SourceId: {1} Error: {2}", ParentCase.Id, ItemId, errorMessage);
		string detailedMessage = string.Empty;
		CultureUtility.RunWithWebCulture(ParentCase.CaseWeb, delegate
		{
			detailedMessage = Utility.GetFormatedResxResourceString(m_sourceItem.Web, "$Resources:dlccore,EDiscoveryRetryHoldFailed;", m_sourceItem.Web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).ToString(), errorMessage);
		});
		PreservationHistory = PreservationHistory + detailedMessage + "\u2029\n";
		Update();
	}

	private void AppendPreservationMessage(SourceGroup collectionCausingUpdate, DiscoveryActionType actionType, DiscoveryStatus currentStatus, string errorMessage, DiscoveryStatus highestStatus)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected I4, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected I4, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected I4, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Invalid comparison between Unknown and I4
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Invalid comparison between Unknown and I4
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected I4, but got Unknown
		string message = string.Empty;
		string collectionName = string.Empty;
		string collectionQuery = string.Empty;
		string text = string.Empty;
		if (collectionCausingUpdate == null)
		{
			ULS.SendTraceTag(4059914u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Collection triggering event is null");
		}
		else
		{
			text = collectionCausingUpdate.HoldId.ToString();
			collectionName = collectionCausingUpdate.Name;
			collectionQuery = collectionCausingUpdate.GetQuery(m_parent);
		}
		switch (currentStatus - 1)
		{
		case 6:
			ULS.SendTraceTag(4059915u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Preservation failed for source.  Case ID: {0} SourceGroupId: {1} ActionType: {2}", (collectionCausingUpdate != null) ? collectionCausingUpdate.ParentCase.Id.ToString() : string.Empty, (collectionCausingUpdate != null) ? collectionCausingUpdate.ItemId.ToString(CultureInfo.InvariantCulture) : string.Empty, GetDiscoveryActionTypeAsString(actionType, m_sourceItem.Web.Language));
			switch ((int)actionType)
			{
			case 0:
			case 1:
				message = "$Resources:dlccore,EDiscoveryPreservationFailed;";
				break;
			case 2:
				message = "$Resources:dlccore,EDiscoveryReleaseFailed;";
				break;
			}
			break;
		case 1:
		case 2:
			switch ((int)actionType)
			{
			case 0:
				if (string.IsNullOrEmpty(collectionQuery))
				{
					message = "$Resources:dlccore,EDiscoveryHoldScheduled;";
				}
				else
				{
					message = "$Resources:dlccore,EDiscoveryHoldScheduledFiltered;";
				}
				break;
			case 2:
				message = "$Resources:dlccore,EDiscoveryReleaseScheduled;";
				break;
			case 1:
				if (string.IsNullOrEmpty(collectionQuery))
				{
					message = "$Resources:dlccore,EDiscoveryUpdateHoldScheduled;";
				}
				else
				{
					message = "$Resources:dlccore,EDiscoveryUpdateHoldScheduledFiltered;";
				}
				break;
			}
			break;
		case 0:
		case 3:
		case 4:
		case 5:
			switch ((int)actionType)
			{
			case 0:
				if (string.IsNullOrEmpty(collectionQuery))
				{
					message = "$Resources:dlccore,EDiscoveryHoldInitiated;";
				}
				else
				{
					message = "$Resources:dlccore,EDiscoveryHoldInitiatedFiltered;";
				}
				break;
			case 2:
				if ((int)highestStatus == 5 || (int)highestStatus == 6)
				{
					message = "$Resources:dlccore,EDiscoveryReleaseInitiatedWithLeftovers;";
				}
				else if (collectionCausingUpdate != null)
				{
					message = "$Resources:dlccore,EDiscoveryReleaseInitiatedFull;";
				}
				else
				{
					message = "$Resources:dlccore,EDiscoveryReleaseInitiatedFullNoCollection;";
				}
				break;
			case 1:
				if (string.IsNullOrEmpty(collectionQuery))
				{
					message = "$Resources:dlccore,EDiscoveryUpdateHoldInitiated;";
				}
				else
				{
					message = "$Resources:dlccore,EDiscoveryUpdateHoldInitiatedFiltered;";
				}
				break;
			}
			break;
		}
		string detailedMessage = string.Empty;
		CultureUtility.RunWithWebCulture(ParentCase.CaseWeb, delegate
		{
			detailedMessage = Utility.GetFormatedResxResourceString(m_sourceItem.Web, message, m_sourceItem.Web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).ToString(), collectionName, collectionQuery, errorMessage);
		});
		ULS.SendTraceTag(4059916u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Updating Preservation History for Hold Id {0} - {1}", text, detailedMessage);
		PreservationHistory = PreservationHistory + detailedMessage + "\u2029\n";
		m_sourceItem.Audit.WriteAuditEvent(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAuditEventName;", (string)null, m_sourceItem.Web.Language), Name, string.Format(CultureInfo.InvariantCulture, "<Root><Source>{0}</Source><Details>{1}</Details><Filter>{2}</Filter><Items>{3}</Items><Size>{4}</Size></Root>", XmlEncode(Name), XmlEncode(detailedMessage), XmlEncode(collectionQuery), XmlEncode((collectionCausingUpdate != null) ? collectionCausingUpdate.Items.ToString(CultureInfo.CurrentCulture) : string.Empty), XmlEncode((collectionCausingUpdate != null) ? collectionCausingUpdate.Size.ToString(CultureInfo.CurrentCulture) : string.Empty)));
	}

	private static string XmlEncode(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		return input.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
			.Replace("\"", "&quot;")
			.Replace("'", "&apos;");
	}

	private static bool GetCrawledUrlsCount(DataTable crawledUrlsTable, out int count)
	{
		count = 0;
		bool result = false;
		if (crawledUrlsTable != null && crawledUrlsTable.Rows.Count == 1)
		{
			try
			{
				result = int.TryParse(crawledUrlsTable.Rows[0]["DocumentCount"].ToString(), out count);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(4059917u, ULSCat.msoulscat_DLC_Discovery, ex, "{0}", "Error while fetching the document count from crawledurls datatable");
			}
		}
		return result;
	}
}
