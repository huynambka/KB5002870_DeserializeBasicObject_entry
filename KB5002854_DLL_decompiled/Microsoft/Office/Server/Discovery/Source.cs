using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.ServiceModel;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery;

public class Source
{
	private delegate void ExecuteOnQueryResultDelegate(DataRow record, DataColumnCollection tableColumns);

	private delegate bool ExecuteOnQueryExceptionDelegate();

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

	private const string ExchangeExpandDl = "ExpandDl";

	private const string PrimarySmtpAddress = "PrimarySmtpAddress";

	private const string IsMembershipGroupProperty = "IsMembershipGroup";

	private const string ExternalEndPointProperty = "ExternalEndPointUrl";

	private static readonly string[] OOB_Default_Pages = new string[5] { "SitePages/Home.aspx", "SitePages/Community%20Home.aspx", "SitePages/DevHome.aspx", "Pages/default.aspx", "default.aspx" };

	internal static readonly Guid LocalSharePointSourceGuid = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");

	private bool m_sourceConfirmed;

	private BaseSource m_Source;

	public string PreservationStatus => m_Source.PreservationStatus;

	internal DiscoveryStatus PreservationStatusTyped => m_Source.PreservationStatusTyped;

	public bool IsMailbox => m_Source.IsMailbox;

	public bool IsLocation => m_Source.IsLocation;

	internal Case ParentCase => m_Source.ParentCase;

	public string Name
	{
		get
		{
			return m_Source.Name;
		}
		set
		{
			m_Source.Name = value;
		}
	}

	public string DisplayId
	{
		get
		{
			return m_Source.DisplayId;
		}
		set
		{
			m_Source.DisplayId = value;
		}
	}

	public string ContainerId
	{
		get
		{
			return m_Source.ContainerId;
		}
		set
		{
			m_Source.ContainerId = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return m_Source.SiteId;
		}
		set
		{
			m_Source.SiteId = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return m_Source.WebId;
		}
		set
		{
			m_Source.WebId = value;
		}
	}

	public Guid FederationId
	{
		get
		{
			return m_Source.FederationId;
		}
		set
		{
			m_Source.FederationId = value;
		}
	}

	internal Guid ExternalFederationId
	{
		get
		{
			return m_Source.ExternalFederationId;
		}
		set
		{
			m_Source.ExternalFederationId = value;
		}
	}

	public string SourceTypeDisplayName => m_Source.SourceTypeDisplayName;

	public string PreservationHistory
	{
		get
		{
			return m_Source.PreservationHistory;
		}
		internal set
		{
			m_Source.PreservationHistory = value;
		}
	}

	public Guid SourceId => m_Source.SourceId;

	public DateTime LastIndexedTime
	{
		get
		{
			return m_Source.LastIndexedTime;
		}
		internal set
		{
			m_Source.LastIndexedTime = value;
		}
	}

	public string ItemErrors
	{
		get
		{
			return m_Source.ItemErrors;
		}
		internal set
		{
			m_Source.ItemErrors = value;
		}
	}

	public string SharePointSiteErrors
	{
		get
		{
			return m_Source.SharePointSiteErrors;
		}
		internal set
		{
			m_Source.SharePointSiteErrors = value;
		}
	}

	public string CrawlErrorPercent
	{
		get
		{
			return m_Source.CrawlErrorPercent;
		}
		internal set
		{
			m_Source.CrawlErrorPercent = value;
		}
	}

	public bool IsMembershipGroup
	{
		get
		{
			return m_Source.IsMembershipGroup;
		}
		internal set
		{
			m_Source.IsMembershipGroup = value;
		}
	}

	internal IList<Custodian> Custodians => m_Source.Custodians;

	public CustodianCollection Custodians_Client => m_Source.Custodians_Client;

	internal SourceType SourceType => m_Source.SourceType;

	public string CanonicalId => m_Source.CanonicalId;

	internal bool BlockDelete => m_Source.BlockDelete;

	internal SPListItem Item => m_Source.Item;

	internal int ItemId => m_Source.ItemId;

	internal bool HasSiteIdField => m_Source.HasSiteIdField;

	internal event EventHandler<EventArgs> Created;

	internal event EventHandler<EventArgs> Deleting;

	internal Source(SPListItem item, Case parentCase)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (Case.IsValidFeature(item))
		{
			m_Source = new EDiscoverySource(item, parentCase, this);
		}
		if (item.ParentList.TemplateFeatureId == DlcFeatureIds.TimeBasedHoldConsole)
		{
			m_Source = new TbhSource(item, parentCase, this);
		}
	}

	public Source(SPListItem item)
		: this(item, null)
	{
	}

	public void Update()
	{
		m_Source.Update();
	}

	public void Delete()
	{
		m_Source.Delete();
	}

	public void AddCustodian(Custodian custodianToAdd)
	{
		m_Source.AddCustodian(custodianToAdd);
	}

	public void UpdateErrorInfo()
	{
		m_Source.UpdateErrorInfo();
	}

	internal void RemoveCustodian(Custodian custodianToRemove)
	{
		m_Source.RemoveCustodian(custodianToRemove);
	}

	internal void RetryFailedRequests()
	{
		m_Source.RetryFailedRequests();
	}

	internal void SourceCreated()
	{
		if (this.Created != null)
		{
			this.Created(this, new EventArgs());
		}
	}

	internal void SourceDeleting()
	{
		if (this.Deleting != null)
		{
			this.Deleting(this, new EventArgs());
		}
	}

	internal void SetFieldValue(string fieldName, object value)
	{
		m_Source.SetFieldValue(fieldName, value);
	}

	internal void UpdateLogAndPreservationStatus(SourceGroup collectionCausingUpdate, DiscoveryActionType actionType, DiscoveryStatus currentStatus, string errorMessage)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		m_Source.UpdateLogAndPreservationStatus(collectionCausingUpdate, actionType, currentStatus, errorMessage);
	}

	internal void SetSourceType(SourceType type)
	{
		m_Source.SetSourceType(type);
	}

	internal void SetPreservationStatus(DiscoveryStatus status)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_Source.SetPreservationStatus(status);
	}

	internal bool RevalidateSource(bool update, out bool isEqual)
	{
		isEqual = true;
		if (!m_sourceConfirmed)
		{
			switch (SourceType)
			{
			case SourceType.SharePointLegacy:
			case SourceType.SharePoint15:
				return RevalidateSharePoint(update, out isEqual);
			}
		}
		return true;
	}

	private bool RevalidateSharePoint(bool update, out bool isEqual)
	{
		bool validated = false;
		bool isDifferent = false;
		isEqual = true;
		if (HasSiteIdField)
		{
			ExecuteSharePointSearchQueryBySiteWeb(SiteId, WebId, Item.Web, delegate(DataRow record, DataColumnCollection tableColumns)
			{
				if (!string.Equals(ContainerId, (string)record.ItemArray[tableColumns["Path"].Ordinal], StringComparison.OrdinalIgnoreCase))
				{
					if (update)
					{
						ContainerId = (string)record.ItemArray[tableColumns["Path"].Ordinal];
						DisplayId = ContainerId;
						Name = (string)record.ItemArray[tableColumns["Title"].Ordinal];
						m_sourceConfirmed = true;
					}
					isDifferent = true;
				}
				else
				{
					m_sourceConfirmed = true;
				}
				validated = true;
			}, () => true);
		}
		isEqual = !isDifferent;
		return validated;
	}

	internal static IList<SourceValidation> GetMembership(Case currentCase, SourceValidation parent)
	{
		if (currentCase == null)
		{
			throw new ArgumentNullException("currentCase");
		}
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (!parent.IsValid || parent.IsLocation || !parent.IsMembershipGroup)
		{
			throw new ArgumentException("parent");
		}
		List<SourceValidation> list = new List<SourceValidation>();
		SearchServiceApplicationProxy searchApplicationProxy = Microsoft.Office.DocumentManagement.CommonUtility.GetSearchApplicationProxy(currentCase.DiscoveryConsole);
		if ((SPPersistedObject)(object)searchApplicationProxy != (SPPersistedObject)null)
		{
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary["ExpandDl"] = bool.TrueString;
				SetExchangeSettings(dictionary);
				DiscoverySource[] array = searchApplicationProxy.ValidateSources(currentCase.DiscoveryConsole, "exchange", parent.SmtpAddress, dictionary);
				DiscoverySource[] array2 = array;
				foreach (DiscoverySource val in array2)
				{
					SourceValidation sourceValidation = new SourceValidation();
					sourceValidation.IsValid = true;
					sourceValidation.ValidationText = string.Empty;
					sourceValidation.IsLocation = false;
					sourceValidation.ContainerId = val.ContainerId;
					sourceValidation.FederationId = val.FederationId;
					sourceValidation.ExternalFederationId = val.ExternalFederationId;
					sourceValidation.IsMembershipGroup = (bool)val.PropertyBag["IsMembershipGroup"];
					string displayId = (sourceValidation.SmtpAddress = val.PropertyBag["PrimarySmtpAddress"].ToString());
					sourceValidation.DisplayId = displayId;
					sourceValidation.ExternalEndPoint = val.PropertyBag["ExternalEndPointUrl"].ToString();
					sourceValidation.Title = val.DisplayName;
					list.Add(sourceValidation);
				}
			}
			catch (CommunicationException ex)
			{
				ULS.SendTraceTag(1401542u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to connect to search service{0}", ex.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(2156171u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Proxy is null");
		}
		return list;
	}

	internal static SourceValidation ValidateMailbox(Case currentCase, string address)
	{
		SourceValidation sourceValidation = new SourceValidation();
		sourceValidation.IsValid = false;
		sourceValidation.IsLocation = false;
		sourceValidation.InputText = address;
		sourceValidation.SourceType = SourceType.Exchange;
		if (string.IsNullOrEmpty(address))
		{
			sourceValidation.IsValid = true;
		}
		else
		{
			SearchServiceApplicationProxy searchApplicationProxy = Microsoft.Office.DocumentManagement.CommonUtility.GetSearchApplicationProxy(currentCase.DiscoveryConsole);
			if (!((SPPersistedObject)(object)searchApplicationProxy != (SPPersistedObject)null))
			{
				sourceValidation.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFailedToConnectToSearch;", (string)null, currentCase.CaseWeb.Language);
				ULS.SendTraceTag(2156172u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Search Service Application proxy is null");
				return sourceValidation;
			}
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				SetExchangeSettings(dictionary);
				DiscoverySource[] array = searchApplicationProxy.ValidateSources(currentCase.DiscoveryConsole, "exchange", address.Trim(), dictionary);
				if (array != null && array.Length == 1)
				{
					sourceValidation.IsValid = true;
					sourceValidation.ContainerId = array[0].ContainerId;
					sourceValidation.FederationId = array[0].FederationId;
					sourceValidation.ExternalFederationId = array[0].ExternalFederationId;
					sourceValidation.IsMembershipGroup = (bool)array[0].PropertyBag["IsMembershipGroup"];
					sourceValidation.SmtpAddress = array[0].PropertyBag["PrimarySmtpAddress"].ToString();
					sourceValidation.ExternalEndPoint = array[0].PropertyBag["ExternalEndPointUrl"].ToString();
					sourceValidation.Title = array[0].DisplayName;
					sourceValidation.DisplayId = array[0].PropertyBag["PrimarySmtpAddress"].ToString();
					sourceValidation.ValidationText = string.Empty;
				}
				else
				{
					sourceValidation.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryMailboxValidationFailed;", (string)null, currentCase.CaseWeb.Language);
				}
			}
			catch (CommunicationException ex)
			{
				sourceValidation.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFailedToConnectToSearch;", (string)null, currentCase.CaseWeb.Language);
				ULS.SendTraceTag(141009u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to connect to search service{0}", ex.ToString());
				return sourceValidation;
			}
			catch (Exception ex2)
			{
				sourceValidation.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryValidationFailed;", (string)null, currentCase.CaseWeb.Language);
				ULS.SendTraceTag(1860949u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failure when validating source {0}", ex2.ToString());
				return sourceValidation;
			}
		}
		return sourceValidation;
	}

	internal static void SetExchangeSettings(Dictionary<string, string> properties)
	{
		SetExchangeSettings(SPServiceContext.Current, SPContext.Current.Site.WebApplication, properties, shouldTryAllRealm: false);
	}

	internal static void SetExchangeSettings(Dictionary<string, string> properties, bool shouldTryAllRealm)
	{
		SetExchangeSettings(SPServiceContext.Current, SPContext.Current.Site.WebApplication, properties, shouldTryAllRealm);
	}

	internal static void SetExchangeSettings(SPServiceContext context, SPWebApplication webApplication, Dictionary<string, string> properties, bool shouldTryAllRealm)
	{
		if (properties == null)
		{
			properties = new Dictionary<string, string>();
		}
		ExchangeSettings exchangeSettings = ExchangeUtility.GetExchangeSettings(context, webApplication, "EDiscovery");
		if (string.IsNullOrEmpty(exchangeSettings.Realm) && shouldTryAllRealm)
		{
			exchangeSettings.Realm = ExchangeUtility.GetSPRealm(context, webApplication);
		}
		Dictionary<string, string> propertyBag = exchangeSettings.GetPropertyBag();
		foreach (string key in propertyBag.Keys)
		{
			properties[key] = propertyBag[key];
		}
	}

	private static void ValidateLocationPath(Guid siteId, Guid webId, SPWeb web, SourceValidation result, bool validateOnlyHoldableSources)
	{
		ExecuteSharePointSearchQueryBySiteWeb(siteId, webId, web, delegate(DataRow record, DataColumnCollection tableColumns)
		{
			result.ContainerId = (string)record.ItemArray[tableColumns["Path"].Ordinal];
			result.DisplayId = (string)record.ItemArray[tableColumns["Path"].Ordinal];
			result.Title = (string)record.ItemArray[tableColumns["Title"].Ordinal];
			result.IsValid = true;
			result.SourceType = SourceType.SharePoint15;
			if (tableColumns.Contains("SPVersion"))
			{
				long num = (long)record.ItemArray[tableColumns["SPVersion"].Ordinal];
				if (num < 15)
				{
					result.SourceType = SourceType.SharePointLegacy;
					if (validateOnlyHoldableSources)
					{
						result.IsValid = false;
						result.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryNotHoldableSource;", (string)null, web.Language);
						return;
					}
				}
			}
			string text = record.ItemArray[tableColumns["contentclass"].Ordinal] as string;
			if (text == "STS_Site" && MultipleSitesUnderLocation(result.ContainerId, web))
			{
				result.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryRootSiteWithManagedPaths;", (string)null, web.Language);
				result.IsTopLevelSiteCollection = true;
			}
			else
			{
				result.ValidationText = string.Empty;
			}
		}, delegate
		{
			result.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFailedToConnectToSearch;", (string)null, web.Language);
			return false;
		});
	}

	private static void ExecuteSharePointSearchQueryBySiteWeb(Guid siteId, Guid webId, SPWeb web, ExecuteOnQueryResultDelegate executionDelegate, ExecuteOnQueryExceptionDelegate exceptionDelegate)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		KeywordQuery val = new KeywordQuery(web.Site);
		try
		{
			((Query)val).RowLimit = 1;
			((Query)val).QueryText = string.Format(CultureInfo.InvariantCulture, "SiteId:\"{0}\" AND WebId:\"{1}\" AND (contentclass=\"STS_Web\" OR contentclass=\"STS_Site\")", new object[2]
			{
				siteId.ToString("D"),
				webId.ToString("D")
			});
			val.SelectProperties.Add("Path");
			val.SelectProperties.Add("Title");
			val.SelectProperties.Add("contentclass");
			val.SelectProperties.Add("SPVersion");
			DiscoveryHelper.PopulateDiscoveryQueryDefaults(val);
			ResultTableCollection val2 = null;
			try
			{
				val2 = ExecuteSearchQuery(val);
			}
			catch (CommunicationException ex)
			{
				ULS.SendTraceTag(141010u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to connect to search service{0}", ex.ToString());
				if (exceptionDelegate())
				{
					throw;
				}
				return;
			}
			foreach (ResultTable item in val2.Filter("TableType", KnownTableTypes.RelevantResults))
			{
				DataColumnCollection columns = item.Table.Columns;
				if (item.RowCount > 0 && columns.Contains("Path") && columns.Contains("Title"))
				{
					executionDelegate(item.Table.Rows[0], columns);
					break;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static ResultTableCollection ExecuteSearchQuery(KeywordQuery query)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SearchExecutor val = new SearchExecutor();
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			return val.ExecuteQuery((Query)(object)query);
		}
		return val.ExecuteQuery_Client((Query)(object)query);
	}

	private static KeywordQuery GetKeywordQuery(string location, SPSite site)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		location = location.Trim();
		location = DeltaPage.ConvertMDSURLtoRegularURL(location);
		string text;
		bool flag;
		if (location.StartsWith("\\", StringComparison.Ordinal))
		{
			text = "file:" + location.Replace('\\', '/');
			flag = true;
		}
		else
		{
			text = SPEncode.UrlDecodeAsUrl(location);
			flag = location.StartsWith("file:", StringComparison.OrdinalIgnoreCase);
		}
		if (text.EndsWith("/", StringComparison.Ordinal))
		{
			if (!flag)
			{
				text = text.Substring(0, text.Length - 1);
			}
		}
		else if (flag)
		{
			text += '/';
		}
		string text2 = string.Empty;
		string[] oOB_Default_Pages = OOB_Default_Pages;
		foreach (string text3 in oOB_Default_Pages)
		{
			if (text.EndsWith(text3, StringComparison.OrdinalIgnoreCase))
			{
				text2 = text.Substring(0, text.Length - text3.Length);
				break;
			}
		}
		KeywordQuery val = new KeywordQuery(site);
		if (string.IsNullOrEmpty(text2))
		{
			((Query)val).QueryText = string.Format(CultureInfo.InvariantCulture, "Path=\"{0}\"", new object[1] { text });
		}
		else
		{
			((Query)val).QueryText = string.Format(CultureInfo.InvariantCulture, "(Path=\"{0}\" OR Path=\"{1}\")", new object[2] { text, text2 });
		}
		((Query)val).RowLimit = 5;
		val.SelectProperties.Add("WebId");
		val.SelectProperties.Add("SiteId");
		val.SelectProperties.Add("contentclass");
		val.SelectProperties.Add("Path");
		val.SelectProperties.Add("Title");
		val.SelectProperties.Add("SPVersion");
		DiscoveryHelper.PopulateDiscoveryQueryDefaults(val, updateTimeout: false);
		return val;
	}

	internal static SourceValidation ValidateLocation(Case currentCase, string location, bool validateOnlyHoldableSources)
	{
		SourceValidation sourceValidation = new SourceValidation();
		sourceValidation.InputText = location;
		sourceValidation.FederationId = LocalSharePointSourceGuid;
		sourceValidation.IsTopLevelSiteCollection = false;
		if (string.IsNullOrEmpty(location))
		{
			sourceValidation.IsValid = true;
		}
		else
		{
			sourceValidation.IsValid = false;
			sourceValidation.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryLocationValidationFailed;", (string)null, currentCase.CaseWeb.Language);
			KeywordQuery keywordQuery = GetKeywordQuery(location, currentCase.CaseWeb.Site);
			ResultTableCollection val = null;
			try
			{
				val = ExecuteSearchQuery(keywordQuery);
			}
			catch (CommunicationException ex)
			{
				sourceValidation.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFailedToConnectToSearch;", (string)null, currentCase.CaseWeb.Language);
				ULS.SendTraceTag(141011u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to connect to search service: {0}", ex.ToString());
				return sourceValidation;
			}
			foreach (ResultTable item in val.Filter("TableType", KnownTableTypes.RelevantResults))
			{
				for (int i = 0; i < item.RowCount; i++)
				{
					string text = null;
					if (item.Table.Columns.Contains("WebId"))
					{
						text = item.Table.Rows[i].ItemArray[item.Table.Columns["WebId"].Ordinal] as string;
					}
					string text2 = null;
					if (item.Table.Columns.Contains("SiteId"))
					{
						text2 = item.Table.Rows[i].ItemArray[item.Table.Columns["SiteId"].Ordinal] as string;
					}
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
					{
						try
						{
							sourceValidation.WebId = new Guid(text);
							sourceValidation.SiteId = new Guid(text2);
							string text3 = item.Table.Rows[i].ItemArray[item.Table.Columns["contentclass"].Ordinal] as string;
							if (text3 == "STS_Web" || text3 == "STS_Site")
							{
								sourceValidation.ContainerId = (string)item.Table.Rows[i].ItemArray[item.Table.Columns["Path"].Ordinal];
								sourceValidation.DisplayId = (string)item.Table.Rows[i].ItemArray[item.Table.Columns["Path"].Ordinal];
								sourceValidation.Title = ((string)item.Table.Rows[i].ItemArray[item.Table.Columns["Title"].Ordinal]).Trim();
								sourceValidation.IsValid = true;
								sourceValidation.SourceType = SourceType.SharePoint15;
								if (item.Table.Columns.Contains("SPVersion"))
								{
									long num = (long)item.Table.Rows[0].ItemArray[item.Table.Columns["SPVersion"].Ordinal];
									if (num < 15)
									{
										sourceValidation.SourceType = SourceType.SharePointLegacy;
										if (validateOnlyHoldableSources)
										{
											sourceValidation.IsValid = false;
											sourceValidation.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryNotHoldableSource;", (string)null, currentCase.CaseWeb.Language);
											break;
										}
									}
								}
								if (text3 == "STS_Site")
								{
									if (MultipleSitesUnderLocation(location, currentCase.CaseWeb))
									{
										sourceValidation.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryRootSiteWithManagedPaths;", (string)null, currentCase.CaseWeb.Language);
										sourceValidation.IsTopLevelSiteCollection = true;
									}
									else
									{
										sourceValidation.ValidationText = string.Empty;
									}
								}
								else
								{
									sourceValidation.ValidationText = string.Empty;
								}
								break;
							}
							ValidateLocationPath(sourceValidation.SiteId, sourceValidation.WebId, currentCase.CaseWeb, sourceValidation, validateOnlyHoldableSources);
						}
						catch (FormatException)
						{
							ULS.SendTraceTag(141012u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "WebId or SiteId is not null or formatted as a Guid");
						}
						continue;
					}
					string text4 = (string)item.Table.Rows[i].ItemArray[item.Table.Columns["Path"].Ordinal];
					if (text4.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
					{
						sourceValidation.ContainerId = text4;
						sourceValidation.Title = location;
						sourceValidation.IsValid = true;
						sourceValidation.ValidationText = string.Empty;
						sourceValidation.IsLocation = true;
						sourceValidation.DisplayId = text4;
						sourceValidation.SourceType = SourceType.FileShare;
						if (validateOnlyHoldableSources)
						{
							sourceValidation.IsValid = false;
							sourceValidation.ValidationText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryNotHoldableSource;", (string)null, currentCase.CaseWeb.Language);
						}
						break;
					}
				}
			}
		}
		return sourceValidation;
	}

	private static bool MultipleSitesUnderLocation(string location, SPWeb web)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		KeywordQuery val = new KeywordQuery(web.Site);
		try
		{
			((Query)val).RowLimit = 2;
			((Query)val).QueryText = string.Format(CultureInfo.InvariantCulture, "Path:\"{0}\" AND contentclass=\"STS_Site\"", new object[1] { DeltaPage.ConvertMDSURLtoRegularURL(location) });
			DiscoveryHelper.PopulateDiscoveryQueryDefaults(val, updateTimeout: false);
			ResultTableCollection val2 = null;
			try
			{
				val2 = ExecuteSearchQuery(val);
			}
			catch (CommunicationException ex)
			{
				ULS.SendTraceTag(1860950u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to connect to search service when trying to check for multiple site collections: {0}", ex.ToString());
				return false;
			}
			foreach (ResultTable item in val2.Filter("TableType", KnownTableTypes.RelevantResults))
			{
				if (item.RowCount > 1)
				{
					return true;
				}
			}
			return false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static Source GetSource(Case currentCase, SourceType sourceType, string filter)
	{
		if (currentCase == null)
		{
			throw new ArgumentNullException("CurrentCase");
		}
		Source source = null;
		switch (sourceType)
		{
		case SourceType.SharePointLegacy:
		case SourceType.SharePoint15:
		case SourceType.FileShare:
		{
			SourceValidation sourceValidation = ValidateLocation(currentCase, filter, validateOnlyHoldableSources: false);
			if (!sourceValidation.IsValid)
			{
				throw new DiscoveryException(string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryErrorGetSource;", (string)null, currentCase.CaseWeb.Language), new object[2]
				{
					sourceType.ToString(),
					filter
				}));
			}
			source = currentCase.CreateLocation();
			source.ContainerId = sourceValidation.ContainerId;
			source.DisplayId = sourceValidation.DisplayId;
			source.SetSourceType(sourceValidation.SourceType);
			if (sourceValidation.SourceType == SourceType.FileShare || sourceValidation.SourceType == SourceType.SharePointLegacy)
			{
				source.SetPreservationStatus((DiscoveryStatus)0);
			}
			source.WebId = sourceValidation.WebId;
			source.SiteId = sourceValidation.SiteId;
			source.FederationId = sourceValidation.FederationId;
			source.m_sourceConfirmed = true;
			break;
		}
		case SourceType.Exchange:
		{
			SourceValidation sourceValidation = ValidateMailbox(currentCase, filter);
			if (!sourceValidation.IsValid)
			{
				throw new DiscoveryException(string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryErrorGetSource;", (string)null, currentCase.CaseWeb.Language), new object[2]
				{
					sourceType.ToString(),
					filter
				}));
			}
			source = currentCase.CreateMailbox();
			source.ContainerId = sourceValidation.ContainerId;
			source.DisplayId = sourceValidation.DisplayId;
			source.SetSourceType(sourceValidation.SourceType);
			source.FederationId = sourceValidation.FederationId;
			source.IsMembershipGroup = sourceValidation.IsMembershipGroup;
			break;
		}
		}
		return source;
	}
}
