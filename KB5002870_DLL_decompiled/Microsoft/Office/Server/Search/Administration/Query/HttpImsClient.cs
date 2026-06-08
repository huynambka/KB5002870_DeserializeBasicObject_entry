using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.Office.Server.Search.WebServices;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.Administration.Query;

internal class HttpImsClient : IImsService
{
	private readonly string searchEndpointHostUri;

	private readonly ClientRedirectionHandler redirectionHandler;

	private readonly IWebRequestProcessor webRequestCreator;

	public static ChameleonRequest PackRequest(object payload, string method)
	{
		ChameleonRequest chameleonRequest = new ChameleonRequest();
		chameleonRequest.Method = method;
		chameleonRequest.Claims = ChameleonTools.ExtractClaimsFromCurrentPrincipal();
		chameleonRequest.Parameters = new object[1] { payload };
		return chameleonRequest;
	}

	private T UnpackResponse<T>(ChameleonResponse response) where T : class
	{
		return response.ReturnObject.GetParameter() as T;
	}

	public HttpImsClient(string hostUri, ITenantSettings tenantSettings, IDatacenterInfoProvider datacenterInfoProvider, IWebRequestProcessor webRequestCreator)
	{
		this.webRequestCreator = webRequestCreator;
		searchEndpointHostUri = hostUri.TrimEnd('/');
		redirectionHandler = new ClientRedirectionHandler(searchEndpointHostUri, tenantSettings, datacenterInfoProvider, webRequestCreator);
		ULS.SendTraceTag(23611467u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "HttpImsClient : Creating with uri = [{0}]", hostUri);
	}

	public HttpImsClient(string hostUri)
		: this(hostUri, new TenantStoreSettings(), new DatacenterInfoProvider(Constants.RedirectionInfo.RequestType.Query), new QueryWebRequestProcessor())
	{
	}

	private T ExecuteWebRequest<T>(Guid partitionId, int timeout, ChameleonRequest request) where T : class
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		QueryTimer queryTimer = new QueryTimer();
		SPServiceContext val = SPServiceContext.Current;
		if (val == (SPServiceContext)null)
		{
			SPSiteSubscriptionIdentifier val2 = new SPSiteSubscriptionIdentifier(partitionId);
			val = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, val2);
		}
		queryTimer.Sample("gc");
		if (val.SiteSubscriptionId.Id != partitionId)
		{
			throw new BadRequestException($"ServiceContext [{val.SiteSubscriptionId.Id}] doesn't match query properties [{partitionId}]", null);
		}
		SPServiceContextScope val3 = new SPServiceContextScope(val);
		try
		{
			ChameleonResponse response = redirectionHandler.ExecuteWithRetries(request, timeout);
			queryTimer.Sample("rr");
			T result = UnpackResponse<T>(response);
			queryTimer.Sample("ur");
			ULS.SendTraceTag(36769950u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "HttpImsClient ExecuteWebRequest: {0}", queryTimer.GetResults());
			return result;
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	public ResultTableCollection Execute(QueryProperties properties, Guid ssaId)
	{
		QueryTimer queryTimer = new QueryTimer();
		try
		{
			ChameleonRequest chameleonRequest = PackRequest(properties as KeywordQueryProperties, "Execute");
			queryTimer.Sample("pr");
			chameleonRequest.Claims = UpdateClaims(properties, chameleonRequest.Claims);
			queryTimer.Sample("uc");
			ResultTableCollection result = ExecuteWebRequest<ResultTableCollection>(properties.PartitionId, properties.Timeout, chameleonRequest);
			queryTimer.Sample("ewr");
			return result;
		}
		finally
		{
			ULS.SendTraceTag(36769951u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "HttpImsClient Execute: {0}", queryTimer.GetResults());
		}
	}

	private static HashSet<string> UpdateClaims(QueryProperties properties, HashSet<string> existingClaims)
	{
		if (properties.TryGetValue("SearchAllTenantContent", out var value))
		{
			bool flag = true;
			if (value is bool)
			{
				flag = (bool)value;
			}
			if (flag)
			{
				List<Claim> list = new List<Claim>();
				list.Add(SecurityConstants.ServiceMembershipClaim);
				List<Claim> list2 = list;
				IIdentity identity = Thread.CurrentPrincipal.Identity;
				ClaimsIdentity val = (ClaimsIdentity)((identity is ClaimsIdentity) ? identity : null);
				if (val != null)
				{
					list2.AddRange(((IEnumerable<Claim>)val.Claims).Where((Claim c) => c.ClaimType == SPClaimTypes.UserIdentifier));
				}
				return list2.EncodeClaims();
			}
		}
		return existingClaims;
	}

	public QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms)
	{
		QuerySuggestionParameters querySuggestionParameters = new QuerySuggestionParameters();
		querySuggestionParameters.CapitalizeFirstLetters = fCapitalizeFirstLetters;
		querySuggestionParameters.HitHighlighting = fHitHighlighting;
		querySuggestionParameters.NumberOfQuerySuggestions = iNumberOfQuerySuggestions;
		querySuggestionParameters.NumberOfResultSuggestions = iNumberOfResultSuggestions;
		querySuggestionParameters.PrefixMatchAllTerms = fPrefixMatchAllTerms;
		querySuggestionParameters.PreQuerySuggestions = fPreQuerySuggestions;
		querySuggestionParameters.Properties = properties;
		QuerySuggestionParameters payload = querySuggestionParameters;
		ChameleonRequest request = PackRequest(payload, "GetQuerySuggestionsWithResults");
		return ExecuteWebRequest<QuerySuggestionResults>(properties.PartitionId, properties.Timeout, request);
	}

	public QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters)
	{
		QuerySuggestionParameters querySuggestionParameters = new QuerySuggestionParameters();
		querySuggestionParameters.CapitalizeFirstLetters = fCapitalizeFirstLetters;
		querySuggestionParameters.NumberOfQuerySuggestions = iNumberOfQuerySuggestions;
		querySuggestionParameters.NumberOfResultSuggestions = iNumberOfResultSuggestions;
		querySuggestionParameters.Properties = properties;
		QuerySuggestionParameters payload = querySuggestionParameters;
		ChameleonRequest request = PackRequest(payload, "GetZeroTermsQuerySuggestionsWithResults");
		return ExecuteWebRequest<QuerySuggestionResults>(properties.PartitionId, properties.Timeout, request);
	}

	public QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition)
	{
		QueryCompletionParameters queryCompletionParameters = new QueryCompletionParameters();
		queryCompletionParameters.Properties = properties;
		queryCompletionParameters.NumberOfCompletions = numberOfCompletions;
		queryCompletionParameters.Sources = sources;
		queryCompletionParameters.CursorPosition = cursorPosition;
		QueryCompletionParameters payload = queryCompletionParameters;
		ChameleonRequest request = PackRequest(payload, "GetQueryCompletions");
		return ExecuteWebRequest<QueryAutoCompletionResults>(properties.PartitionId, properties.Timeout, request);
	}

	public string GetSearchTerms(KeywordQueryProperties properties)
	{
		ChameleonRequest request = PackRequest(properties, "GetSearchTerms");
		return ExecuteWebRequest<string>(properties.PartitionId, properties.Timeout, request);
	}

	public IDictionary<string, string> GetServiceProperties()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current == (SPServiceContext)null)
		{
			throw new BadRequestException("GetServiceProperties needs context to be instantiated", null);
		}
		ChameleonRequest request = PackRequest(string.Empty, "GetServiceProperties");
		return ExecuteWebRequest<IDictionary<string, string>>(SPSiteSubscriptionIdentifier.op_Implicit(current.SiteSubscriptionId), 15000, request);
	}

	public List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter)
	{
		ChameleonRequest request = PackRequest(filter, "GetQueryParameterSpecification");
		return ExecuteWebRequest<List<QueryParameterSpecification>>(filter.Owner.SPSiteSubscriptionId, 15000, request);
	}
}
