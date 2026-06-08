using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using BihConsumerInterop;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.ContentEngine.Processing.Security;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Component;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;
using Microsoft.Ceres.Monitoring;
using Microsoft.Ceres.Monitoring.Query.ImsQueryInternal;
using Microsoft.Ceres.Monitoring.Query.ImsQueryInternal.Log;
using Microsoft.Fast.DescriptiveMonitoring.Events;
using Microsoft.Fast.DescriptiveMonitoring.ImsQueryInternal.Reliability;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.Office.Server.Search.Query.UrlMapping;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Query.Ims;

public class ImsQueryInternal : IImsService
{
	private class PerformanceCounterHelper
	{
		internal PerformanceCounterHelper()
		{
			SetCounter((Counter)231, 0L);
			SetCounter((Counter)232, 0L);
			SetCounter((Counter)233, 0L);
			SetCounter((Counter)234, 0L);
			SetCounter((Counter)230, 0L);
		}

		internal void QueryStarted()
		{
			IncrementCounter((Counter)233);
		}

		internal void QueryDone(bool success, long duration)
		{
			if (success)
			{
				IncrementCounter((Counter)231);
				DecrementCounter((Counter)233);
			}
			else
			{
				IncrementCounter((Counter)232);
			}
			SetCounter((Counter)234, duration);
		}

		internal void QueryThrottled()
		{
			IncrementCounter((Counter)230);
			QueryDone(success: false, 0L);
		}

		private void IncrementCounter(Counter counter)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (FlowHandleRegistry.PerfCounter != null)
			{
				FlowHandleRegistry.PerfCounter.Increment(counter, 1L);
			}
		}

		private void DecrementCounter(Counter counter)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (FlowHandleRegistry.PerfCounter != null)
			{
				FlowHandleRegistry.PerfCounter.Decrement(counter, 1L);
			}
		}

		private void SetCounter(Counter counter, long value)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (FlowHandleRegistry.PerfCounter != null)
			{
				FlowHandleRegistry.PerfCounter.Set(counter, value);
			}
		}
	}

	private const string UrlMapCachingPropertyName = "UrlMapCaching";

	private const string UrlMapSiteCollectionPropertyName = "UrlMapSiteCollection";

	private const string Filter2RefinerPropertyName = "Filter2Refiner";

	private const string RequestMetaOriginHostNamePropertyName = "RequestMetaOriginHostName";

	private const string RequestMetaUserAgentPropertyName = "RequestMetaUserAgent";

	private const string RequestMetaAppPrincipalIdPropertyName = "RequestMetaAppPrincipalId";

	private const string RequestMetaWorkflowInstancesPropertyName = "RequestMetaWorkflowInstances";

	private const string RequestMetaClientFunctionPropertyName = "ClientFunction";

	private const string RequestMetaClientFunctionDetailsPropertyName = "ClientFunctionDetails";

	private const string BackwardCompatRefinerPrefix = "AND ";

	private const string HebrewIsoLanguageCode = "he";

	private const char HebrewStartChar = '\u0590';

	private const char HebrewEndChar = '\u0600';

	private const string DefaultTag = "QueryExecute";

	private static string componentName = typeof(ImsQueryInternal).FullName;

	private static readonly Claim[] ExpectedHttpServiceClaims = (Claim[])(object)new Claim[1] { SecurityConstants.ServiceMembershipClaim };

	private readonly ClaimsEncoder encoder = new ClaimsEncoder();

	private readonly IFlowHandleRegistry flowHandleRegistry;

	private readonly IQueryPipelineService queryPipelineService;

	private readonly IQueryThrottlingService queryThrottlingService;

	private readonly Guid systemSsaId;

	private readonly string constellation;

	private readonly string nodeName;

	private readonly ConcurrentDictionary<Guid, bool> ignoreTenantizationMapping = new ConcurrentDictionary<Guid, bool>();

	private PerformanceCounterHelper performanceCounterHelper;

	private static readonly Regex ScopeRegex = new Regex("[(]?[s|S]cope:([^\\s\")]+|\"(?:[^\"])+\")[)]?", RegexOptions.Compiled);

	private Action<string, Exception> panicShutdown;

	private bool? shouldIgnoreRemoteProviderLatenciesForThrottling;

	private static readonly QueryAutoCompletionResults EmptyQueryAutoCompletionResults = new QueryAutoCompletionResults((IEnumerable<QueryAutoCompletion>)new List<QueryAutoCompletion>(), Guid.Empty.ToString(), 0L);

	private static readonly Guid ImsQueryInternalMonitorKillSwitch = new Guid("32D9D1DA-6FC8-4F4B-932A-551A6254AFF1");

	private static readonly Guid AddAdditionalIdsKillSwitch = new Guid("9C5B91AF-282E-4BA8-A230-54BA875B4E26");

	private static readonly string ImsQueryInternalMonitorKillSwitchLastModifiedDate = "2/12/2017";

	private static readonly string ImsQueryInternalMonitorKillSwitchDescription = "ImsQueryInternalMonitorKillSwitch";

	private static readonly Guid ClaimSetComparisonKillSwitch = new Guid("E449230E-69DA-4279-B732-799F5D108BAA");

	private static readonly Guid TWSTrimQueryPropertiesForGuestKillSwitch2 = new Guid("679592C9-812E-45ED-B511-0ABA50EC3C58");

	private static readonly Guid TWSDenyQuerySuggestionsToGuestKillSwitch = new Guid("E462967E-337A-47BF-8943-A535193BB523");

	private static readonly Guid ImsSearchAllTenantContentKillSwitch = new Guid("DE01FACE-497D-4CF4-857B-D39BE69CF235");

	private static BihConsumerRetail bihConsumer = new BihConsumerRetail("", "ImsQueryInternal");

	private ImsQueryInternalMonitoringContext monitoringContext;

	private readonly object monitoringWriteLock = new object();

	private static readonly Dictionary<string, string[]> ExpectedIssuers = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"http://sharepoint.microsoft.com/claims/2009/08/provideruserkey",
			new string[2] { "Forms:membership", "ClaimProvider:Tenant" }
		},
		{
			"http://schemas.microsoft.com/ws/2008/06/identity/claims/role",
			new string[1] { "Forms:rolemanager" }
		},
		{
			"http://schemas.microsoft.com/office/2015/11/groupobjectid",
			new string[1] { "ClaimProvider:Tenant" }
		},
		{
			"http://schemas.microsoft.com/office/2013/10/unifiedgroupid",
			new string[1] { "ClaimProvider:federateddirectoryclaimprovider" }
		},
		{
			"http://schemas.microsoft.com/sharepoint/online/2009/11/claims/partner-fpo",
			new string[1] { "ClaimProvider:Tenant" }
		},
		{
			"http://schemas.microsoft.com/sharepoint/online/2016/06/claims/UserEmailDomain",
			new string[1] { "ClaimProvider:Tenant" }
		}
	};

	private static readonly HashSet<string> IgnoredSharePointClaimTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"http://schemas.microsoft.com/sharepoint/2009/08/claims/farmid", "http://schemas.microsoft.com/office/2012/01/nameidissuer", "http://schemas.microsoft.com/sharepoint/2009/08/claims/userid", "http://schemas.microsoft.com/sharepoint/2009/08/claims/userlogonname", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", "http://schemas.microsoft.com/sharepoint/2009/08/claims/identityprovider", "http://schemas.microsoft.com/sharepoint/online/2009/11/claims/SPOUserType", "http://schemas.microsoft.com/office/2012/01/smtp", "http://schemas.microsoft.com/office/2012/01/sip", "http://schemas.microsoft.com/sharepoint/online/2014/06/claims/authenticationvalidfromutc",
		"http://schemas.microsoft.com/office/2015/06/releaseprogram", "http://schemas.microsoft.com/sharepoint/online/2015/08/claims/SPOSuiteNav", "http://schemas.microsoft.com/office/2016/06/userobjectid", "http://schemas.microsoft.com/office/2012/01/nameidissuer", "http://schemas.microsoft.com/office/2012/01/upn", "http://schemas.microsoft.com/office/2012/01/nameid", "http://sharepoint.microsoft.com/claims/2012/02/claimprovidercontext", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", "http://sharepoint.microsoft.com/claims/2009/08/tokenreference", "http://schemas.microsoft.com/ws/2008/06/identity/claims/authenticationinstant",
		"http://schemas.microsoft.com/sharepoint/online/2012/11/claims/license", "http://schemas.microsoft.com/claims/2011/12/applicationtokencachekey", "http://schemas.microsoft.com/office/2013/10/unifiedgroupid", "http://schemas.microsoft.com/sharepoint/online/2016/06/claims/UserEmailDomain"
	};

	private static readonly HashSet<string> IgnoreSharePointClaimTypesAddedOnAuth = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "http://sharepoint.microsoft.com/claims/2009/08/tokenreference", "http://schemas.microsoft.com/sharepoint/2009/08/claims/identityprovider", "http://schemas.microsoft.com/office/2013/10/unifiedgroupid" };

	internal static bool ForceIsSpo { get; set; }

	public ImsQueryInternal(Guid systemSsaId, string constellation, string nodeName, IFlowHandleRegistry flowHandleRegistry, IQueryPipelineService queryPipelineService, IQueryThrottlingService queryThrottlingService, Action<string, Exception> panicShutdown)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		this.systemSsaId = systemSsaId;
		this.constellation = constellation;
		this.flowHandleRegistry = flowHandleRegistry;
		this.queryPipelineService = queryPipelineService;
		this.queryThrottlingService = queryThrottlingService;
		performanceCounterHelper = new PerformanceCounterHelper();
		this.panicShutdown = panicShutdown;
		this.nodeName = nodeName;
		if (!KillSwitch.IsActivated(ImsQueryInternalMonitorKillSwitch, ImsQueryInternalMonitorKillSwitchLastModifiedDate, ImsQueryInternalMonitorKillSwitchDescription))
		{
			InitializeMonitor();
		}
	}

	private void CheckSearchApplicationIdProperty(QueryProperties properties)
	{
		object obj = default(object);
		if (properties.TryGetValue("SearchApplicationId", ref obj) && !obj.Equals(Guid.Empty) && !obj.Equals(systemSsaId))
		{
			ULS.SendTraceTag(4321414u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "ImsQueryInternal: Received misrouted query: Client passed SearchApplicationId property: {0} but service is for SSA ID: {1}", obj, systemSsaId);
		}
		properties["SearchApplicationId"] = systemSsaId;
	}

	private void SetConstellation(QueryProperties properties)
	{
		if (properties != null)
		{
			properties["Constellation"] = constellation;
		}
	}

	private void AddConstellationData(ResultTableCollection resultTable)
	{
		if (resultTable != null && resultTable.Properties != null)
		{
			resultTable.Properties["Constellation"] = constellation;
		}
	}

	private void SetPartialResultsDefault(QueryProperties properties, SearchServiceApplication ssa)
	{
		if (properties != null)
		{
			properties["AllowPartialResults"] = true;
		}
	}

	private void RemoveFilter2(QueryProperties properties)
	{
		if (!properties.ContainsKey("Filter2Refiner") || properties["Filter2Refiner"] == null || (bool)properties["Filter2Refiner"])
		{
			return;
		}
		KeywordQueryProperties val = (KeywordQueryProperties)(object)((properties is KeywordQueryProperties) ? properties : null);
		if (val == null)
		{
			return;
		}
		string refiners = val.Refiners;
		string text = "";
		if (refiners.IndexOf("filter2", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return;
		}
		string[] array = StringFunctions.Matches(refiners, "[^,(]+(\\(([^)]+)\\))?");
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i];
			int num = text2.IndexOf('(');
			int num2 = text2.IndexOf(')', num + 1);
			if (text2.IndexOf("filter2", StringComparison.OrdinalIgnoreCase) >= 0 && num != -1 && num2 != -1 && num2 - num - 1 > 0)
			{
				string text3 = text2.Substring(num + 1, num2 - num - 1);
				string[] array2 = text3.Split(',');
				List<string> list = new List<string>();
				for (int j = 0; j < array2.Length; j++)
				{
					string text4 = array2[j].Replace(" ", "");
					if (text4.IndexOf("filter2=", StringComparison.OrdinalIgnoreCase) < 0)
					{
						list.Add(array2[j]);
					}
				}
				if (text.Length > 0)
				{
					text += ",";
				}
				text += array[i].Substring(0, num);
				if (list.Count > 0)
				{
					text = text + "(" + string.Join(",", list) + ")";
				}
			}
			else
			{
				if (text.Length > 0)
				{
					text += ",";
				}
				text += text2;
			}
		}
		val.Refiners = text;
	}

	internal static bool IsSpo()
	{
		if (!ForceIsSpo)
		{
			return SearchAdminUtils.IsSpo();
		}
		return true;
	}

	internal static bool IsSpoServiceAccount(IClaimsIdentity claimsIdentity)
	{
		if (!IsSpo())
		{
			return false;
		}
		if (claimsIdentity == null)
		{
			return false;
		}
		IEnumerable<Claim> source = SearchAdminUtils.ServiceAccountExpectedClaims.Except((IEnumerable<Claim>)claimsIdentity.Claims, (IEqualityComparer<Claim>)ClaimsComparer.OrdinalIgnoreCase);
		return !source.Any();
	}

	private static void SetImsMonitorEventOperationMetadata(ImsQueryInternalEvent imsMonitorEvent, string operationMetaTag)
	{
		imsMonitorEvent.OperationMetadata = (string.IsNullOrEmpty(imsMonitorEvent.OperationMetadata) ? operationMetaTag : $"{imsMonitorEvent.OperationMetadata};{operationMetaTag}");
	}

	private static void CheckSearchAllTenantContent(QueryProperties properties, ImsQueryInternalEvent imsMonitorEvent, IEnumerable<Claim> expectedClaims)
	{
		object obj = default(object);
		if (!properties.TryGetValue("SearchAllTenantContent", ref obj))
		{
			return;
		}
		bool flag = true;
		if (obj is bool)
		{
			flag = (bool)obj;
		}
		if (!flag)
		{
			return;
		}
		SetImsMonitorEventOperationMetadata(imsMonitorEvent, "SearchAllTenantContent");
		if (SPKillSwitch.IsActivated(ImsSearchAllTenantContentKillSwitch, "6/22/2016", "ImsAllTenantContentKillSwitch"))
		{
			throw new UnauthorizedAccessException("Query requested search all tenant content: feature has been disabled in backend");
		}
		if (!SearchAdminUtils.IsSpo())
		{
			throw new UnauthorizedAccessException("Query requested search all tenant content: feature is not supported in SharePoint on premises release");
		}
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		IClaimsPrincipal val = (IClaimsPrincipal)((currentPrincipal is IClaimsPrincipal) ? currentPrincipal : null);
		if (val == null)
		{
			ULS.SendTraceTag(6341403u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query requested search all tenant content: unauthorized, not authenticated as claims principal");
			throw new UnauthorizedAccessException("Must be claims authenticated as service account to search all tenant content");
		}
		IClaimsIdentity val2 = ((IEnumerable<IClaimsIdentity>)val.Identities).FirstOrDefault();
		if (val2 == null)
		{
			ULS.SendTraceTag(6341404u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query requested search all tenant content: unauthorized, no claims identity available in principal");
			throw new UnauthorizedAccessException("Must have claims identity of service account to search all tenant content");
		}
		ULS.SendTraceTag(7902993u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Requested search all tenant content, verifying that claims identity is service account");
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			foreach (Claim claim in val2.Claims)
			{
				ULS.SendTraceTag(6341407u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Passed claim: {0}={1}, ValueType={2}, Issuer={3}, OriginalIssuer={4}", claim.ClaimType, claim.Value, claim.ValueType, claim.Issuer, claim.OriginalIssuer);
			}
		}
		IEnumerable<Claim> enumerable = expectedClaims.Except((IEnumerable<Claim>)val2.Claims, (IEqualityComparer<Claim>)ClaimsComparer.OrdinalIgnoreCase);
		bool flag2 = false;
		bool flag3 = ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose);
		foreach (Claim item in enumerable)
		{
			if (!flag2)
			{
				ULS.SendTraceTag(6341405u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query requested search all tenant content: unauthorized, missing required claim: {0}={1}, ValueType={2}, Issuer={3}, OriginalIssuer={4}", item.ClaimType, item.Value, item.ValueType, item.Issuer, item.OriginalIssuer);
			}
			else if (flag3)
			{
				ULS.SendTraceTag(6341406u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Missing claim: {0}={1}, ValueType={2}, Issuer={3}, OriginalIssuer={4}", item.ClaimType, item.Value, item.ValueType, item.Issuer, item.OriginalIssuer);
			}
			flag2 = true;
		}
		if (flag2)
		{
			throw new UnauthorizedAccessException("Lacking a claim required to search all tenant content");
		}
	}

	private void PreserveSelectProperties(StringCollection sc, KeywordQueryProperties properties)
	{
		string[] array = new string[properties.SelectProperties.Count];
		properties.SelectProperties.CopyTo(array, 0);
		sc.AddRange(array);
	}

	private void AddAdditionalIdsForWhitelistedQueries(KeywordQueryProperties properties)
	{
		if (((QueryProperties)properties).ClientType.StartsWith("onedriveweb", StringComparison.OrdinalIgnoreCase) || ((QueryProperties)properties).ClientType.StartsWith("sphome", StringComparison.OrdinalIgnoreCase))
		{
			List<string> source = properties.SelectProperties.Cast<string>().ToList();
			if (!source.Any((string x) => x.Equals("SiteId", StringComparison.OrdinalIgnoreCase)))
			{
				properties.SelectProperties.Add("SiteId");
			}
			if (!source.Any((string x) => x.Equals("WebId", StringComparison.OrdinalIgnoreCase)))
			{
				properties.SelectProperties.Add("WebId");
			}
			if (!source.Any((string x) => x.Equals("ListID", StringComparison.OrdinalIgnoreCase)))
			{
				properties.SelectProperties.Add("ListID");
			}
			if (!source.Any((string x) => x.Equals("UniqueID", StringComparison.OrdinalIgnoreCase)))
			{
				properties.SelectProperties.Add("UniqueID");
			}
		}
	}

	private void CheckIsRankDetailQuery(SearchServiceApplication ssa, KeywordQueryProperties properties, ImsQueryInternalEvent imsMonitorEvent)
	{
		StringEnumerator enumerator = properties.SelectProperties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (!current.Equals("rankdetail", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				SetImsMonitorEventOperationMetadata(imsMonitorEvent, "RankDetailQuery");
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(4321415u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "RankDetail query detected, checking access rights.");
				}
				if (SPSearchUtility.IsVersionO15(((QueryProperties)properties).ContractVersion) && ((QueryProperties)properties)._Properties.ContainsKey("rankdetail") && (bool)((QueryProperties)properties)._Properties["rankdetail"])
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(4321416u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Tenant admin, passing check.");
					}
					break;
				}
				if (((QueryProperties)properties)._Properties.ContainsKey("rankdetail") && (bool)((QueryProperties)properties)._Properties["rankdetail"] && ((QueryProperties)properties)._Properties.ContainsKey("bypasscheckadminaccess") && (bool)((QueryProperties)properties)._Properties["bypasscheckadminaccess"])
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(25247778u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Force to bypass check admin access for specific users.");
					}
					break;
				}
				if (!ssa.CheckAdministrationAccess((SPCentralAdministrationRights)(-1)))
				{
					ULS.SendTraceTag(4321417u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Must be admin to run RankDetail queries");
					throw new UnauthorizedAccessException("Must be admin to run RankDetail queries");
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private void CheckIsCachePreWarmingQuery(KeywordQueryProperties properties)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (((QueryProperties)properties).ContainsKey("CacheWarmup"))
		{
			if (!(((QueryProperties)properties)["CacheWarmup"] is string s) || !int.TryParse(s, out var result))
			{
				ULS.SendTraceTag(4862923u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "CachePreWarming property value is not set correctly. {0}", new object[1] { ((QueryProperties)properties)["CacheWarmup"] });
				throw new QueryPropertyOutOfRangeException("CacheWarmup");
			}
			if (result > 0)
			{
				ULS.SendTraceTag(4862924u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "CachePreWarming operation: {0}", new object[1] { result });
				properties.SelectProperties.Clear();
				properties.SelectProperties.Add("DocId");
				((QueryProperties)properties).BypassResultTypes = true;
				((QueryProperties)properties).EnableQueryRules = false;
				((QueryProperties)properties).ProcessBestBets = false;
				((QueryProperties)properties).ProcessPersonalFavorites = false;
				properties.EnableSorting = false;
				((QueryProperties)properties).EnableStemming = false;
				properties.EnableSpellcheck = (SpellcheckMode)1;
				properties.RefinementFilters.Clear();
				properties.Refiners = string.Empty;
			}
		}
	}

	private static bool CheckQuerySuggestionsAccess()
	{
		if (SPKillSwitch.IsActivated(TWSDenyQuerySuggestionsToGuestKillSwitch, "2017-10-24", "TWSDenyQuerySuggestionsToGuestKillSwitch") || !SearchAdminUtils.IsSpo())
		{
			return true;
		}
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		if (!SearchAdminUtils.IsRegularIntranetUser((IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null)))
		{
			return SearchAdminUtils.RunningAsService();
		}
		return true;
	}

	public string GetSearchTerms(KeywordQueryProperties properties)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		CheckSearchApplicationIdProperty((QueryProperties)(object)properties);
		ParsingContext parsingContext = new ParsingContext();
		parsingContext.CultureInfo = ((QueryProperties)properties).Culture;
		parsingContext.TimeZoneConverter = null;
		parsingContext.ImplicitAndBehavior = (int)((QueryProperties)properties).KeywordInclusion == 0;
		parsingContext.PropertyLookup = null;
		parsingContext.SpecialPropertyHandler = null;
		ParsingContext context = parsingContext;
		string text = ((QueryProperties)properties).QueryText;
		if (IsBackwardCompatVersion(((QueryProperties)properties).ContractVersion))
		{
			text = GetBackwardCompatModifiedQuery(((QueryProperties)properties).QueryText, properties.EnableFQL);
		}
		try
		{
			KqlParser kqlParser = new KqlParser();
			kqlParser.Parse(text, context, out var searchTerms);
			return searchTerms;
		}
		catch (ParseException ex)
		{
			QueryMalformedException ex2 = new QueryMalformedException(string.Format(CultureInfo.InvariantCulture, "Query '{0}' failed: {1}", new object[2] { text, ex.Message }));
			ExceptionUtilities.TranslateExceptionToImsServiceFaultException((Exception)(object)ex2);
			throw ex2;
		}
	}

	public QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		CheckSearchApplicationIdProperty(properties);
		if (!CheckQuerySuggestionsAccess())
		{
			return new QuerySuggestionResults((QuerySuggestionQuery[])(object)new QuerySuggestionQuery[0], (PersonalResultSuggestion[])(object)new PersonalResultSuggestion[0], new string[0]);
		}
		return new QuerySuggestions(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms, false).GetSuggestions();
	}

	public QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		CheckSearchApplicationIdProperty(properties);
		return new QuerySuggestions(properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, true, false, fCapitalizeFirstLetters, false, true).GetSuggestions();
	}

	public QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		CheckSearchApplicationIdProperty(properties);
		if (!CheckQuerySuggestionsAccess())
		{
			return new QueryAutoCompletionResults(Enumerable.Empty<QueryAutoCompletion>(), Guid.Empty.ToString(), 0L);
		}
		return new QueryAutoCompletions(properties, numberOfCompletions, sources, cursorPosition).GetQueryCompletions();
	}

	private static bool LogCorrelationId(QueryProperties properties)
	{
		HttpContext current = HttpContext.Current;
		Guid guid;
		if (current == null)
		{
			if (Guid.Empty.Equals(properties.CorrelationId))
			{
				ULS.CorrelationStart();
				guid = (properties.CorrelationId = ULS.CorrelationGet());
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1954562u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ImsQueryInternal::Execute--CorrelationId missing in properties. Set: {0}", guid);
				}
			}
			else
			{
				ULS.CorrelationStart(properties.CorrelationId);
			}
			return true;
		}
		guid = ULS.CorrelationGet();
		ULS.SendTraceTag(2199705u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ImsQueryInternal::Execute--Correlation Id: {0}", guid.ToString());
		return false;
	}

	public ResultTableCollection Execute(QueryProperties properties)
	{
		return Execute(properties, systemSsaId);
	}

	public ResultTableCollection Execute(QueryProperties properties, Guid ssaId)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		if (!KillSwitch.IsActivated(ImsQueryInternalMonitorKillSwitch, ImsQueryInternalMonitorKillSwitchLastModifiedDate, ImsQueryInternalMonitorKillSwitchDescription))
		{
			InitializeMonitor();
			string text = ImsQueryInternalMonitoringConstants.QueryEndpoint;
			if (properties.ContainsKey(ImsQueryInternalMonitoringConstants.ImsHttpQueryEndpoint))
			{
				text = ImsQueryInternalMonitoringConstants.ImsHttpQueryEndpoint;
			}
			else if (properties.ContainsKey(ImsQueryInternalMonitoringConstants.ImsLocalMonitoringPropertyName))
			{
				text = ImsQueryInternalMonitoringConstants.LocalQueryMonitoringEndpoint;
			}
			string text2 = (properties.SourceId.Equals(Source.GraphSourceId) ? ImsQueryInternalMonitoringConstants.GraphQueryType : ImsQueryInternalMonitoringConstants.DefaultQueryType);
			ImsQueryInternalReliabilityMonitor val = monitoringContext.Reliability.ImsQueryInternalScenario.StartMonitor(text, text2);
			try
			{
				bool flag = false;
				ImsQueryInternalEvent val2 = new ImsQueryInternalEvent();
				SetImsMonitorEventOperationMetadata(val2, text);
				Stopwatch stopwatch = new Stopwatch();
				try
				{
					stopwatch.Start();
					ResultTableCollection result = InternalExecute(properties, ssaId, val2);
					val2.ExecuteSuccess = true;
					return result;
				}
				catch (FaultException<SearchServiceApplicationFault> ex)
				{
					flag = !ExceptionUtilities.IsExceptionTriggerImsEndpointFailure(ex);
					if (ex.Detail != null)
					{
						val2.Exception = ((object)ex.Detail.FaultType).ToString();
					}
					val2.ErrorMessage = ex.Message;
					val2.ExecuteSuccess = false;
					val2.KnownFault = flag;
					throw Extensions.PreserveStackTrace((Exception)ex);
				}
				catch (Exception ex2)
				{
					if (ex2.InnerException != null)
					{
						val2.Exception = ex2.InnerException.GetType().FullName;
						val2.ErrorMessage = ex2.InnerException.Message;
					}
					val2.ExecuteSuccess = false;
					val2.KnownFault = false;
					throw Extensions.PreserveStackTrace(ex2);
				}
				finally
				{
					stopwatch.Stop();
					val2.ExecuteLatency = stopwatch.ElapsedMilliseconds;
					val2.OperationType = text2;
					if (val2.ExecuteSuccess)
					{
						val.Success(val2.IsPartial);
					}
					else if (!val2.ExecuteSuccess && val2.KnownFault)
					{
						val.ExpectedFailure(val2.IsPartial, val2.Exception);
					}
					else
					{
						val.UnexpectedFailure(val2.IsPartial, val2.Exception);
					}
					((EventEmitter<ImsQueryInternalEvent>)(object)monitoringContext.ImsQueryInternalLog).EmitEvent(val2);
					ULS.SendTraceTag(22361045u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, ((object)val2).ToString());
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return InternalExecute(properties, ssaId, null);
	}

	internal ResultTableCollection InternalExecute(QueryProperties properties, Guid ssaId, ImsQueryInternalEvent imsMonitorEvent)
	{
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Expected O, but got Unknown
		//IL_0365: Expected O, but got Unknown
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Expected O, but got Unknown
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Invalid comparison between Unknown and I4
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		if (imsMonitorEvent == null)
		{
			imsMonitorEvent = new ImsQueryInternalEvent();
		}
		SetImsMonitorEventDefaults(properties, constellation, nodeName, imsMonitorEvent);
		if (Guid.Empty.Equals(ssaId))
		{
			ssaId = systemSsaId;
		}
		else if (!ssaId.Equals(systemSsaId))
		{
			ULS.SendTraceTag(4321418u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "ImsQueryInternal: Received misrouted query: Client passed SSA ID parameter: {0} but service is for SSA ID: {1}", ssaId, systemSsaId);
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(ssaId);
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(4321419u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "ImsQueryInternal: No SSA object found for SSA ID: {0}", ssaId);
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault((SearchServiceApplicationFaultType)19, "No SSA object"), new FaultReason("No SSA object"));
		}
		KeywordQueryProperties val = (KeywordQueryProperties)(object)((properties is KeywordQueryProperties) ? properties : null);
		if (val == null)
		{
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault((SearchServiceApplicationFaultType)39, ""));
		}
		ReadUrlMapping(val, application);
		RemoveFilter2(properties);
		CheckSearchAllTenantContent(properties, imsMonitorEvent);
		CheckIsRankDetailQuery(application, val, imsMonitorEvent);
		CheckSearchApplicationIdProperty(properties);
		SetConstellation(properties);
		SetPartialResultsDefault(properties, application);
		AddPropertyDefaultsIfMissing(properties, application);
		CheckIsCachePreWarmingQuery(val);
		properties.QueryText = DanglingRemover.TrimDangling(properties.QueryText, "QueryText");
		TranslateOldClientTypes(val);
		StringCollection stringCollection = new StringCollection();
		if (!SPKillSwitch.IsActivated(AddAdditionalIdsKillSwitch, "09/19/2017", "Add additional ids into selected properties."))
		{
			PreserveSelectProperties(stringCollection, val);
			AddAdditionalIdsForWhitelistedQueries(val);
		}
		ExtractLoggableRequestMetadata(val, imsMonitorEvent);
		bool flag = LogCorrelationId(properties);
		imsMonitorEvent.CorrelationId = properties.CorrelationId.ToString();
		LogPrincipalInfo(Thread.CurrentPrincipal, properties);
		CheckGuestUser(Thread.CurrentPrincipal, properties);
		CheckSharePointClaimsCompareMode(Thread.CurrentPrincipal, properties);
		QueryExecutionContext queryExecutionContext = null;
		try
		{
			if (properties.ContainsKey("RemoteSP_OriginalQueryText"))
			{
				properties.OriginalQueryText = (string)properties["RemoteSP_OriginalQueryText"];
			}
			else
			{
				properties.OriginalQueryText = properties.QueryText;
			}
			Guid partitionId = properties.PartitionId;
			SearchServiceApplication.ReportQueryTags(ssaId, properties, "IMS", constellation);
			CheckWhetherToIgnoreTenantization(ssaId, properties);
			Stopwatch stopwatch = new Stopwatch();
			bool success = true;
			bool flag2 = false;
			ResultTableCollection val2 = null;
			try
			{
				BehaviorPointData behaviorPointData = bihConsumer.BehaveAndGetData("ImsQueryInternal_Execute_PartitionId");
				if (behaviorPointData == null || string.IsNullOrEmpty(behaviorPointData.String) || behaviorPointData.String.Equals(properties.PartitionId.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					bihConsumer.Behave("ImsQueryInternal::Execute");
				}
				KeywordQueryProperties val3 = (KeywordQueryProperties)(object)((properties is KeywordQueryProperties) ? properties : null);
				if (val3 != null)
				{
					HandleRefinementFilters(val3);
					ULS.SendTraceTag(2199706u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : New request:  SiteSubscriptionId: {0}", new object[1] { partitionId });
					PreQueryExecute(val3);
				}
				else
				{
					ULS.SendTraceTag(2199707u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : New request ");
					ULS.SendTraceTag(2199708u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Input properties is not of type KeywordQueryProperties. The flow evaluation might fail due to this.");
				}
				stopwatch.Start();
				performanceCounterHelper.QueryStarted();
				if (queryThrottlingService != null)
				{
					flag2 = queryThrottlingService.ShouldThrottleQuery(properties, out var throttleErrorMessage);
					if (flag2)
					{
						performanceCounterHelper.QueryThrottled();
						Exception ex = (Exception)((throttleErrorMessage != null) ? new QueryThrottledException(throttleErrorMessage) : new QueryThrottledException());
						ExceptionUtilities.TranslateExceptionToImsServiceFaultException(ex);
						throw ex;
					}
					ULSEvent.eventQPQueryStarted.Send(ssaId, queryThrottlingService.NodeName, properties.CorrelationId, properties.PartitionId, properties.ClientType);
				}
				else
				{
					ULS.SendTraceTag(2199709u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : queryThrottlingService in ImsQueryInternal component is null. The flow evaluation might fail due to this.");
				}
				if (queryPipelineService != null)
				{
					if (properties.SourceId.Equals(QueryPipelineConstants.BestBetsSourceId))
					{
						properties.BestBetQuery = true;
						if (KillSwitch.IsActivated(QueryPipelineConstants.ExtendedBestBetSourceKillswitch, "1/30/2018", "ExtendedBestBetSourceKillswitch"))
						{
							properties.SourceId = Guid.Empty;
						}
					}
					queryExecutionContext = queryPipelineService.PrepareQueryExecutionContext(properties.CorrelationId, properties);
					SearchServiceApplication application2 = SearchServiceApplication.GetApplication(ssaId);
					queryExecutionContext.Configuration.ServiceContext = SPServiceContext.GetContext(((SPServiceApplication)application2).ServiceApplicationProxyGroup, new SPSiteSubscriptionIdentifier(partitionId));
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2199710u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Created SPServiceContext for the query with ServiceApplicationProxyGroupId={0} and SiteSubscriptionId={1}", new object[2]
						{
							((SPPersistedObject)((SPServiceApplication)application2).ServiceApplicationProxyGroup).Id,
							partitionId
						});
					}
				}
				else
				{
					ULS.SendTraceTag(2199711u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : queryPipelineService in ImsQueryInternal component is null. The flow evaluation might fail due to this.");
				}
				if (queryPipelineService != null)
				{
					int timeout = ((((QueryProperties)val3).Timeout == 0) ? ((QueryProperties)val3).Timeout : (((QueryProperties)val3).Timeout + 100));
					properties["HasParseException"] = false;
					properties["WordBreakerLanguage"] = "default";
					string text = "Microsoft.ProductivitySearchFlow";
					if (((QueryProperties)val3).SourceId.Equals(Source.PropertyRetrievalId))
					{
						text = "Microsoft.PropertyRetrievalSearchFlow";
					}
					SetImsMonitorEventOperationMetadata(imsMonitorEvent, text);
					FederatedDirectoryErrorType? val4 = null;
					if (properties.ContainsKey("FederatedDirectoryError"))
					{
						object obj = properties["FederatedDirectoryError"];
						if (obj is int && Enum.IsDefined(typeof(FederatedDirectoryErrorType), obj))
						{
							val4 = (FederatedDirectoryErrorType)obj;
						}
					}
					bool flag3 = false;
					if (val4.HasValue)
					{
						flag3 = true;
						string output = (((int)val4.Value == 1) ? "ImsQueryInternal::Execute : Get unified groups request are throttled." : "ImsQueryInternal::Execute: Unexpected error from Federated Directory.");
						SetImsMonitorEventOperationMetadata(imsMonitorEvent, "MissingSearchWithUnifiedGroups");
						ULS.SendTraceTag(19538949u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, output);
					}
					val2 = queryPipelineService.ExecuteFlow(text, val3, timeout);
					val2.Properties["IsMissingUnifiedGroups"] = flag3;
				}
				if (val2 == null)
				{
					ResultTableCollection val5 = new ResultTableCollection();
					val5.QueryTerms = new string[1] { properties.QueryText };
					val2 = val5;
				}
				if (properties.ContainsKey("QueryIdentityDiagnostics"))
				{
					SetImsMonitorEventOperationMetadata(imsMonitorEvent, "QueryIdentityDiagnostics");
					HandleQueryIdentityDiagnostics(val2);
				}
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				bool flag4 = false;
				if (val2.Properties.ContainsKey("IsPartial"))
				{
					flag4 = (bool)val2.Properties["IsPartial"];
				}
				if (val2.Exists(KnownTableTypes.RelevantResults))
				{
					ResultTable val6 = val2.Filter("TableType", KnownTableTypes.RelevantResults).First();
					num = val6.RowCount;
					num2 = val6.TotalRows;
					num3 = val6.TotalRowsIncludingDuplicates;
				}
				int num4 = (val2.Exists(KnownTableTypes.RefinementResults) ? val2.Filter("TableType", KnownTableTypes.RefinementResults).First().RowCount : 0);
				ULS.SendTraceTag(2199712u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : " + $"Number of tables in Result: {val2.Count}, Relevant Results: {num} (Total: {num2}, Total including duplicates: {num3}), Refinement Results: {num4} Is Partial: {flag4}");
				SetImsMonitorEventResultsInfo(imsMonitorEvent, val2, num2, num3, num, num4, flag4);
				AddMissingTableTypes(properties, val2);
				MakeResultsFS14CompatibeIfNeeded(properties, val2);
				if (queryExecutionContext != null && val2 != null)
				{
					val2.QueryParameterTimestamps = queryExecutionContext.Configuration.GetQueryParameterLastModifiedTimestamps();
				}
				AddConstellationData(val2);
				if (Query.ShouldTrimSelectProperties(val))
				{
					StringCollection selectProperties = val.SelectProperties;
					if (!SPKillSwitch.IsActivated(AddAdditionalIdsKillSwitch, "09/19/2017", "Add additional ids into selected properties."))
					{
						selectProperties = stringCollection;
					}
					val2 = FilterResultTableCollectionWithInputSelectProperties(val2, selectProperties);
				}
				stopwatch.Stop();
				return val2;
			}
			catch (OutOfMemoryException ex2)
			{
				success = false;
				string text2 = "ImsQueryInternal::Execute: Out of memory. Forcing shutdown.";
				ULS.SendTraceTag(2199713u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, text2);
				panicShutdown(text2, ex2);
				throw new EvaluationException(text2, (Exception)ex2);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(2199714u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Unhandled exception " + Logs.ExceptionInfo(ex3));
				success = false;
				FlowHandleRegistry.UpdatePerfCounters("Microsoft.ProductivitySearchFlow", ex3, false);
				ExceptionUtilities.TranslateExceptionToImsServiceFaultException(ex3);
				throw;
			}
			finally
			{
				if (stopwatch.IsRunning)
				{
					stopwatch.Stop();
					FlowHandleRegistry.UpdatePerfCounters("Microsoft.ProductivitySearchFlow", (double)stopwatch.ElapsedMilliseconds);
				}
				long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
				if (val2 != null)
				{
					val2.QueryProcessingTime = (int)elapsedMilliseconds;
					val2.QueryMachine = Environment.MachineName;
				}
				if (!flag2 && queryThrottlingService != null)
				{
					ULSEvent.eventQPQueryDone.Send(ssaId, queryThrottlingService.NodeName, properties.CorrelationId, properties.PartitionId, properties.ClientType, GetThrottlingReportingTime(val2, (int)stopwatch.ElapsedMilliseconds, queryExecutionContext, ssaId));
				}
				if (queryPipelineService != null)
				{
					queryPipelineService.RemoveQueryExecutionContext(properties.CorrelationId);
				}
				performanceCounterHelper.QueryDone(success, elapsedMilliseconds);
			}
		}
		finally
		{
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	private void CheckSearchAllTenantContent(QueryProperties properties, ImsQueryInternalEvent imsMonitorEvent)
	{
		object obj = default(object);
		object obj2 = default(object);
		if (properties.TryGetValue(ImsQueryInternalRequestConstants.RequestTypeKey, ref obj))
		{
			string text = obj as string;
			if (!string.IsNullOrEmpty(text) && text.Equals(ImsQueryInternalRequestConstants.HttpRequest, StringComparison.OrdinalIgnoreCase))
			{
				CheckSearchAllTenantContent(properties, imsMonitorEvent, ExpectedHttpServiceClaims);
				return;
			}
			if (string.IsNullOrEmpty(text) || !text.Equals(ImsQueryInternalRequestConstants.WcfRequest, StringComparison.OrdinalIgnoreCase))
			{
				throw new UnauthorizedAccessException("Query requested search all tenant content: invalid request initiator");
			}
			CheckSearchAllTenantContent(properties, imsMonitorEvent, SearchAdminUtils.ServiceAccountExpectedClaims);
		}
		else if (properties.TryGetValue("SearchAllTenantContent", ref obj2))
		{
			bool flag = true;
			if (obj2 is bool)
			{
				flag = (bool)obj2;
			}
			if (flag)
			{
				throw new UnauthorizedAccessException("Query requested search all tenant content: origin specification is missing");
			}
		}
	}

	private static void SetImsMonitorEventResultsInfo(ImsQueryInternalEvent imsMonitorEvent, ResultTableCollection resultTable, int totalRows, int totalRowsIncludingDuplicates, int rowCount, int refinementResultsCount, bool isPartialResult)
	{
		if (imsMonitorEvent != null)
		{
			imsMonitorEvent.ResultCount = resultTable.Count;
		}
		imsMonitorEvent.TotalHits = totalRows;
		imsMonitorEvent.TotalIncludingDupes = totalRowsIncludingDuplicates;
		imsMonitorEvent.RelevantResults = rowCount;
		imsMonitorEvent.RefinementResults = refinementResultsCount;
		imsMonitorEvent.IsPartial = isPartialResult;
	}

	private static void SetImsMonitorEventDefaults(QueryProperties properties, string constellation, string nodeName, ImsQueryInternalEvent imsMonitorEvent)
	{
		if (imsMonitorEvent == null)
		{
			throw new ArgumentNullException("imsMonitorEvent");
		}
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		imsMonitorEvent.Constellation = constellation;
		imsMonitorEvent.CorrelationId = properties.CorrelationId.ToString();
		imsMonitorEvent.ExecuteLatency = 0L;
		imsMonitorEvent.ExecuteSuccess = false;
		imsMonitorEvent.IsPartial = false;
		imsMonitorEvent.Node = nodeName;
		imsMonitorEvent.SourceId = properties.SourceId.ToString();
		imsMonitorEvent.TenantId = properties.PartitionId.ToString();
		imsMonitorEvent.OperationType = "QueryExecute";
		imsMonitorEvent.OperationMetadata = string.Empty;
		imsMonitorEvent.StartRow = properties.StartRow;
		imsMonitorEvent.RowLimit = properties.RowLimit;
	}

	private static void TranslateOldClientTypes(KeywordQueryProperties properties)
	{
		if (((QueryProperties)properties).ClientType == "AllResultsQuery")
		{
			((QueryProperties)properties).ClientType = "EnterpriseSearchCenter";
			((QueryProperties)properties)["ClientFunction"] = "AllResults";
		}
		else if (((QueryProperties)properties).ClientType == "PeopleResultsQuery")
		{
			((QueryProperties)properties).ClientType = "EnterpriseSearchCenter";
			((QueryProperties)properties)["ClientFunction"] = "People";
		}
		else if (((QueryProperties)properties).ClientType == "VideoResultsQuery")
		{
			((QueryProperties)properties).ClientType = "EnterpriseSearchCenter";
			((QueryProperties)properties)["ClientFunction"] = "Videos";
		}
		else if (((QueryProperties)properties).ClientType == "SiteResultsQuery-All")
		{
			((QueryProperties)properties).ClientType = "SiteSearch";
			((QueryProperties)properties)["ClientFunction"] = "AllResults";
		}
	}

	private static void ExtractLoggableRequestMetadata(KeywordQueryProperties keywordQueryProperties, ImsQueryInternalEvent imsMonitorEvent)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
		string text5 = string.Empty;
		string text6 = string.Empty;
		string text7 = (imsMonitorEvent.ClientType = ((QueryProperties)keywordQueryProperties).ClientType ?? "Undefined");
		object obj = default(object);
		if (((QueryProperties)keywordQueryProperties).TryGetValue("RequestMetaWorkflowInstances", ref obj) && obj != null)
		{
			text = obj.ToString();
		}
		if (((QueryProperties)keywordQueryProperties).TryGetValue("RequestMetaAppPrincipalId", ref obj) && obj != null)
		{
			text2 = obj.ToString();
		}
		if (((QueryProperties)keywordQueryProperties).TryGetValue("RequestMetaOriginHostName", ref obj) && obj != null)
		{
			text3 = (imsMonitorEvent.OriginMachineName = obj.ToString());
		}
		if (((QueryProperties)keywordQueryProperties).TryGetValue("RequestMetaUserAgent", ref obj) && obj != null)
		{
			text4 = obj.ToString();
		}
		if (((QueryProperties)keywordQueryProperties).TryGetValue("ClientFunction", ref obj) && obj != null)
		{
			text5 = (imsMonitorEvent.ClientFunction = obj.ToString());
		}
		if (((QueryProperties)keywordQueryProperties).TryGetValue("ClientFunctionDetails", ref obj) && obj != null)
		{
			text6 = (imsMonitorEvent.ClientFunctionDetail = obj.ToString());
		}
		ULS.SendTraceTag(17151518u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Extended Request Metadata - ClientType={0}, ClientFunction={1}, ClientFunctionDetail={2}, WorkflowInstances={3}, AppPrincipalId={4}, OriginHost={5}, UserAgent={6}", text7, text5, text6, text, text2, text3, text4);
	}

	public ResultTableCollection FilterResultTableCollectionWithInputSelectProperties(ResultTableCollection resultTable, StringCollection selectProperties)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		StringEnumerator enumerator = selectProperties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				hashSet.Add(current);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		ResultTable val = resultTable.Filter("TableType", "RelevantResults").FirstOrDefault();
		if (val != null)
		{
			DataTable table = val.Table;
			if (table != null)
			{
				foreach (DataColumn item in table.Columns.Cast<DataColumn>().ToList())
				{
					if (!hashSet.Contains(item.ColumnName) && !QueryPipelineComponent.MandatoryColumnPropertiesList.Contains(item.ColumnName))
					{
						table.Columns.Remove(item.ColumnName);
					}
				}
			}
		}
		PropertyBag<ResultTableCollection> val2 = (PropertyBag<ResultTableCollection>)(object)resultTable.Properties;
		if (val2 != null)
		{
			foreach (KeyValuePair<string, object> item2 in ((IEnumerable)val2).Cast<KeyValuePair<string, object>>().ToList())
			{
				if (!hashSet.Contains(item2.Key) && QueryPipelineComponent.RemoveMetaPropertyCandidateList.Contains(item2.Key))
				{
					val2.Remove(item2.Key);
				}
			}
		}
		return resultTable;
	}

	private void InitializeMonitor()
	{
		if (monitoringContext != null)
		{
			return;
		}
		lock (monitoringWriteLock)
		{
			if (monitoringContext == null)
			{
				monitoringContext = CeresMonitoringContextFactory.GetContext<ImsQueryInternalMonitoringContext>();
			}
		}
	}

	private void HandleQueryIdentityDiagnostics(ResultTableCollection rtc)
	{
		ULS.SendTraceTag(17040921u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Query identity diagnostics request received");
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		IClaimsPrincipal val = (IClaimsPrincipal)((currentPrincipal is IClaimsPrincipal) ? currentPrincipal : null);
		if (val == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string value = string.Empty;
		foreach (IClaimsIdentity identity in val.Identities)
		{
			foreach (Claim claim in identity.Claims)
			{
				string text = $"ClaimType: {claim.ClaimType}, Value: {claim.Value}, ValueType: {claim.ValueType}, Subject: {claim.Subject}, Issuer: {claim.Issuer}, OriginalIssuer: {claim.OriginalIssuer}";
				ULS.SendTraceTag(17040922u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "<name>{0}</name>", text);
				stringBuilder.Append(value).Append('{').AppendLine(text)
					.Append('}');
				value = ", ";
			}
		}
		rtc.Properties["QueryIdentityDiagnostics"] = stringBuilder.ToString();
	}

	private void ReadUrlMapping(KeywordQueryProperties keywordQueryProperties, SearchServiceApplication ssa)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((QueryProperties)keywordQueryProperties).UrlZone == 0)
		{
			return;
		}
		if (!((QueryProperties)keywordQueryProperties).ContainsKey("UrlMapSiteCollection") || ((QueryProperties)keywordQueryProperties)["UrlMapSiteCollection"] == null)
		{
			ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : UrlMapCaching enabled, but does not find siteCollection in properties, that is needed to build cache key.");
			return;
		}
		string text = (string)((QueryProperties)keywordQueryProperties)["UrlMapSiteCollection"];
		string sha256CacheKey = UrlMapper.GetSha256CacheKey(text);
		Tuple<Guid, SPUrlZone, string> tuple = new Tuple<Guid, SPUrlZone, string>(((QueryProperties)keywordQueryProperties).PartitionId, ((QueryProperties)keywordQueryProperties).UrlZone, sha256CacheKey);
		if (!((QueryProperties)keywordQueryProperties).ContainsKey("defaultUrl"))
		{
			ULS.SendTraceTag(9028548u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : UrlMapCaching enabled, looking up UrlMap from SSA");
			UrlMapping urlMapping = ssa.GetUrlMapping(tuple);
			if (urlMapping == null)
			{
				throw new InternalQueryErrorException("Client expected cached values in the search farm, but none was found");
			}
			((QueryProperties)keywordQueryProperties)._Properties.InternalSet("defaultUrl", (object)urlMapping.ForwardUrlMapping);
			((QueryProperties)keywordQueryProperties)._Properties.InternalSet("zoneUrl", (object)urlMapping.ReverseUrlMapping);
		}
		else
		{
			ULS.SendTraceTag(9028549u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : UrlMapCaching enabled, updating cache with new UrlMap");
			UrlMapping val = new UrlMapping();
			val.ForwardUrlMapping = (IDictionary<string, string>)((QueryProperties)keywordQueryProperties)["defaultUrl"];
			val.ReverseUrlMapping = (IDictionary<string, string>)((QueryProperties)keywordQueryProperties)["zoneUrl"];
			UrlMapping val2 = val;
			ssa.UpdateUrlMapping(tuple, val2);
		}
	}

	public IDictionary<string, string> GetServiceProperties()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("ServiceName", (queryPipelineService.NodeName ?? "<unknown node>") + "/ImsQueryInternal");
		dictionary.Add("QueryPipelineFlowName", "Microsoft.ProductivitySearchFlow");
		return dictionary;
	}

	public List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		SearchServiceApplication application = SearchServiceApplication.GetApplication(systemSsaId);
		if ((SPPersistedObject)(object)application != (SPPersistedObject)null)
		{
			return application.GetQueryParameterSpecification(filter);
		}
		ULS.SendTraceTag(21848900u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "No SSA configured");
		throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault((SearchServiceApplicationFaultType)39, "No SSA configured"));
	}

	private static bool IsBackwardCompatVersion(Version version)
	{
		if (!SPSearchUtility.IsVersionO14(version))
		{
			return SPSearchUtility.IsVersionO14point5(version);
		}
		return true;
	}

	internal static string GetBackwardCompatModifiedQuery(string queryText, bool enableFql)
	{
		if (queryText == null || enableFql)
		{
			return queryText;
		}
		queryText = queryText.Trim();
		if (queryText.StartsWith("AND "))
		{
			return queryText.Substring("AND ".Length);
		}
		return queryText;
	}

	private static bool HasPeopleScopeRestriction(string query, string peopleScopeName)
	{
		if (string.IsNullOrEmpty(query))
		{
			return false;
		}
		MatchCollection matchCollection = ScopeRegex.Matches(query);
		foreach (Match item in matchCollection)
		{
			for (int num = item.Groups.Count - 1; num >= 0; num--)
			{
				if (num != 0)
				{
					string value = item.Groups[num].Value;
					if (value.Equals($"{peopleScopeName}", StringComparison.OrdinalIgnoreCase) || value.Equals($"\"{peopleScopeName}\"", StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void MakeResultsFS14CompatibeIfNeeded(QueryProperties properties, ResultTableCollection results)
	{
		if (properties != null && results != null && (SPSearchUtility.IsVersionO14(properties.ContractVersion) || SPSearchUtility.IsVersionO14point5(properties.ContractVersion)))
		{
			IEnumerable<ResultTable> relevantResultTables = results.Filter("TableType", KnownTableTypes.RelevantResults);
			MakeRelevantResultTablesFS14Compatible(relevantResultTables);
			IEnumerable<ResultTable> refinementTables = results.Filter("TableType", KnownTableTypes.RefinementResults);
			MakeRefinementTablesFS14Compatible(refinementTables);
		}
	}

	private static void MakeRefinementTablesFS14Compatible(IEnumerable<ResultTable> refinementTables)
	{
		if (refinementTables == null || refinementTables.Count() <= 0)
		{
			return;
		}
		foreach (ResultTable refinementTable in refinementTables)
		{
			if (refinementTable.ContainsColumn("PartitionId"))
			{
				refinementTable.RemoveColumn("PartitionId");
			}
			if (refinementTable.ContainsColumn("RefinementCount"))
			{
				refinementTable.AddColumn(new DataColumn("RefinementCountNew", typeof(int)));
			}
			else
			{
				ULS.SendTraceTag(2451669u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Column '{0}' does not exist in refinement result table", "RefinementCount");
			}
			if (!refinementTable.ContainsColumn("RefinementToken"))
			{
				ULS.SendTraceTag(2451670u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Column {0} does not exist in refinement result table", "RefinementToken");
			}
			foreach (DataRow resultRow in refinementTable.ResultRows)
			{
				if (refinementTable.ContainsColumn("RefinementCount"))
				{
					try
					{
						int num = Convert.ToInt32(resultRow["RefinementCount"]);
						resultRow["RefinementCountNew"] = num;
					}
					catch (OverflowException ex)
					{
						ULS.SendTraceTag(2451671u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "RefinementCount down cast exception: {0}", Logs.ExceptionInfo((Exception)ex));
						resultRow["RefinementCountNew"] = int.MaxValue;
					}
				}
				if (!refinementTable.ContainsColumn("RefinementToken"))
				{
					continue;
				}
				if (refinementTable.ContainsColumn("RefinerName") && refinementTable.ContainsColumn("RefinementName") && refinementTable.ContainsColumn("RefinementToken"))
				{
					string text = resultRow["RefinerName"] as string;
					string text2 = resultRow["RefinementName"] as string;
					string text3 = resultRow["RefinementToken"] as string;
					resultRow["RefinementToken"] = FS14RefinementUtil.GetRefinementToken(text2, text, text3);
					continue;
				}
				StringBuilder stringBuilder = new StringBuilder();
				if (!refinementTable.ContainsColumn("RefinerName"))
				{
					stringBuilder.Append("RefinerName");
				}
				if (!refinementTable.ContainsColumn("RefinementName"))
				{
					stringBuilder.Append(" ");
					stringBuilder.Append("RefinementName");
				}
				if (!refinementTable.ContainsColumn("RefinementToken"))
				{
					stringBuilder.Append(" ");
					stringBuilder.Append("RefinementToken");
				}
				ULS.SendTraceTag(2451672u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Unable to create refinement token due to missing columns in result table collection: {0}", stringBuilder.ToString());
			}
			if (refinementTable.Table.Columns.Contains("RefinementCount"))
			{
				refinementTable.RemoveColumn("RefinementCount");
				refinementTable.RenameColumn("RefinementCountNew", "RefinementCount");
			}
		}
	}

	private static void MakeRelevantResultTablesFS14Compatible(IEnumerable<ResultTable> relevantResultTables)
	{
		if (relevantResultTables == null || relevantResultTables.Count() <= 0)
		{
			return;
		}
		foreach (ResultTable relevantResultTable in relevantResultTables)
		{
			if (relevantResultTable.ContainsColumn("PartitionId"))
			{
				relevantResultTable.RemoveColumn("PartitionId");
			}
			if (relevantResultTable.ContainsColumn("FileExtension"))
			{
				foreach (DataRow resultRow in relevantResultTable.ResultRows)
				{
					if (resultRow["FileExtension"] is string text)
					{
						resultRow["FileExtension"] = text.ToUpperInvariant();
					}
				}
			}
			else
			{
				ULS.SendTraceTag(2451673u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Column '{0}' does not exist in relevant result table; cannot upper case it.", "FileExtension");
			}
		}
	}

	private void AddPropertyDefaultsIfMissing(QueryProperties properties, SearchServiceApplication ssa)
	{
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected I4, but got Unknown
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected O, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		if (SPSearchUtility.IsVersionO14(properties.ContractVersion))
		{
			int timeout = properties.Timeout;
			properties.Timeout = timeout;
		}
		if (string.IsNullOrEmpty(properties.ClientType))
		{
			properties.ClientType = ((object)(QueryLogClientType)0).ToString();
		}
		if (properties.CorrelationId == Guid.Empty)
		{
			properties.CorrelationId = Guid.NewGuid();
			ULS.SendTraceTag(2233796u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ImsQueryInternal::AddPropertyDefaultsIfMissing, correlation id was empty, setting new correlation id: {0}", properties.CorrelationId.ToString());
		}
		if (properties.Id == null)
		{
			properties.Id = Guid.NewGuid().ToString();
		}
		if (!QueryProperties.IsDebugMode((IReadOnlyPropertyCollection)(object)properties) || (SPPersistedObject)(object)ssa == (SPPersistedObject)null || !ssa.AllowQueryDebugMode)
		{
			properties["DebugMode"] = false;
		}
		if (!SPSearchUtility.IsVersionO14(properties.ContractVersion) && !SPSearchUtility.IsVersionO14point5(properties.ContractVersion))
		{
			if (properties.IsEDiscoveryTemplate((IReadOnlyPropertyCollection)(object)properties) && properties.RowLimit > ssa.DiscoveryMaxRowLimit)
			{
				properties.RowLimit = ssa.DiscoveryMaxRowLimit;
			}
			else if (!properties.IsEDiscoveryTemplate((IReadOnlyPropertyCollection)(object)properties) && properties.RowLimit > ssa.MaxRowLimit)
			{
				properties.RowLimit = ssa.MaxRowLimit;
			}
			return;
		}
		_ = properties.SourceId;
		if (properties.SourceId.Equals(Guid.Empty))
		{
			ScopeCache scopeCache = ScopeCache.GetScopeCache(ssa);
			ScopeInformation val = null;
			scopeCache.TryGetSharedScope(0, ref val);
			MapScopeToPeopleSource(properties, val.Name);
			_ = properties.SourceId;
			if (properties.SourceId.Equals(Guid.Empty))
			{
				MapScopeToPeopleSource(properties, StringResourceManager.GetInvariantCultureString((LocStringId)25));
			}
		}
		properties.EnableInterleaving = false;
		properties.EnableQueryRules = false;
		properties.BypassResultTypes = true;
		KeywordQueryProperties val2 = (KeywordQueryProperties)(object)((properties is KeywordQueryProperties) ? properties : null);
		if (val2 != null)
		{
			val2.EnableSorting = true;
			val2.MaxKeywordQueryTextLength = ((ssa.MaxKeywordQueryTextLength > 2048) ? ssa.MaxKeywordQueryTextLength : 2048);
			if (((QueryProperties)val2).AlertInfo != null && !((QueryProperties)val2)._Properties.ContainsKey(SearchAlert.PropBagKey_AlertBaselineTime))
			{
				((QueryProperties)val2)._Properties[SearchAlert.PropBagKey_ChangeType] = (int)((QueryProperties)val2).AlertInfo.ChangeType;
				((QueryProperties)val2)._Properties[SearchAlert.PropBagKey_AlertBaselineTime] = ((QueryProperties)val2).AlertInfo.LastUpdateTime;
			}
			if (string.Compare(properties.SourceId.ToString(), "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", ignoreCase: true) == 0 && val2.SortList != null)
			{
				SortCollection sortList = val2.SortList;
				if (sortList.Exists("LastName"))
				{
					SortCollection val3 = new SortCollection();
					IEnumerator<Sort> enumerator = (IEnumerator<Sort>)sortList.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (string.Compare(enumerator.Current.Property, "LastName") != 0)
						{
							val3.Add(enumerator.Current.Property, enumerator.Current.Direction);
						}
					}
					val2.SortList = val3;
				}
			}
		}
		if (string.IsNullOrEmpty(properties.ClientType) || ssa.GetClientTypeId(properties.ClientType) == 0)
		{
			properties.ClientType = ((object)(QueryLogClientType)7).ToString();
		}
		if (properties.Timeout == 0)
		{
			properties.MaxTimeout = 0;
		}
		else
		{
			properties.MaxTimeout = ((properties.Timeout > ssa.MaxQueryTimeout) ? properties.Timeout : ssa.MaxQueryTimeout);
		}
		properties.RowLimit = ((properties.RowLimit > ssa.AllowedMaxRowLimitSp14) ? ssa.AllowedMaxRowLimitSp14 : properties.RowLimit);
	}

	private void MapScopeToPeopleSource(QueryProperties properties, string scopeName)
	{
		KeywordQueryProperties val = (KeywordQueryProperties)(object)((properties is KeywordQueryProperties) ? properties : null);
		if (val != null && !string.IsNullOrEmpty(val.HiddenConstraints) && HasPeopleScopeRestriction(val.HiddenConstraints, scopeName))
		{
			properties.SourceId = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");
		}
		_ = properties.SourceId;
		if (properties.SourceId.Equals(Guid.Empty) && HasPeopleScopeRestriction(properties.QueryText, scopeName))
		{
			properties.SourceId = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");
		}
	}

	private void LogPrincipalInfo(IPrincipal threadPrincipal, QueryProperties properties)
	{
		if (!QueryProperties.IsDebugMode((IReadOnlyPropertyCollection)(object)properties))
		{
			return;
		}
		ULS.SendTraceTag(2199715u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, string.Concat("Current principal: <name>", threadPrincipal, "</name>"));
		ULS.SendTraceTag(2199744u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, string.Concat("Identity: <name>", threadPrincipal.Identity, "</name>"));
		ULS.SendTraceTag(2199745u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Identity.Name: <name>" + threadPrincipal.Identity.Name + "</name>");
		IClaimsPrincipal val = (IClaimsPrincipal)((threadPrincipal is IClaimsPrincipal) ? threadPrincipal : null);
		if (val == null)
		{
			return;
		}
		ULS.SendTraceTag(2199746u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Claims principal identities: ");
		foreach (IClaimsIdentity identity in val.Identities)
		{
			ULS.SendTraceTag(2199747u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "    " + identity);
			foreach (Claim claim in identity.Claims)
			{
				ULS.SendTraceTag(2199748u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "ClaimType: " + claim.ClaimType + " ClaimValue: " + claim.Value + " ClaimOriginalIssuer: " + claim.OriginalIssuer);
			}
		}
	}

	internal IDictionary<string, int> BuildClaimsSummary(string label, IEnumerable<string> claimSet, IDictionary<string, string[]> expectedIssuer, ICollection<string> ignoredTypes, bool asUnexpected = false)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		HashSet<Pair<string, string>> hashSet = new HashSet<Pair<string, string>>();
		int num = 0;
		foreach (string item in claimSet)
		{
			try
			{
				Claim val = FastDecodeUtils.DecodeClaim(item);
				num++;
				if (expectedIssuer != null && expectedIssuer.TryGetValue(val.ClaimType, out var value) && value != null && !value.Contains(val.OriginalIssuer, StringComparer.OrdinalIgnoreCase))
				{
					hashSet.Add(new Pair<string, string>(val.ClaimType, val.OriginalIssuer));
				}
				bool flag = true;
				if (ignoredTypes == null || !ignoredTypes.Contains(val.ClaimType, StringComparer.OrdinalIgnoreCase))
				{
					flag = false;
					if (dictionary.TryGetValue(val.ClaimType, out var value2))
					{
						dictionary[val.ClaimType] = value2 + 1;
					}
					else
					{
						dictionary.Add(val.ClaimType, 1);
					}
				}
				ULSTraceLevel val2 = (ULSTraceLevel)100;
				if (!flag && asUnexpected && num < 10)
				{
					val2 = (ULSTraceLevel)50;
				}
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, val2))
				{
					ULS.SendTraceTag(24413136u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, val2, "{0} : ClaimSetCompareMode: {1} Claim Type={2}, Value=<name>{3}</name>, OriginalIssuer={4}", new object[5] { componentName, label, val.ClaimType, val.Value, val.OriginalIssuer });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24413137u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "{0} : ClaimSetCompareMode: {1} Unexpected exception while handling encoded claim {2}, exception={3}", new object[4] { componentName, label, item, ex });
			}
		}
		foreach (Pair<string, string> item2 in hashSet)
		{
			if (expectedIssuer.TryGetValue(item2.First, out var value3))
			{
				ULS.SendTraceTag(24413138u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "{0} : ClaimSetCompareMode: {1} Claim Type={2} expected OriginalIssuer in ({3}), found {4}", new object[5]
				{
					componentName,
					label,
					item2.First,
					string.Join(",", value3),
					item2.Second
				});
			}
		}
		return dictionary;
	}

	internal int LogClaimsSummary(string label, IDictionary<string, int> claimsSummary, bool asUnexpected = false)
	{
		int num = 0;
		foreach (KeyValuePair<string, int> item in claimsSummary)
		{
			string text = item.Key;
			int num2 = text.LastIndexOf('/');
			if (num2 >= 0)
			{
				text = text.Substring(num2 + 1);
			}
			if (asUnexpected)
			{
				ULS.SendTraceTag(25020033u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "{0} : ClaimSetCompareMode: {1} Claim Type={2} ({3}), occurrences={4}", new object[5] { componentName, label, text, item.Key, item.Value });
			}
			else
			{
				ULS.SendTraceTag(24413139u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : ClaimSetCompareMode: {1} Claim Type={2} ({3}), occurrences={4}", new object[5] { componentName, label, text, item.Key, item.Value });
			}
			num += item.Value;
		}
		return num;
	}

	internal int SummarizeClaimSet(string label, IEnumerable<string> claimSet, IDictionary<string, string[]> expectedIssuer, ICollection<string> ignoredTypes, bool asUnexpected = false)
	{
		return LogClaimsSummary(label, BuildClaimsSummary(label, claimSet, expectedIssuer, ignoredTypes, asUnexpected), asUnexpected);
	}

	internal IList<Claim> GetUnifiedGroupsClaims(QueryProperties properties)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		object obj = null;
		properties.TryGetValue("UnifiedGroupIds", ref obj);
		if (obj == null)
		{
			return null;
		}
		IList<Claim> list = null;
		IList<Guid> list2 = obj as IList<Guid>;
		if (list2 == null)
		{
			if (!(obj is IEnumerable enumerable))
			{
				ULS.SendTraceTag(24413140u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "{0} : ClaimSetCompareMode: Query property {1} from SharePoint doesn't have expected type (found: {2}), can't build unified groups claims.", new object[3]
				{
					componentName,
					"UnifiedGroupIds",
					list2.GetType().Name
				});
			}
			else
			{
				list = new List<Claim>();
				foreach (object item in enumerable)
				{
					list.Add(new Claim("http://schemas.microsoft.com/office/2015/11/groupobjectid", item.ToString(), "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "ClaimProvider:Tenant"));
				}
			}
		}
		else
		{
			list = new List<Claim>(list2.Count);
			foreach (Guid item2 in list2)
			{
				list.Add(new Claim("http://schemas.microsoft.com/office/2015/11/groupobjectid", item2.ToString(), "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "ClaimProvider:Tenant"));
			}
		}
		return list;
	}

	private static void CheckGuestUser(IPrincipal threadPrincipal, QueryProperties properties)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (SPKillSwitch.IsActivated(TWSTrimQueryPropertiesForGuestKillSwitch2, "2018-01-11", "TWSTrimQueryPropertiesForGuestKillSwitch"))
		{
			return;
		}
		IIdentity identity = threadPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (SearchAdminUtils.IsSpo() && !SearchAdminUtils.IsRegularIntranetUser(val) && !SearchAdminUtils.RunningAsService())
		{
			KeywordQueryProperties val2 = (KeywordQueryProperties)(object)((properties is KeywordQueryProperties) ? properties : null);
			if (val2 != null)
			{
				ULS.SendTraceTag(25261959u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : Suppressing query features disallowed for guest user: EnableSpellcheck (was: {1})", new object[2] { componentName, val2.EnableSpellcheck });
				val2.EnableSpellcheck = (SpellcheckMode)1;
			}
		}
	}

	private void CheckSharePointClaimsCompareMode(IPrincipal threadPrincipal, QueryProperties properties)
	{
		object obj = default(object);
		if (!properties.TryGetValue("SharePointClaimSet", ref obj) || obj == null || SPKillSwitch.IsActivated(ClaimSetComparisonKillSwitch, "2017-07-19", "ClaimSetComparisonKillSwitch"))
		{
			return;
		}
		object obj2 = default(object);
		if (properties.TryGetValue("SearchAllTenantContent", ref obj2))
		{
			bool flag = true;
			if (obj2 is bool)
			{
				flag = (bool)obj2;
			}
			if (flag)
			{
				ULS.SendTraceTag(25261960u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : ClaimSetCompareMode: Skipping claim set comparison for privileged query (service account claims not used for security trimming).", new object[1] { componentName });
				return;
			}
		}
		IIdentity identity = threadPrincipal.Identity;
		ClaimsIdentity val = (ClaimsIdentity)((identity is ClaimsIdentity) ? identity : null);
		if (val == null)
		{
			ULS.SendTraceTag(24413141u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "{0} : ClaimSetCompareMode: query has no claims identity in thread principal, tenant={1}, clientType={2}", new object[3]
			{
				componentName,
				properties.PartitionId,
				properties.ClientType ?? "(null)"
			});
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		encoder.Encode((IEnumerable<Claim>)val.Claims, (ICollection<string>)hashSet);
		string[] array = obj.ToString().Split(' ');
		SummarizeClaimSet("Expected claims", array, ExpectedIssuers, null);
		SummarizeClaimSet("Actual claims", hashSet, ExpectedIssuers, null);
		int num = 0;
		IEnumerable<string> enumerable = hashSet.Except(array);
		bool flag2 = false;
		int value = 0;
		if (enumerable.Any())
		{
			IList<Claim> unifiedGroupsClaims = GetUnifiedGroupsClaims(properties);
			if (unifiedGroupsClaims == null)
			{
				ULS.SendTraceTag(24413142u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : ClaimSetCompareMode: query has no unified group IDs from SharePoint, any unexpected group object ID claims could be unified groups.", new object[1] { componentName });
			}
			else
			{
				Collection<string> collection = new Collection<string>();
				encoder.Encode((IEnumerable<Claim>)unifiedGroupsClaims, (ICollection<string>)collection);
				ULS.SendTraceTag(24413143u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : ClaimSetCompareMode: {1} unified group IDs from SharePoint.", new object[2] { componentName, unifiedGroupsClaims.Count });
				enumerable = enumerable.Except(collection);
				flag2 = true;
			}
			IDictionary<string, int> dictionary = BuildClaimsSummary("Unexpected claims", enumerable, null, IgnoreSharePointClaimTypesAddedOnAuth, asUnexpected: true);
			num = LogClaimsSummary("Unexpected claims", dictionary, asUnexpected: true);
			if (!dictionary.TryGetValue("http://schemas.microsoft.com/office/2015/11/groupobjectid", out value))
			{
				value = 0;
			}
		}
		IEnumerable<string> claimSet = array.Except(hashSet);
		int num2 = SummarizeClaimSet("Missing claims", claimSet, null, IgnoredSharePointClaimTypes, asUnexpected: true);
		if (num2 > 0)
		{
			ULS.SendTraceTag(24413144u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "{0} : ClaimSetCompareMode: actual claims identity lacks {1} expected claims in comparison with SharePoint claims", new object[2] { componentName, num2 });
		}
		if (num > 0)
		{
			if (flag2)
			{
				ULS.SendTraceTag(24413145u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "{0} : ClaimSetCompareMode: actual claims identity has {1} unexpected claims in comparison with SharePoint claims (after removing unified groups)", new object[2] { componentName, num });
			}
			else if (num == value)
			{
				ULS.SendTraceTag(24413146u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "{0} : ClaimSetCompareMode: actual claims identity has {1} unmatched group object ID claims (could be unified groups missing from SharePoint)", new object[2] { componentName, num });
			}
			else
			{
				ULS.SendTraceTag(24413147u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, "{0} : ClaimSetCompareMode: actual claims identity has {1} unexpected claims in comparison with SharePoint claims ({2} potential unified groups)", new object[3] { componentName, num, value });
			}
		}
		if (num == 0 && num2 == 0)
		{
			ULS.SendTraceTag(24413148u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : ClaimSetCompareMode: actual and expected claim sets match", new object[2] { componentName, num2 });
		}
	}

	private static void AddMissingTableTypes(QueryProperties properties, ResultTableCollection tables)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (ResultType value in Enum.GetValues(typeof(ResultType)))
		{
			if ((properties.ResultTypes & value) != 0 && !tables.Exists(value))
			{
				ResultTable val2 = ResultTableCollectionUtil.CreateFromRecords((IEnumerable<IRecord>)(object)new IRecord[0], ((object)value).ToString(), isTotalRowsExact: true, properties.TimeZoneID, null, null);
				val2.QueryId = tables.QueryId;
				tables.Add(val2);
			}
		}
	}

	private void CheckWhetherToIgnoreTenantization(Guid ssaId, QueryProperties props)
	{
		if (!ignoreTenantizationMapping.ContainsKey(ssaId))
		{
			bool value = false;
			SearchServiceApplication application = SearchServiceApplication.GetApplication(ssaId);
			try
			{
				int integerProperty = SearchAdminUtils.GetIntegerProperty(application, application.GetPropertyAccessName("IgnoreTenantization"), 0);
				value = integerProperty == 1;
			}
			catch (FileNotFoundException)
			{
			}
			catch (FaultException<ExceptionDetail>)
			{
			}
			ignoreTenantizationMapping.TryAdd(ssaId, value);
		}
		if (ignoreTenantizationMapping.TryGetValue(ssaId, out var value2) && value2)
		{
			props.PartitionId = SPServiceApplicationUtilities.DefaultPartitionId;
			ULS.SendTraceTag(2199749u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : IgnoreTenantization property is set to {0}, and PartitionId's value is {1}", new object[2] { value2, props.PartitionId });
		}
	}

	private static string ClaimsToString(IEnumerable<IClaimsIdentity> claimsIdentities)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IClaimsIdentity claimsIdentity in claimsIdentities)
		{
			stringBuilder.Append("IClaimsIdentity[");
			stringBuilder.Append("authenticationType=" + ((IIdentity)claimsIdentity).AuthenticationType);
			stringBuilder.Append(",bootstrapToken=" + claimsIdentity.BootstrapToken);
			stringBuilder.Append(",isAuthenticated=" + ((IIdentity)claimsIdentity).IsAuthenticated);
			stringBuilder.Append(",label=" + claimsIdentity.Label);
			stringBuilder.Append(",name=" + ((IIdentity)claimsIdentity).Name);
			stringBuilder.Append(",nameClaimType=" + claimsIdentity.NameClaimType);
			stringBuilder.AppendLine(",roleClaimType=" + claimsIdentity.RoleClaimType);
			stringBuilder.AppendLine(",claims={");
			foreach (Claim claim in claimsIdentity.Claims)
			{
				stringBuilder.Append("(");
				stringBuilder.Append("claimType=" + claim.ClaimType);
				stringBuilder.Append(",value=" + claim.Value);
				stringBuilder.Append(",valueType=" + claim.ValueType);
				stringBuilder.Append(",issuer=" + claim.Issuer);
				stringBuilder.Append(",originalIssuer=" + claim.OriginalIssuer);
				stringBuilder.Append(",properties=<");
				foreach (KeyValuePair<string, string> property in claim.Properties)
				{
					stringBuilder.Append(property.Key).Append("=").Append(property.Value)
						.Append(",");
				}
				stringBuilder.AppendLine(">)");
			}
			stringBuilder.Append("}] ");
		}
		return stringBuilder.ToString();
	}

	private static void HandleRefinementFilters(KeywordQueryProperties properties)
	{
		if (!SPSearchUtility.IsVersionO14(((QueryProperties)properties).ContractVersion) && !SPSearchUtility.IsVersionO14point5(((QueryProperties)properties).ContractVersion))
		{
			return;
		}
		StringCollection stringCollection = new StringCollection();
		StringEnumerator enumerator = properties.RefinementFilters.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				string empty = string.Empty;
				string text = string.Empty;
				string text2 = string.Empty;
				FS14RefinementUtil.GetRefinementTokenData(current, ref empty, ref text, ref text2);
				if (text.Equals("sitename", StringComparison.OrdinalIgnoreCase))
				{
					text = "SitePath";
					if (text2.EndsWith("\"", StringComparison.OrdinalIgnoreCase) && !text2.EndsWith("*\"", StringComparison.OrdinalIgnoreCase) && !text2.Equals("\"\"", StringComparison.OrdinalIgnoreCase))
					{
						text2 = text2.Substring(0, text2.Length - 1) + "*\"";
					}
				}
				if (text2.StartsWith("^", StringComparison.OrdinalIgnoreCase) && text2.EndsWith("$", StringComparison.OrdinalIgnoreCase))
				{
					text2 = text2.Substring(1, text2.Length - 2);
					if (text.Equals("owstaxid", StringComparison.OrdinalIgnoreCase))
					{
						int num = text2.IndexOf("#", StringComparison.OrdinalIgnoreCase);
						if (num > 0 && text2.StartsWith("\"", StringComparison.OrdinalIgnoreCase) && text2.EndsWith("\"", StringComparison.OrdinalIgnoreCase))
						{
							text = text2.Substring(1, num - 1);
							text2 = "\"" + text2.Substring(num + 1);
						}
					}
				}
				string value = text + ":" + text2;
				ULS.SendTraceTag(2409369u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Decoded RefinementFilter");
				stringCollection.Add(value);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		properties.RefinementFilters = stringCollection;
	}

	private bool ShouldThrottlingIgnoreRemoteProviderLatencies(Guid ssaId)
	{
		if (shouldIgnoreRemoteProviderLatenciesForThrottling.HasValue)
		{
			return shouldIgnoreRemoteProviderLatenciesForThrottling.Value;
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(ssaId);
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			shouldIgnoreRemoteProviderLatenciesForThrottling = (bool)application.GetSetting("Config:QueryThrottlingIgnoreRemoteProviderLatencies");
		}
		else
		{
			shouldIgnoreRemoteProviderLatenciesForThrottling = false;
		}
		return shouldIgnoreRemoteProviderLatenciesForThrottling.Value;
	}

	private int GetThrottlingReportingTime(ResultTableCollection resultTables, int totalExecutionTimeMs, QueryExecutionContext executionContext, Guid ssaId)
	{
		int num = 0;
		if (!ShouldThrottlingIgnoreRemoteProviderLatencies(ssaId))
		{
			num = executionContext.RemoteFlowOverheadMs;
		}
		int num2 = ((totalExecutionTimeMs > num) ? (totalExecutionTimeMs - num) : totalExecutionTimeMs);
		ULS.SendTraceTag(2475932u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "Ignoring remote execution overhead of {0} ms. Using throttling time {1} ms of total time {2} ms", num, num2, totalExecutionTimeMs);
		return num2;
	}

	private static string SerializeToQueryString(QueryProperties properties)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(((object)properties).GetType());
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject((Stream)memoryStream, (object)properties);
		byte[] array = new byte[memoryStream.Length];
		Array.Copy(memoryStream.GetBuffer(), array, array.Length);
		return Encoding.UTF8.GetString(array);
	}

	private static string SerializeToResultString(ResultTableCollection resultTableCollection)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(((object)resultTableCollection).GetType());
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject((Stream)memoryStream, (object)resultTableCollection);
		byte[] array = new byte[memoryStream.Length];
		Array.Copy(memoryStream.GetBuffer(), array, array.Length);
		return Encoding.UTF8.GetString(array);
	}

	private void PreQueryExecute(KeywordQueryProperties keywordProperties)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (keywordProperties == null)
		{
			return;
		}
		if (keywordProperties.EnableSorting)
		{
			if (keywordProperties.SortList.Count == 0)
			{
				keywordProperties.SortList.Add("Rank", (SortDirection)1);
				keywordProperties.SortList.Add("IndexDocId", (SortDirection)0);
			}
		}
		else
		{
			keywordProperties.SortList.Clear();
		}
		if (IsBackwardCompatVersion(((QueryProperties)keywordProperties).ContractVersion))
		{
			((QueryProperties)keywordProperties).QueryText = GetBackwardCompatModifiedQuery(((QueryProperties)keywordProperties).QueryText, keywordProperties.EnableFQL);
		}
		if (IsHebrewQuery(keywordProperties))
		{
			HebrewPreprocessor hebrewPreprocessor = new HebrewPreprocessor();
			string text = hebrewPreprocessor.Process(((QueryProperties)keywordProperties).QueryText);
			ULSTraceLevel val = (ULSTraceLevel)(QueryProperties.IsDebugMode((IReadOnlyPropertyCollection)(object)keywordProperties) ? 20 : 200);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, val))
			{
				ULS.SendTraceTag(2888656u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, val, componentName + " : Preprocessed query, original: '{0}' processed: '{1}'", new object[2]
				{
					((QueryProperties)keywordProperties).QueryText,
					text
				});
			}
			((QueryProperties)keywordProperties).QueryText = text;
			((QueryProperties)keywordProperties).OriginalQueryText = text;
		}
	}

	private static bool IsHebrewQuery(KeywordQueryProperties keywordProperties)
	{
		CultureInfo culture = ((QueryProperties)keywordProperties).Culture;
		if (culture != null && "he".Equals(culture.TwoLetterISOLanguageName, StringComparison.InvariantCultureIgnoreCase))
		{
			return true;
		}
		string queryText = ((QueryProperties)keywordProperties).QueryText;
		if (string.IsNullOrEmpty(queryText))
		{
			return false;
		}
		foreach (char c in queryText)
		{
			if (c >= '\u0590' && c < '\u0600')
			{
				return true;
			}
		}
		return false;
	}
}
