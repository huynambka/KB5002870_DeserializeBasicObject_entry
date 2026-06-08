using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.AppModel;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "Query", ServerTypeId = "{506FBB38-B10C-4cb3-80A0-9003A85B56ED}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[KnownType(typeof(FullTextSqlQuery))]
[KnownType(typeof(KeywordQuery))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class Query : IDisposable
{
	private static class EdiscoveryUsageLogHelper
	{
		private const string DiscoveryTypeProperty = "DiscoveryType";

		private const string SourceOptionProperty = "DiscoverySourceOption";

		private const string ProviderTypeProperty = "DiscoveryProviderType";

		private const string SiteIdProperty = "DiscoverySiteId";

		private const string CaseIdProperty = "DiscoveryCaseId";

		private const string SourcesProperty = "DiscoverySources";

		private const string DiscoverySearchLogEvent = "DiscoverySearch";

		private const string DiscoveryTypeLogField = "DiscoveryType";

		private const string SourceOptionLogField = "SourceOption";

		private const string SourceTypeLogField = "SourceType";

		private const string SiteIdLogField = "SiteId";

		private const string CaseIdLogField = "CaseId";

		private const string SourcesLogField = "Sources";

		private const string CorrelationIdLogField = "CorrelationId";

		private const int MaxSourcesCount = 300;

		public static void LogUsage(QueryProperties queryProperties)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			try
			{
				SPMonitoredScope val = new SPMonitoredScope("EdiscoveryUsageLogHelper.LogUsage");
				try
				{
					if (!queryProperties.ContainsKey("DiscoveryProviderType"))
					{
						return;
					}
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("SiteId", queryProperties["DiscoverySiteId"]);
					dictionary.Add("CaseId", queryProperties["DiscoveryCaseId"]);
					dictionary.Add("DiscoveryType", queryProperties["DiscoveryType"]);
					dictionary.Add("SourceType", queryProperties["DiscoveryProviderType"]);
					dictionary.Add("SourceOption", queryProperties["DiscoverySourceOption"] ?? ((object)0));
					dictionary.Add("CorrelationId", ULS.CorrelationGet());
					Dictionary<string, object> dictionary2 = dictionary;
					string value = (string)queryProperties["DiscoverySources"];
					int[] input = null;
					if (!string.IsNullOrWhiteSpace(value))
					{
						input = (from a in ((string)queryProperties["DiscoverySources"]).Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries)
							select int.Parse(a)).ToArray();
					}
					int startIndex = 0;
					int[] arraySubset = GetArraySubset(input, ref startIndex);
					do
					{
						dictionary2["Sources"] = arraySubset;
						SPUserEngagement.WriteLog("DiscoverySearch", dictionary2);
						arraySubset = GetArraySubset(input, ref startIndex);
					}
					while (arraySubset.Length != 0);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17961379u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "EdiscoveryUsageLogHelper.LogUsage: Failed with exception: {0}", Logs.ExceptionInfo(ex));
			}
		}

		private static int[] GetArraySubset(int[] input, ref int startIndex)
		{
			if (input == null || startIndex >= input.Length)
			{
				return new int[0];
			}
			int num = input.Length - startIndex;
			if (num > 300)
			{
				num = 300;
			}
			int[] array = new int[num];
			Array.Copy(input, startIndex, array, 0, num);
			startIndex += num;
			return array;
		}
	}

	internal const string TryCachePropertyName = "TryCache";

	internal const string RestrictToGroupsPropertyName = "RestrictToGroups";

	private QueryProperties _QueryProperties;

	private ISearchQueryServiceApplication _QueryProxy;

	private bool _CorrelationInitialized;

	private bool _ProxyFiltered;

	private QueryInfo _QueryInfo;

	private SPWeb _Web;

	private SPContext _Context;

	private bool _ShouldDisposeWeb;

	private bool _ShouldDisposeSite;

	private SPContext _CurrentContext;

	private static readonly Guid RestrictToGroupsTryAlternateKillSwitch2 = Guid.Parse("261339BF-FB06-47C1-858B-5E1F8FBF669C");

	private bool ignoreSafeQueryPropertiesTemplateUrl = true;

	private VariantConfigurationSnapshot _snapshot;

	private static ISearchResultsCache searchQueryResultsCache;

	[DataMember]
	internal QueryProperties QueryProperties
	{
		get
		{
			return _QueryProperties;
		}
		set
		{
			_QueryProperties = value;
		}
	}

	internal ISearchQueryServiceApplication QueryProxy
	{
		get
		{
			return FilterQueryProxy();
		}
		set
		{
			_QueryProxy = value;
		}
	}

	public QueryInfo QueryInfo
	{
		get
		{
			if (_QueryInfo == null)
			{
				_QueryInfo = new QueryInfo();
			}
			return _QueryInfo;
		}
		internal set
		{
			_QueryInfo = value;
		}
	}

	public IPropertyCollection Properties => _QueryProperties;

	public StringCollection HitHighlightedProperties => _QueryProperties.HitHighlightedProperties;

	[ClientCallableProperty(Name = "HitHighlightedProperties", RequiredRight = ResourceRight.None)]
	public ClientStringCollection HitHighlightedProperties_Client => new ClientStringCollection(_QueryProperties.HitHighlightedProperties);

	public SPSite Site
	{
		get
		{
			if (_Context != null)
			{
				return _Context.Site;
			}
			return null;
		}
	}

	internal SPWebApplication WebApplication
	{
		get
		{
			SPWebApplication result = null;
			if (Site != null)
			{
				result = Site.WebApplication;
			}
			return result;
		}
	}

	public SPUrlZone UrlZone
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return QueryProperties.UrlZone;
		}
		internal set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			QueryProperties.UrlZone = value;
		}
	}

	public Uri SiteContext
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (_Web == null)
			{
				return null;
			}
			Uri uri = new Uri(_Web.Url);
			SPFarm local = SPFarm.Local;
			return local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri, (SPUrlZone?)UrlZone);
		}
		set
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			UrlZone = (SPUrlZone)0;
			if (value == null)
			{
				return;
			}
			try
			{
				SPWeb val = new SPSite(value.ToString()).OpenWeb();
				SetSPContext(val);
				SetWeb(val, shouldDispose: true);
			}
			catch (FileNotFoundException innerException)
			{
				throw new SrhdcNoInternalUrlException(innerException);
			}
		}
	}

	public QueryAuthenticationType AuthenticationType
	{
		get
		{
			return QueryProperties.AuthenticationType;
		}
		set
		{
			QueryProperties.AuthenticationType = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string QueryText
	{
		get
		{
			return QueryProperties.QueryText;
		}
		set
		{
			QueryProperties.QueryText = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string QueryTemplate
	{
		get
		{
			return QueryProperties.QueryTemplate;
		}
		set
		{
			QueryProperties.QueryTemplate = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public Dictionary<string, bool> QueryTemplateParameters => QueryProperties.QueryTemplateParameters;

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool EnableStemming
	{
		get
		{
			return QueryProperties.EnableStemming;
		}
		set
		{
			QueryProperties.EnableStemming = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool EnablePhonetic
	{
		get
		{
			return QueryProperties.EnablePhonetic;
		}
		set
		{
			QueryProperties.EnablePhonetic = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool EnableNicknames
	{
		get
		{
			return QueryProperties.EnableNicknames;
		}
		set
		{
			QueryProperties.EnableNicknames = value;
		}
	}

	public bool IgnoreAllNoiseQuery
	{
		get
		{
			return QueryProperties.IgnoreAllNoiseQuery;
		}
		set
		{
			QueryProperties.IgnoreAllNoiseQuery = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool TrimDuplicates
	{
		get
		{
			return QueryProperties.TrimDuplicates;
		}
		set
		{
			QueryProperties.TrimDuplicates = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int StartRow
	{
		get
		{
			return QueryProperties.StartRow;
		}
		set
		{
			QueryProperties.StartRow = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int RowLimit
	{
		get
		{
			return QueryProperties.RowLimit;
		}
		set
		{
			QueryProperties.RowLimit = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int RowsPerPage
	{
		get
		{
			return QueryProperties.RowsPerPage;
		}
		set
		{
			QueryProperties.RowsPerPage = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int TotalRowsExactMinimum
	{
		get
		{
			return QueryProperties.TotalRowsExactMinimum;
		}
		set
		{
			QueryProperties.TotalRowsExactMinimum = value;
		}
	}

	public int HighlightedSentenceCount
	{
		get
		{
			return QueryProperties.SummaryLength / 90;
		}
		set
		{
			if (value > 10)
			{
				throw new ArgumentOutOfRangeException("value", value, "HighlightedSentenceCount must be between 1 and 10");
			}
			QueryProperties.SummaryLength = value * 90;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int SummaryLength
	{
		get
		{
			return QueryProperties.SummaryLength;
		}
		set
		{
			QueryProperties.SummaryLength = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int MaxSnippetLength
	{
		get
		{
			return QueryProperties.MaxSnippetLength;
		}
		set
		{
			QueryProperties.MaxSnippetLength = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int DesiredSnippetLength
	{
		get
		{
			return QueryProperties.DesiredSnippetLength;
		}
		set
		{
			QueryProperties.DesiredSnippetLength = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int Timeout
	{
		get
		{
			return QueryProperties.Timeout;
		}
		set
		{
			QueryProperties.Timeout = value;
		}
	}

	public KeywordInclusion KeywordInclusion
	{
		get
		{
			return QueryProperties.KeywordInclusion;
		}
		set
		{
			QueryProperties.KeywordInclusion = value;
		}
	}

	public CultureInfo Culture
	{
		get
		{
			return QueryProperties.Culture;
		}
		set
		{
			QueryProperties.Culture = value;
		}
	}

	[ClientCallableProperty(Name = "Culture", RequiredRight = ResourceRight.None)]
	public int Culture_Client
	{
		get
		{
			if (Culture != null)
			{
				return Culture.LCID;
			}
			return -1;
		}
		set
		{
			CultureInfo cultureInfo = null;
			if (value >= 0)
			{
				try
				{
					cultureInfo = new CultureInfo(value);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(120897u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Culture_Client::Constructing CultureInfo from '{0}' failed: {1}", value, ex);
				}
			}
			else
			{
				ULS.SendTraceTag(3991170u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Culture_Client::Constructing CultureInfo from negative values is illegal");
			}
			if (cultureInfo != null)
			{
				Culture = cultureInfo;
			}
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int UILanguage
	{
		get
		{
			return QueryProperties.UILanguage;
		}
		set
		{
			QueryProperties.UILanguage = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string RankingModelId
	{
		get
		{
			return QueryProperties.RankingModelId;
		}
		set
		{
			QueryProperties.RankingModelId = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool EnableInterleaving
	{
		get
		{
			return QueryProperties.EnableInterleaving;
		}
		set
		{
			QueryProperties.EnableInterleaving = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool EnableQueryRules
	{
		get
		{
			return QueryProperties.EnableQueryRules;
		}
		set
		{
			QueryProperties.EnableQueryRules = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool BypassResultTypes
	{
		get
		{
			return QueryProperties.BypassResultTypes;
		}
		set
		{
			QueryProperties.BypassResultTypes = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool ProcessBestBets
	{
		get
		{
			return QueryProperties.ProcessBestBets;
		}
		set
		{
			QueryProperties.ProcessBestBets = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool ProcessPersonalFavorites
	{
		get
		{
			return QueryProperties.ProcessPersonalFavorites;
		}
		set
		{
			QueryProperties.ProcessPersonalFavorites = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool EnableOrderingHitHighlightedProperty
	{
		get
		{
			return QueryProperties.EnableOrderingHitHighlightedProperty;
		}
		set
		{
			QueryProperties.EnableOrderingHitHighlightedProperty = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int HitHighlightedMultivaluePropertyLimit
	{
		get
		{
			return QueryProperties.HitHighlightedMultivaluePropertyLimit;
		}
		set
		{
			QueryProperties.HitHighlightedMultivaluePropertyLimit = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string ClientType
	{
		get
		{
			return QueryProperties.ClientType;
		}
		set
		{
			QueryProperties.ClientType = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string ImpressionID
	{
		get
		{
			return QueryProperties.ImpressionID;
		}
		set
		{
			QueryProperties.ImpressionID = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int BlockDedupeMode
	{
		get
		{
			return QueryProperties.BlockDedupeMode;
		}
		set
		{
			QueryProperties.BlockDedupeMode = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool GenerateBlockRankLog
	{
		get
		{
			return QueryProperties.GenerateBlockRankLog;
		}
		set
		{
			QueryProperties.GenerateBlockRankLog = value;
		}
	}

	public Uri DirectServiceEndpointUri { get; set; }

	public Uri DirectImsEndpointUri
	{
		get
		{
			return QueryProperties.DirectImsEndpointUri;
		}
		set
		{
			QueryProperties.DirectImsEndpointUri = value;
		}
	}

	public QueryPersonalizationData PersonalizationData
	{
		get
		{
			return QueryProperties.PersonalizationData;
		}
		set
		{
			QueryProperties.PersonalizationData = value;
		}
	}

	[ClientCallable(Name = "PersonalizationData")]
	public QueryPersonalizationData PersonalizationData_Client
	{
		get
		{
			return new QueryPersonalizationData(QueryProperties.PersonalizationData.UserId);
		}
		set
		{
			QueryProperties.PersonalizationData = new QueryPersonalizationData(value.UserId);
		}
	}

	public Guid PartitionId
	{
		get
		{
			return QueryProperties.PartitionId;
		}
		set
		{
			QueryProperties.PartitionId = value;
		}
	}

	public SearchProvider ResultsProvider
	{
		get
		{
			return QueryProperties.ResultsProvider;
		}
		set
		{
			QueryProperties.ResultsProvider = value;
		}
	}

	[Obsolete("It's not required to specify which types of ResultTables should be returned anymore, since all of them are returned by default.")]
	public ResultType ResultTypes
	{
		get
		{
			return QueryProperties.ResultTypes;
		}
		set
		{
			QueryProperties.ResultTypes = value;
		}
	}

	public QueryHint Hint
	{
		get
		{
			return QueryProperties.Hint;
		}
		set
		{
			QueryProperties.Hint = value;
		}
	}

	internal string Id
	{
		get
		{
			return QueryProperties.Id;
		}
		set
		{
			QueryProperties.Id = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public Guid SourceId
	{
		get
		{
			return QueryProperties.SourceId;
		}
		set
		{
			QueryProperties.SourceId = value;
		}
	}

	public short Priority
	{
		get
		{
			return QueryProperties.Priority;
		}
		set
		{
			QueryProperties.Priority = value;
		}
	}

	internal Guid IntentQueryId
	{
		get
		{
			return QueryProperties.IntentQueryId;
		}
		set
		{
			QueryProperties.IntentQueryId = value;
		}
	}

	internal string Sid
	{
		get
		{
			return QueryProperties.Sid;
		}
		set
		{
			QueryProperties.Sid = value;
		}
	}

	internal int WcfTimeout
	{
		get
		{
			return QueryProperties.WcfTimeout;
		}
		set
		{
			QueryProperties.WcfTimeout = value;
		}
	}

	internal AlertInfo AlertInfo
	{
		get
		{
			return QueryProperties.AlertInfo;
		}
		set
		{
			QueryProperties.AlertInfo = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string ResultsUrl
	{
		get
		{
			return QueryProperties.ResultsUrl;
		}
		set
		{
			QueryProperties.ResultsUrl = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string QueryTag
	{
		get
		{
			return QueryProperties.QueryTag;
		}
		set
		{
			QueryProperties.QueryTag = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string SafeQueryPropertiesTemplateUrl { get; set; }

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool IgnoreSafeQueryPropertiesTemplateUrl
	{
		get
		{
			return ignoreSafeQueryPropertiesTemplateUrl;
		}
		set
		{
			ignoreSafeQueryPropertiesTemplateUrl = value;
		}
	}

	internal bool IsCacheAble
	{
		get
		{
			bool result = false;
			if (QueryProperties != null && QueryProperties.ContainsKey("TryCache") && (IsAnonymousAccess || IsAuthenticatedAndCacheAble))
			{
				try
				{
					result = (bool)QueryProperties["TryCache"];
				}
				catch (InvalidCastException)
				{
					ULS.SendTraceTag(2122658u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "IsCacheAble property has a non-boolean value hence defaulting to false.");
				}
			}
			return result;
		}
	}

	internal static bool IsAnonymousAccess
	{
		get
		{
			bool result = true;
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			if (currentPrincipal != null && currentPrincipal.Identity != null)
			{
				WindowsIdentity windowsIdentity = currentPrincipal.Identity as WindowsIdentity;
				IIdentity identity = currentPrincipal.Identity;
				IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
				if (windowsIdentity != null)
				{
					result = windowsIdentity.IsAnonymous;
				}
				if (val != null)
				{
					result = !((IIdentity)val).IsAuthenticated;
				}
			}
			return result;
		}
	}

	internal bool IsCBSRestrictToGroupsEnabled => true;

	internal bool IsAuthenticatedAndCacheAble
	{
		get
		{
			if (IsAnonymousAccess || QueryProperties == null || _CurrentContext.Site == null || (SPPersistedObject)(object)_CurrentContext.Site.WebApplication == (SPPersistedObject)null || !_CurrentContext.Site.WebApplication.UseClaimsAuthentication)
			{
				return false;
			}
			object value = null;
			if (!QueryProperties.TryGetValue("RestrictToGroups", out value))
			{
				return false;
			}
			string text = value as string;
			if (string.IsNullOrWhiteSpace(text))
			{
				return false;
			}
			string[] array = text.Split(',');
			foreach (string text2 in array)
			{
				SPClaim val = null;
				try
				{
					val = SPClaimProviderManager.Local.DecodeClaim(text2);
				}
				catch (ArgumentNullException)
				{
				}
				catch (ArgumentException)
				{
				}
				catch (InvalidOperationException)
				{
					ULS.SendTraceTag(4536479u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "Query.ExecuteQuery - invalid operation exception while decoding <name>{0}</name>", text2);
				}
				if (val == null)
				{
					ULS.SendTraceTag(4536480u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "Query.ExecuteQuery - unable to decode claim: <name>{0}</name>", text2);
				}
				else if (DoesCurrentPrincipalHaveClaim(val))
				{
					ULS.SendTraceTag(4477395u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Medium, "Query.ExecuteQuery - <name>{0}</name> is authenticated and in RestrictToGroups <name>{1}</name>", Thread.CurrentPrincipal.Identity.Name, val);
					return true;
				}
			}
			ULS.SendTraceTag(4477396u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Medium, "Query.ExecuteQuery - <name>{0}</name> is authenticated but not in RestrictToGroups <name>{1}</name>", Thread.CurrentPrincipal.Identity.Name, text);
			return false;
		}
	}

	internal static ISearchResultsCache GetSearchQueryResultsCache => searchQueryResultsCache;

	public PagingCookie PagingCookie
	{
		get
		{
			return QueryProperties.PagingCookie;
		}
		set
		{
			QueryProperties.PagingCookie = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool ShowPeopleNameSuggestions
	{
		get
		{
			return QueryProperties.ShowPeopleNameSuggestions;
		}
		set
		{
			QueryProperties.ShowPeopleNameSuggestions = value;
		}
	}

	protected void SetDefaults()
	{
		SetDefaults(null);
	}

	protected void SetDefaults(SPWeb web)
	{
		QueryProperties = CreateQueryProperties();
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			if (web != null)
			{
				SetWeb(web);
			}
			else
			{
				SetWeb(SPContext.Current.Web);
			}
			SetCurrentSPContext();
		}
		QueryProperties.IsUserAdmin = SPFarm.Local.CurrentUserIsAdministrator();
	}

	protected void SetConfigurableDefaults()
	{
		QueryProperties.SetConfigurableDefaults(QueryProxy);
	}

	internal abstract QueryProperties CreateQueryProperties();

	internal abstract ISearchQueryServiceApplication CreateQueryProxy(string Application);

	internal virtual ISearchQueryServiceApplication CreateQueryProxy(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPServiceContext context = SPServiceContext.GetContext(site);
		return CreateQueryProxy(context);
	}

	internal virtual ISearchQueryServiceApplication CreateQueryProxy(SPContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		SPServiceContext context2 = SPServiceContext.GetContext(context.Site);
		return CreateQueryProxy(context2);
	}

	internal virtual void PreQueryExecute()
	{
		if (QueryProperties.ContractVersion == null)
		{
			QueryProperties.ContractVersion = QueryProperties.CurrentContractVersion;
		}
		QueryProperties.OptimizePropertySerialization();
		if (_Context != null)
		{
			QueryProperties.PartitionId = GetPartitionId((SearchServiceApplicationProxy)_QueryProxy, _Context.Site);
		}
		if (!QueryProperties.ValidateClientType())
		{
			ULS.SendTraceTag(2446413u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Invalid client type {0}; setting client type to Unknown", ClientType);
			ClientType = QueryLogClientType.Unknown.ToString();
		}
	}

	internal ISearchQueryServiceApplication CreateQueryProxy(ServerContext Context)
	{
		if (Context == null)
		{
			throw new ArgumentNullException("Context");
		}
		return CreateQueryProxy(Context.ServiceContext);
	}

	internal ISearchQueryServiceApplication CreateQueryProxy(SPServiceContext ServiceContext)
	{
		if (Properties != null && Properties.ContainsKey("ServiceFilter"))
		{
			return SearchServiceApplicationProxyFilter.GetProxy(ServiceContext, Properties["ServiceFilter"] as string);
		}
		return SearchServiceApplicationProxy.GetProxy(ServiceContext);
	}

	private ISearchQueryServiceApplication FilterQueryProxy()
	{
		if (!_ProxyFiltered && Properties != null && Properties.ContainsKey("ServiceFilter"))
		{
			_QueryProxy = SearchServiceApplicationProxyFilter.GetProxy(SPServiceContext.GetContext(_Context.Site), Properties["ServiceFilter"] as string);
			_ProxyFiltered = true;
		}
		return _QueryProxy;
	}

	internal virtual void SetQueryAuditData()
	{
		AuditEvent(null);
	}

	internal void AuditEvent(string constraint)
	{
		//IL_006e: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (_Context == null || _Context.Site == null)
		{
			return;
		}
		SPAudit audit = _Context.Site.Audit;
		audit.UseAuditFlagCache = true;
		if ((audit.AuditFlags & 0x2000) == 0)
		{
			return;
		}
		try
		{
			audit.WriteAuditEvent((SPAuditEventType)15, (string)null, $"query='{QueryProperties.QueryText}';constraint='{(string.IsNullOrEmpty(constraint) ? string.Empty : constraint)}'");
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(5579782u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Writing audit event failed with exception message '{0}'", Logs.ExceptionInfo((Exception)(object)ex2));
		}
	}

	internal void SetSPContext(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		_Context = SPContext.GetContext(web);
	}

	internal void SetCurrentSPContext()
	{
		_CurrentContext = SPContext.Current;
	}

	internal void SetWeb(SPWeb web)
	{
		SetWeb(web, shouldDispose: false);
	}

	internal SPWeb GetWeb()
	{
		return _Web;
	}

	internal void SetWeb(SPWeb web, bool shouldDispose)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		bool flag = true;
		if (_Web != null && _Web.Language != UILanguage && UILanguage != 0)
		{
			flag = false;
		}
		DisposeWeb();
		_ShouldDisposeWeb = shouldDispose;
		_ShouldDisposeSite = shouldDispose;
		_Web = web;
		if (_Context == null)
		{
			SetSPContext(web);
		}
		QueryProperties queryProperties = QueryProperties;
		queryProperties.WebId = web.ID;
		queryProperties.SiteId = _Context.Site.ID;
		if (((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)137439019008L))
		{
			queryProperties.WebTemplate = web.WebTemplate;
		}
		if (((SPSecurableObject)web.Site.RootWeb).DoesUserHavePermissions((SPBasePermissions)137439019008L))
		{
			queryProperties.RootWebTemplate = web.Site.RootWeb.WebTemplate;
		}
		if (flag)
		{
			queryProperties.UILanguage = (int)web.Language;
		}
		queryProperties.FarmId = SearchObjectOwner.LocalSPFarmId;
		QueryProperties.UrlZone = (SPUrlZone)0;
		SPAlternateUrl val = SPAlternateUrl.Lookup(new Uri(web.Url));
		if (val != null)
		{
			QueryProperties.UrlZone = val.UrlZone;
		}
		SearchServiceApplicationProxy searchServiceApplicationProxy = QueryProxy as SearchServiceApplicationProxy;
		if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null)
		{
			QueryProperties.PartitionId = GetPartitionId(searchServiceApplicationProxy, _Context.Site);
			QueryProperties.MergeWithDefaultPartition = searchServiceApplicationProxy.MergeWithDefaultPartition;
		}
		else
		{
			QueryProperties.PartitionId = GetPartitionId(_Context.Site);
		}
		LookupUserLicensedForEnterpriseSearch(web);
		LookupUserLicensedForMySites(web);
	}

	private void LookupUserLicensedForEntity(SPWeb web, string licensableEntity, string queryProperty)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.Site != null && (SPPersistedObject)(object)web.Site.WebApplication != (SPPersistedObject)null)
		{
			bool flag = web.Site.WebApplication.IsUserLicensedForEntity(licensableEntity);
			QueryProperties[queryProperty] = flag;
			ULS.SendTraceTag(3007005u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "User is licensed for {0}: {1}", licensableEntity, flag);
		}
		else
		{
			QueryProperties[queryProperty] = null;
			ULS.SendTraceTag(3007006u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Unable to determine if User is licensed for {0} because {1} for web with ID {2} at {3}", licensableEntity, (web.Site == null) ? "web.Site = null" : "web.Site.WebApplication = null.", web.ID.ToString(), web.Url);
		}
	}

	private void LookupUserLicensedForEnterpriseSearch(SPWeb web)
	{
		LookupUserLicensedForEntity(web, "EntSearch", "_IsEntSearchLicensed");
	}

	private void LookupUserLicensedForMySites(SPWeb web)
	{
		LookupUserLicensedForEntity(web, "MySites", "_IsMySitesLicensed");
	}

	internal static Guid GetPartitionId(SearchServiceApplicationProxy proxy, SPSite site)
	{
		if (SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)proxy) == SPPartitionOptions.UnPartitioned)
		{
			return Guid.Empty;
		}
		return GetPartitionId(site);
	}

	internal static Guid GetPartitionId(SPSite site)
	{
		if (site.SiteSubscription != null && site.SiteSubscription.Id.Id != Guid.Empty)
		{
			return site.SiteSubscription.Id.Id;
		}
		return SPServiceApplicationUtilities.DefaultPartitionId;
	}

	internal void DisposeWeb()
	{
		if (_ShouldDisposeWeb && _Web != null)
		{
			SPSite site = _Web.Site;
			_Web.Close();
			if (site != null && _ShouldDisposeSite)
			{
				site.Close();
			}
			_ShouldDisposeWeb = false;
		}
		_Web = null;
	}

	internal virtual void LogQueryDataForSuggestions(StringCollection suggestions)
	{
		LogQueryDataCommon();
		QueryInfo.Definitions = false;
		QueryInfo.DidYouMeanReturned = false;
		QueryInfo.DidYouMean = string.Empty;
		QueryInfo.NumBestBets = 0;
		QueryInfo.NumHighConfidenceResults = 0;
		if (suggestions == null)
		{
			QueryInfo.NumResults = 0L;
			QueryInfo.TotalResults = 0L;
		}
		else
		{
			QueryInfo.NumResults = suggestions.Count;
			QueryInfo.TotalResults = suggestions.Count;
		}
	}

	internal virtual void LogQueryData(ResultTableCollection ResultsCollection)
	{
		LogQueryDataCommon();
		if (ResultsCollection == null)
		{
			QueryInfo.Definitions = false;
			QueryInfo.DidYouMeanReturned = false;
			QueryInfo.DidYouMean = string.Empty;
			QueryInfo.NumBestBets = 0;
			QueryInfo.NumHighConfidenceResults = 0;
			QueryInfo.NumResults = 0L;
			QueryInfo.TotalResults = 0L;
			return;
		}
		QueryInfo.Definitions = ResultsCollection.Definition != null && ResultsCollection.Definition.Length > 0;
		QueryInfo.DidYouMeanReturned = !string.IsNullOrEmpty(ResultsCollection.SpellingSuggestion);
		QueryInfo.DidYouMean = ResultsCollection.SpellingSuggestion;
		ResultTable resultTable = ResultsCollection.Filter("TableType", ResultType.SpecialTermResults).FirstOrDefault();
		QueryInfo.NumBestBets = resultTable?.RowCount ?? 0;
		ResultTable resultTable2 = ResultsCollection.Filter("TableType", ResultType.HighConfidenceResults).FirstOrDefault();
		QueryInfo.NumHighConfidenceResults = resultTable2?.RowCount ?? 0;
		ResultTable resultTable3 = ResultsCollection.Filter("TableType", ResultType.RelevantResults).FirstOrDefault();
		if (resultTable3 != null)
		{
			QueryInfo.NumResults = resultTable3.RowCount;
			QueryInfo.TotalResults = resultTable3.TotalRows;
		}
		else
		{
			QueryInfo.NumResults = 0L;
			QueryInfo.TotalResults = 0L;
		}
	}

	private void LogQueryDataCommon()
	{
		QueryInfo.LogType = QueryLogType.Query;
		QueryInfo.AdvancedSearch = false;
		QueryInfo.ItemsPerPage = QueryProperties.RowLimit;
		QueryInfo.QueryCulture = ((QueryProperties.Culture == null) ? "en-us" : QueryProperties.Culture.Name);
		QueryInfo.QueryGuid = Guid.NewGuid().ToString();
		QueryInfo.QueryServer = "N/A";
		QueryInfo.QueryString = QueryProperties.QueryText;
		QueryInfo.SearchTime = DateTime.Now;
		QueryInfo.ClickTime = DateTime.Now;
		QueryInfo.SiteGuid = ((Site != null) ? Site.ID.ToString() : string.Empty);
		QueryInfo.TenantId = QueryProperties.PartitionId;
		QueryInfo.UserName = Thread.CurrentPrincipal.Identity.Name;
		QueryInfo.StartItem = StartRow + 1;
		HttpContext current = HttpContext.Current;
		if (string.IsNullOrEmpty(QueryInfo.SessionId))
		{
			QueryInfo.SessionId = Guid.NewGuid().ToString();
		}
		if (current != null)
		{
			QueryInfo.ReferrerUrl = ((current.Request.UrlReferrer != null) ? current.Request.UrlReferrer.GetLeftPart(UriPartial.Path) : string.Empty);
			QueryInfo.ResultsUrl = ((SPAlternateUrl.ContextUri != null) ? SPAlternateUrl.ContextUri.ToString() : string.Empty);
		}
	}

	private void TranslateInternalToBackwardCompatibleExceptions(ResultTableCollection results)
	{
		if (results == null || results.InternalQueryErrors == null || results.InternalQueryErrors.Count == 0)
		{
			return;
		}
		results.QueryErrors = new Dictionary<string, Exception>();
		foreach (KeyValuePair<string, SearchServiceApplicationFault> internalQueryError in results.InternalQueryErrors)
		{
			Exception backwardCompatibleException = ExceptionUtilities.GetBackwardCompatibleException(internalQueryError.Value);
			if (backwardCompatibleException != null)
			{
				results.QueryErrors[internalQueryError.Key] = backwardCompatibleException;
			}
		}
	}

	internal void CorrelationStart()
	{
		if (_CorrelationInitialized)
		{
			ULS.SendTraceTag(1718040950u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Query::CorrelationStart _CorrelationInitialized is true. So correlation already started");
			return;
		}
		Guid guid = ULS.CorrelationGet();
		if (guid != Guid.Empty)
		{
			ULS.SendTraceTag(1718040951u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Query::CorrelationStart _CorrelationInitialized is false. ULS indicates that correlation already started. Do not start a new correlation");
			return;
		}
		Guid guid2 = Guid.NewGuid();
		ULS.SendTraceTag(1718040952u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query::CorrelationStart ULS.CorrelationGet() is null or Guid.Empty. So starting a new correlation {0}", guid2.ToString());
		ULS.CorrelationStart(guid2);
		_CorrelationInitialized = true;
	}

	internal void CorrelationEnd()
	{
		if (_CorrelationInitialized)
		{
			ULS.SendTraceTag(1718040953u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Query::CorrelationEnd Ending correlation");
			ULS.CorrelationEnd();
			_CorrelationInitialized = false;
		}
	}

	internal Query()
	{
	}

	[Obsolete]
	internal Query(string Application)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException();
		}
		SearchServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)local.ServiceProxies).GetValue<SearchServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new SearchServiceNotFoundException();
		}
		SearchServiceApplicationProxy searchServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<SearchServiceApplicationProxy>(Application);
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
			searchServiceApplicationProxy = context.GetDefaultProxy(typeof(SearchServiceApplicationProxy)) as SearchServiceApplicationProxy;
		}
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			throw new SearchServiceNotFoundException();
		}
		QueryProxy = searchServiceApplicationProxy;
		SetDefaults();
		SetConfigurableDefaults();
	}

	public Query(SPSite siteCollection)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		SPWeb val = siteCollection.OpenWeb();
		SetSPContext(val);
		QueryProxy = CreateQueryProxy(_Context);
		SetDefaults();
		SetWeb(val, shouldDispose: true);
		_ShouldDisposeSite = false;
		UrlZone = _Context.Site.Zone;
		SetConfigurableDefaults();
	}

	public Query(SPWeb web)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)137438953472L);
		try
		{
			if (web == null && SPContext.Current != null)
			{
				web = SPContext.Current.Web;
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SetSPContext(web);
			QueryProxy = CreateQueryProxy(_Context);
			SetDefaults(web);
			SetWeb(web);
			UrlZone = _Context.Site.Zone;
			SetConfigurableDefaults();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public Query(ServerContext context)
	{
		QueryProxy = CreateQueryProxy(context);
		SetDefaults();
		SetConfigurableDefaults();
	}

	public Query(SearchServiceApplicationProxy Proxy)
	{
		if ((SPPersistedObject)(object)Proxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("Proxy");
		}
		QueryProxy = Proxy;
		SetDefaults();
		SetConfigurableDefaults();
	}

	internal Query(SearchServiceApplication application)
	{
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("application");
		}
		QueryProxy = application;
		SetDefaults();
		SetConfigurableDefaults();
	}

	internal virtual void SerializeQuery(XmlTextWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("Query");
		xmlWriter.WriteAttributeString("Culture", QueryProperties.Culture.Name);
		xmlWriter.WriteAttributeString("EnableStemming", Convert.ToString(QueryProperties.EnableStemming, CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("EnablePhonetic", Convert.ToString(QueryProperties.EnablePhonetic, CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("EnableNicknames", Convert.ToString(QueryProperties.EnableNicknames, CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("IgnoreAllNoiseQuery", Convert.ToString(QueryProperties.IgnoreAllNoiseQuery, CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("SummaryLength", Convert.ToString(QueryProperties.SummaryLength, NumberFormatInfo.InvariantInfo));
		xmlWriter.WriteAttributeString("MaxSnippetLength", Convert.ToString(QueryProperties.MaxSnippetLength, NumberFormatInfo.InvariantInfo));
		xmlWriter.WriteAttributeString("DesiredSnippetLength", Convert.ToString(QueryProperties.DesiredSnippetLength, NumberFormatInfo.InvariantInfo));
		xmlWriter.WriteAttributeString("KeywordInclusion", Convert.ToString((int)QueryProperties.KeywordInclusion, CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("QueryText", QueryProperties.QueryText);
		xmlWriter.WriteAttributeString("QueryTemplate", QueryProperties.QueryTemplate);
		xmlWriter.WriteAttributeString("TrimDuplicates", Convert.ToString(QueryProperties.TrimDuplicates, CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("Site", (_Context != null && _Context.Site != null) ? _Context.Site.ID.ToString() : "");
		xmlWriter.WriteAttributeString("Web", (_Web != null) ? _Web.ID.ToString() : "");
	}

	internal virtual void DeserializeQuery(XmlTextReader xmlReader)
	{
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		string text = xmlReader.GetAttribute("Culture");
		if (string.IsNullOrEmpty(text))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "Culture");
			text = string.Empty;
		}
		QueryProperties.Culture = CultureInfo.CreateSpecificCulture(text);
		string attribute = xmlReader.GetAttribute("EnableStemming");
		if (string.IsNullOrEmpty(attribute))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "EnableStemming");
			QueryProperties.EnableStemming = true;
		}
		else
		{
			QueryProperties.EnableStemming = Convert.ToBoolean(attribute, CultureInfo.InvariantCulture);
		}
		string attribute2 = xmlReader.GetAttribute("EnablePhonetic");
		if (string.IsNullOrEmpty(attribute2))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "EnablePhonetic");
			QueryProperties.EnablePhonetic = false;
		}
		else
		{
			QueryProperties.EnablePhonetic = Convert.ToBoolean(attribute2, CultureInfo.InvariantCulture);
		}
		string attribute3 = xmlReader.GetAttribute("EnableNicknames");
		if (string.IsNullOrEmpty(attribute3))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "EnableNicknames");
			QueryProperties.EnableNicknames = false;
		}
		else
		{
			QueryProperties.EnableNicknames = Convert.ToBoolean(attribute3, CultureInfo.InvariantCulture);
		}
		string attribute4 = xmlReader.GetAttribute("IgnoreAllNoiseQuery");
		if (string.IsNullOrEmpty(attribute4))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "IgnoreAllNoiseQuery");
			QueryProperties.IgnoreAllNoiseQuery = true;
		}
		else
		{
			QueryProperties.IgnoreAllNoiseQuery = Convert.ToBoolean(attribute4, CultureInfo.InvariantCulture);
		}
		string attribute5 = xmlReader.GetAttribute("SummaryLength");
		if (string.IsNullOrEmpty(attribute5))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "SummaryLength");
			QueryProperties.SummaryLength = 180;
		}
		else
		{
			QueryProperties.SummaryLength = Convert.ToInt32(attribute5, CultureInfo.InvariantCulture);
		}
		string attribute6 = xmlReader.GetAttribute("MaxSnippetLength");
		if (string.IsNullOrEmpty(attribute6))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "MaxSnippetLength");
			QueryProperties.MaxSnippetLength = 180;
		}
		else
		{
			QueryProperties.DesiredSnippetLength = Convert.ToInt32(attribute6, CultureInfo.InvariantCulture);
		}
		string attribute7 = xmlReader.GetAttribute("DesiredSnippetLength");
		if (string.IsNullOrEmpty(attribute7))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "DesiredSnippetLength");
			QueryProperties.DesiredSnippetLength = 90;
		}
		else
		{
			QueryProperties.DesiredSnippetLength = Convert.ToInt32(attribute7, CultureInfo.InvariantCulture);
		}
		string attribute8 = xmlReader.GetAttribute("KeywordInclusion");
		if (string.IsNullOrEmpty(attribute8))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "KeywordInclusion");
			int keywordInclusion = (int)Configuration.KeywordInclusion;
			QueryProperties.KeywordInclusion = (KeywordInclusion)keywordInclusion;
		}
		else
		{
			QueryProperties.KeywordInclusion = (KeywordInclusion)Convert.ToInt32(attribute8, CultureInfo.InvariantCulture);
		}
		QueryProperties.QueryTemplate = xmlReader.GetAttribute("QueryTemplate");
		QueryProperties.QueryText = xmlReader.GetAttribute("QueryText");
		if (string.IsNullOrEmpty(QueryProperties.QueryText))
		{
			if (string.IsNullOrEmpty(QueryProperties.QueryTemplate))
			{
				SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.High, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "QueryText");
			}
			else
			{
				SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "QueryText");
			}
		}
		string attribute9 = xmlReader.GetAttribute("TrimDuplicates");
		if (string.IsNullOrEmpty(attribute9))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "TrimDuplicates");
			QueryProperties.TrimDuplicates = true;
		}
		else
		{
			QueryProperties.TrimDuplicates = Convert.ToBoolean(attribute9);
		}
		string attribute10 = xmlReader.GetAttribute("Site");
		string attribute11 = xmlReader.GetAttribute("Web");
		if (!string.IsNullOrEmpty(attribute10) && !string.IsNullOrEmpty(attribute11))
		{
			Guid guid = new Guid(attribute11);
			Guid guid2 = new Guid(attribute10);
			if (guid != Guid.Empty && guid2 != Guid.Empty)
			{
				SPWeb val = new SPSite(guid2, UrlZone).OpenWeb(guid);
				SetSPContext(val);
				SetWeb(val, shouldDispose: true);
			}
		}
	}

	internal static TimeSpan? GetQueryWcfTimeout(int timeoutInMilliseconds, int wcfTimeoutInMilliseconds)
	{
		if (timeoutInMilliseconds == 0)
		{
			return TimeSpan.MaxValue;
		}
		if (wcfTimeoutInMilliseconds != 120000)
		{
			return new TimeSpan(0, 0, 0, 0, wcfTimeoutInMilliseconds);
		}
		if (timeoutInMilliseconds > 120000)
		{
			return new TimeSpan(0, 0, 0, 0, timeoutInMilliseconds);
		}
		return null;
	}

	[Obsolete("Use SearchExecutor.ExecuteQuery instead")]
	public virtual ResultTableCollection Execute()
	{
		if (string.IsNullOrEmpty(Id))
		{
			Id = Guid.NewGuid().ToString();
		}
		QueryProperties.EnableQueryRules = false;
		QueryProperties.ProcessBestBets = (QueryProperties.ResultTypes & ResultType.SpecialTermResults) != 0;
		QueryProperties.ContractVersion = SPSearchUtility.O14Point5ContractVersion;
		ResultTableCollection resultTableCollection = ExecuteQuery();
		DoPostQueryResultProcessing(resultTableCollection);
		resultTableCollection.O14BackwardsCompatibleMode = true;
		resultTableCollection.RequestedTypes = ResultTypes;
		return resultTableCollection;
	}

	internal string GetFarmId()
	{
		Guid guid = Guid.Empty;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			guid = ((SPPersistedObject)local).Id;
		}
		return guid.ToString();
	}

	internal string GetCurrentTenantId()
	{
		Guid guid = Guid.Empty;
		if (_CurrentContext != null && _CurrentContext.SiteSubscription != null && _CurrentContext.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
		{
			guid = _CurrentContext.SiteSubscription.Id.Id;
		}
		return guid.ToString();
	}

	internal Guid GetTenantId()
	{
		Guid result = Guid.Empty;
		if (_CurrentContext != null && _CurrentContext.SiteSubscription != null && _CurrentContext.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
		{
			result = _CurrentContext.SiteSubscription.Id.Id;
		}
		return result;
	}

	internal VariantConfigurationSnapshot GetFlightingSnapshot()
	{
		if (_snapshot != null)
		{
			return _snapshot;
		}
		try
		{
			_snapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[2]
			{
				new KeyValuePair<string, string>("farm", GetFarmId()),
				new KeyValuePair<string, string>("tenant", GetCurrentTenantId())
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4477393u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "Query.GetFlightingSnapshot - unexpected error: {0}", ex.ToString());
		}
		return _snapshot;
	}

	internal static bool DoesCurrentPrincipalHaveClaim(SPClaim desiredClaim)
	{
		if (desiredClaim == null)
		{
			throw new ArgumentNullException("desiredClaim");
		}
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		IClaimsPrincipal val = (IClaimsPrincipal)((currentPrincipal is IClaimsPrincipal) ? currentPrincipal : null);
		if (val != null)
		{
			foreach (IClaimsIdentity identity in val.Identities)
			{
				foreach (Claim claim in identity.Claims)
				{
					if (claim.Value.Equals(desiredClaim.Value, StringComparison.OrdinalIgnoreCase) && claim.ClaimType.Equals(desiredClaim.ClaimType, StringComparison.OrdinalIgnoreCase) && claim.OriginalIssuer.Equals(desiredClaim.OriginalIssuer, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	internal void AugmentAlternateGroupClaims()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current == (SPServiceContext)null)
		{
			return;
		}
		object value = null;
		if (QueryProperties == null || !QueryProperties.TryGetValue("RestrictToGroups", out value))
		{
			return;
		}
		string text = value as string;
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		int num = 0;
		string[] array = text.Split(',');
		foreach (string text2 in array)
		{
			SPClaim val = null;
			try
			{
				val = SPClaimProviderManager.Local.DecodeClaim(text2);
			}
			catch (ArgumentNullException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (InvalidOperationException)
			{
				ULS.SendTraceTag(20727636u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "Query.ExecuteQuery - invalid operation exception while decoding <name>{0}</name>", text2);
			}
			if (val == null)
			{
				ULS.SendTraceTag(20727637u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "Query.ExecuteQuery - unable to decode claim: <name>{0}</name>", text2);
				continue;
			}
			SPClaim val2 = GroupIdMapper.TryGetAlternateGroupClaim(val, current);
			if (val2 != null)
			{
				num++;
				string text3 = SPClaimProviderManager.Local.EncodeClaim(val2);
				text = text + "," + text3;
			}
		}
		if (num > 0)
		{
			QueryProperties["RestrictToGroups"] = text;
			ULS.SendTraceTag(20727638u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Medium, "Query.ExecuteQuery - RestrictToGroups property was augmented with {0} alternate group claim(s): <name>{1}</name>", num, text);
		}
	}

	internal static void SetSearchQueryResultsCache(SPWebApplication webApp)
	{
		if (GetSearchQueryResultsCache == null)
		{
			searchQueryResultsCache = CacheResultsFactory.GetSearchResultsCache(webApp);
		}
	}

	internal void PreQueryAppendProperties()
	{
		try
		{
			List<string> catalogPropertiesToRetrieve = CatalogUrlRewriter.GetCatalogPropertiesToRetrieve(_CurrentContext);
			if (catalogPropertiesToRetrieve == null || !QueryProperties.ContainsKey("SelectProperties"))
			{
				return;
			}
			StringCollection stringCollection = (StringCollection)QueryProperties["SelectProperties"];
			HashSet<string> hashSet = new HashSet<string>(stringCollection.OfType<string>(), StringComparer.OrdinalIgnoreCase);
			foreach (string item in catalogPropertiesToRetrieve)
			{
				if (!hashSet.Contains(item))
				{
					stringCollection.Add(item);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2232405u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query.ExecuteQuery - Failed to fetch extra properties for catalog connections. {0}", Logs.ExceptionInfo(ex));
		}
	}

	public static bool ShouldTrimSelectProperties(KeywordQueryProperties keywordQueryProperties)
	{
		if (keywordQueryProperties != null && keywordQueryProperties.ContainsKey("TrimSelectProperties") && keywordQueryProperties["TrimSelectProperties"] is string text && (text.Equals("true", StringComparison.OrdinalIgnoreCase) || text.Equals("1", StringComparison.OrdinalIgnoreCase)))
		{
			ULS.SendTraceTag(20321311u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "TrimSelectProperties is set to true");
			return true;
		}
		return false;
	}

	internal ResultTableCollection ExecuteQuery()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected O, but got Unknown
		try
		{
			CorrelationStart();
			AppPermissionProvider.CheckQueryAsUserIgnoreAppPrincipal(this);
			QueryProperties.VerifySourceIdIsValidForLicenseContext();
			if (ClientType == "DiscoverySearch")
			{
				EdiscoveryUsageLogHelper.LogUsage(QueryProperties);
				if (SPAuditLog.Enabled)
				{
					SharePointAuditRecord val = new SharePointAuditRecord();
					((BaseAuditRecord)val).Operation = ((object)(SharePointAuditOperation)83).ToString();
					SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val);
				}
			}
			ResultTableCollection resultTableCollection = null;
			ISearchQueryServiceApplication queryProxy = QueryProxy;
			if (Culture != null)
			{
				ULS.SendTraceTag(120898u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Execute::Final query language is: {0}", Culture.LCID);
			}
			PreQueryAppendProperties();
			SearchResultsCacheWrapper searchResultsCacheWrapper = null;
			if (!SPKillSwitch.IsActivated(RestrictToGroupsTryAlternateKillSwitch2, "2016-11-25", "RestrictToGroupsTryAlternateKillSwitch2"))
			{
				AugmentAlternateGroupClaims();
			}
			if (IsCacheAble && Site != null && (SPPersistedObject)(object)Site.WebApplication != (SPPersistedObject)null)
			{
				SetSearchQueryResultsCache(Site.WebApplication);
				searchResultsCacheWrapper = new SearchResultsCacheWrapper(this, GetSearchQueryResultsCache);
				if (searchResultsCacheWrapper != null)
				{
					try
					{
						resultTableCollection = searchResultsCacheWrapper.Get();
					}
					catch (NotSupportedException)
					{
						ULS.SendTraceTag(8746320u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Unexpected, "Query.ExecuteQuery - Cache result not supported.");
						searchResultsCacheWrapper = null;
					}
					if (resultTableCollection != null)
					{
						ULS.SendTraceTag(1401370u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Medium, "Query.ExecuteQuery - Cache Hit - Results found in cache. ");
					}
				}
			}
			SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)queryProxy;
			string resultsUrl = ResultsUrl;
			if (string.IsNullOrEmpty(resultsUrl))
			{
				resultsUrl = QueryInfo.ResultsUrl;
			}
			try
			{
				if (!SPKillSwitch.IsActivated(SearchServiceApplicationProxy.ForceLocalEvaluationKillswitch, "2017-7-10", "ForceLocalEvaluationKillswitch"))
				{
					Properties["OriginalResultsUrl"] = resultsUrl;
				}
				ResultsUrl = (string.IsNullOrEmpty(resultsUrl) ? string.Empty : new Uri(resultsUrl).GetLeftPart(UriPartial.Path));
			}
			catch (UriFormatException ex2)
			{
				ULS.SendTraceTag(1884818u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query.ExecuteQuery - ResultsUrl can not be logged since it is malformed: {0}", Logs.ExceptionInfo((Exception)ex2));
				ResultsUrl = string.Empty;
			}
			QueryProperties.CorrelationId = ULS.CorrelationGet();
			using (new DirectEndpointAddressBehavior(searchServiceApplicationProxy, DirectServiceEndpointUri))
			{
				if (searchResultsCacheWrapper == null || !searchResultsCacheWrapper.IsCached)
				{
					PreQueryExecute();
					SPServiceContext val2 = null;
					val2 = ((_Context != null) ? SPServiceContext.GetContext(_Context.Site) : SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default));
					SPServiceContextScope val3 = new SPServiceContextScope(val2);
					try
					{
						resultTableCollection = queryProxy.Execute(QueryProperties);
						foreach (ResultTable item in resultTableCollection)
						{
							if (!(item.TableType == "RelevantResults") || item.Table == null || item.Table.Rows == null || item.Table.Columns == null || !item.Table.Columns.Contains("Path"))
							{
								continue;
							}
							foreach (DataRow row in item.Table.Rows)
							{
								if (row != null)
								{
									string text = row["Path"] as string;
									if (!string.IsNullOrEmpty(text))
									{
										text = SPResourcePath.FromDecodedUrl(text).ToUri().ToString();
										row["Path"] = text;
									}
								}
							}
						}
						if (IsCacheAble && searchResultsCacheWrapper != null && !searchResultsCacheWrapper.IsException)
						{
							searchResultsCacheWrapper.Put(resultTableCollection);
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				if (searchResultsCacheWrapper != null)
				{
					resultTableCollection.Properties["IsCached"] = searchResultsCacheWrapper.IsCached;
					if (IsCacheAble && !searchResultsCacheWrapper.IsCached)
					{
						ULS.SendTraceTag(2434964u, ULSCat.msoulscat_SEARCH_QueryCache, ULSTraceLevel.Medium, "Query::ExecuteQuery : IsCached == false even though the query is CacheAble. It might mean first hit or issues with Distributed Cache.");
					}
				}
			}
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				using XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter);
				if (!ShouldTrimSelectProperties(QueryProperties as KeywordQueryProperties))
				{
					SerializeQuery(xmlWriter);
					resultTableCollection.Properties["SerializedQuery"] = stringWriter.ToString();
				}
			}
			TranslateInternalToBackwardCompatibleExceptions(resultTableCollection);
			string text2 = null;
			if (resultTableCollection.Properties != null && resultTableCollection.Properties.TryGetValue("Constellation", out var value))
			{
				text2 = value as string;
			}
			SearchServiceApplication.ReportQueryTags(((SPPersistedObject)searchServiceApplicationProxy).Id, QueryProperties, "Proxy", text2);
			string text3 = QueryProperties.QueryText;
			if (QueryProperties is KeywordQueryProperties keywordQueryProperties)
			{
				text3 += (string.IsNullOrEmpty(keywordQueryProperties.HiddenConstraints) ? "" : $" HiddenConstraints:{keywordQueryProperties.HiddenConstraints}");
				text3 += (string.IsNullOrEmpty(keywordQueryProperties.QueryTemplate) ? "" : $"QueryTemplate:{keywordQueryProperties.QueryTemplate}");
			}
			ULSEvent.eventOMQueryDone.Send(((SPPersistedObject)searchServiceApplicationProxy).Id.ToString(), ULS.CorrelationGet().ToString(), (text3.Length > 2048) ? text3.Substring(0, 2048) : text3, resultTableCollection.ElapsedTime, resultTableCollection.IMSProxyTime, resultTableCollection.QueryProcessingTime, resultTableCollection.QueryMachine, RowLimit, text2);
			LogQueryData(resultTableCollection);
			return resultTableCollection;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4477397u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ExecuteQuery: Failed with exception: {0}", Logs.ExceptionInfo(ex3));
			throw;
		}
		finally
		{
			if (QueryProperties != null)
			{
				QueryProperties.SerializedPropertyBag = null;
			}
			CorrelationEnd();
		}
	}

	internal void DoPostQueryResultProcessing(ResultTableCollection results)
	{
		if (results != null && !QueryProperties.ContainsKey("DoNotOverwriteCatalogPath"))
		{
			try
			{
				bool flag = QueryProperties.ContainsKey("UpdateLinksForCatalogItems") && (bool)QueryProperties["UpdateLinksForCatalogItems"];
				CatalogUrlRewriter.RewriteUrls(results, _CurrentContext, flag);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2495169u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DoPostQueryResultProcessing: RewriteUrls failed with exception: {0}", Logs.ExceptionInfo(ex));
			}
		}
	}

	public PropertyInformation[] GetProperties()
	{
		return QueryProxy.GetProperties(QueryProperties);
	}

	public ScopeInformation[] GetScopes()
	{
		return QueryProxy.GetScopes(QueryProperties);
	}

	public StringCollection GetQuerySuggestions(int iNumberOfSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters)
	{
		if (SearchCommon.IsUserAnonymous)
		{
			return new StringCollection();
		}
		QuerySuggestionResults querySuggestionsWithResults = QueryProxy.GetQuerySuggestionsWithResults(QueryProperties, iNumberOfSuggestions, 0, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms: false);
		StringCollection stringCollection = new StringCollection();
		QuerySuggestionQuery[] queries = querySuggestionsWithResults.Queries;
		for (int i = 0; i < queries.Length; i++)
		{
			stringCollection.Add(queries[i].Query);
		}
		LogQueryDataForSuggestions(stringCollection);
		return stringCollection;
	}

	[ClientCallable]
	public QuerySuggestionResults GetQuerySuggestionsWithResults(int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Query.GetQuerySuggestionsWithResults");
		try
		{
			if (SearchCommon.IsUserAnonymous)
			{
				return new QuerySuggestionResults(new QuerySuggestionQuery[0], new PersonalResultSuggestion[0], new string[0]);
			}
			QuerySuggestionResults querySuggestionsWithResults = QueryProxy.GetQuerySuggestionsWithResults(QueryProperties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms);
			StringCollection stringCollection = new StringCollection();
			QuerySuggestionQuery[] queries = querySuggestionsWithResults.Queries;
			for (int i = 0; i < queries.Length; i++)
			{
				stringCollection.Add(queries[i].Query);
			}
			LogQueryDataForSuggestions(stringCollection);
			return querySuggestionsWithResults;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallable]
	public QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Query.GetZeroTermsQuerySuggestionsWithResults");
		try
		{
			if (SearchCommon.IsUserAnonymous)
			{
				return new QuerySuggestionResults(new QuerySuggestionQuery[0], new PersonalResultSuggestion[0], new string[0]);
			}
			QuerySuggestionResults zeroTermsQuerySuggestionsWithResults = QueryProxy.GetZeroTermsQuerySuggestionsWithResults(QueryProperties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fCapitalizeFirstLetters);
			StringCollection stringCollection = new StringCollection();
			QuerySuggestionQuery[] queries = zeroTermsQuerySuggestionsWithResults.Queries;
			for (int i = 0; i < queries.Length; i++)
			{
				stringCollection.Add(queries[i].Query);
			}
			LogQueryDataForSuggestions(stringCollection);
			return zeroTermsQuerySuggestionsWithResults;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallable]
	public string ExportQueryLogs(string userName, DateTime startTime)
	{
		try
		{
			if (!SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				throw new UnauthorizedAccessException("Unauthorized: The caller is not an admin.");
			}
			Guid tenantId = GetTenantId();
			if (tenantId == Guid.Empty)
			{
				throw new UnauthorizedAccessException("Unauthorized: Invalid tenant id.");
			}
			ULS.SendTraceTag(36815710u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Query.ExportQueryLogs:tenantid:{0}, user:<name>{1}</name>, startTime:{2}", tenantId.ToString(), userName, startTime.ToString());
			ISearchQueryServiceApplication queryProxy = QueryProxy;
			SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)queryProxy;
			return searchServiceApplicationProxy.GetQueryTermsForUser(userName, tenantId, startTime);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36815711u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Query.ExportQueryLogs:Exception:<name>{0}</name>", ex.ToString());
			throw;
		}
	}

	[ClientCallable]
	public QueryAutoCompletionResults GetQueryCompletions(int numberOfCompletions, string selectedSources, int cursorPosition)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(3678430u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx, "QueryCompletion: numberOfCompletions={0}, cursorPosition={1}", numberOfCompletions, cursorPosition);
		}
		SPMonitoredScope val = new SPMonitoredScope("Query.GetQueryCompletions");
		try
		{
			if (SearchCommon.IsUserAnonymous)
			{
				return new QueryAutoCompletionResults(Enumerable.Empty<QueryAutoCompletion>(), Guid.Empty.ToString(), 0L);
			}
			return QueryProxy.GetQueryCompletions(QueryProperties, numberOfCompletions, selectedSources, cursorPosition);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public string HighlightStringValue(string strValue, bool fLastTermByPrefix, bool fQuerySuggestions, out bool fHasHighLight)
	{
		HighlightedString highlightedString = (fQuerySuggestions ? QueryProxy.HighlightStringValueQuerySuggestions(QueryProperties, strValue, fLastTermByPrefix) : QueryProxy.HighlightStringValue(QueryProperties, strValue, fLastTermByPrefix));
		if (highlightedString.HighlightCount > 0)
		{
			fHasHighLight = true;
		}
		else
		{
			fHasHighLight = false;
		}
		return highlightedString.Value;
	}

	public void Dispose()
	{
		DisposeWeb();
		if (QueryProxy != null)
		{
			ISearchQueryServiceApplication queryProxy = QueryProxy;
			QueryInternal val = (QueryInternal)((queryProxy is QueryInternal) ? queryProxy : null);
			if (val != null)
			{
				val.Dispose();
				QueryProxy = null;
			}
		}
	}
}
