using System;
using System.Collections.Specialized;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Auth;
using Microsoft.Office.Server.Search.Query.Chameleon.Authentication;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.Office.Server.Search.WebServices;
using Microsoft.Office.Server.Search.WebServices.Authentication;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class ImsHttpQueryHandler : IHttpRequestHandler
{
	private readonly IOAuthTokenValidator TokenValidator;

	private IBearerAuthenticationProvider EvoAuthenticationTokenHandler;

	private readonly IServiceContextScopeFactory ServiceContextScopeFactory;

	private readonly ISearchChallengeProvider SpoSearchChallengeProvider;

	private readonly ISearchChallengeProvider XapSearchChallengeProvider;

	private readonly IRealmResolver RealmResolver;

	private readonly IRedirectionInfoProvider FailoverRedirectionHandler;

	private readonly IRedirectionInfoProvider TenantRedirectionHandler;

	internal IImsService Service { get; private set; }

	internal Guid SsaId { get; private set; }

	internal IQueryThrottlingService QueryThrottlingService { get; private set; }

	internal string ConstellationName { get; private set; }

	public ImsHttpQueryHandler(IImsService queryService, Guid ssaId, string constellationName, IOAuthTokenValidator tokenValidator, IBearerAuthenticationProvider authTokenHandler, IServiceContextScopeFactory serviceContextScopeFactory, ISearchChallengeProvider spoSearchChallengeProvider, ISearchChallengeProvider xapSearchChallengeProvider, IRealmResolver realmResolver, IRedirectionInfoProvider failoverRedirectionHandler, IRedirectionInfoProvider tenantRedirectionHandler)
	{
		if (tokenValidator == null)
		{
			throw new ArgumentNullException("tokenValidator");
		}
		Service = queryService;
		SsaId = ssaId;
		ConstellationName = constellationName;
		TokenValidator = tokenValidator;
		ServiceContextScopeFactory = serviceContextScopeFactory;
		SpoSearchChallengeProvider = spoSearchChallengeProvider;
		XapSearchChallengeProvider = xapSearchChallengeProvider;
		EvoAuthenticationTokenHandler = authTokenHandler;
		RealmResolver = realmResolver;
		FailoverRedirectionHandler = failoverRedirectionHandler;
		TenantRedirectionHandler = tenantRedirectionHandler;
		QueryThrottlingService = new QueryThrottlingComponent();
	}

	public async Task Execute(HttpListenerContextBase context)
	{
		QueryTimer timer = new QueryTimer();
		object requestResult = null;
		IQueryEndpointMethod endpointHandler = null;
		EnsureCorrelationIdHeaders(context);
		try
		{
			if (!Flighting.IsFeatureEnabled("TWSSearchQueryEndpoint", TimeSpan.FromMinutes(5.0)))
			{
				ULS.SendTraceTag(23611474u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "HTTP SearchQueryEndpoint flight is DISABLED");
				WriteStatusResponse(context.Response, 404, "Not Found");
				return;
			}
			timer.Sample("init");
			IQuerySerializer val = RequestResponseSerializerFactory.CreateMixedSerializer(context);
			string rawUrl = context.Request.RawUrl;
			bool flag = QueryEndpointMethodFactory.RequiresTokenAuthentication(rawUrl);
			bool flag2 = QueryEndpointMethodFactory.RequiresPrimaryFarm(rawUrl);
			endpointHandler = QueryEndpointMethodFactory.CreateEndpointMethod(context, Service, SsaId, ConstellationName, val);
			context.Response.ContentType = val.DefaultContentType;
			string output = $"QueryHandler : RawUrl: [{rawUrl}], requires auth: {flag}.";
			ULS.SendTraceTag(23611475u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output);
			if (flag2)
			{
				RedirectionInfo redirectionInfo = FailoverRedirectionHandler.GetRedirectionInfo(Guid.Empty);
				if (redirectionInfo.IsRedirectionNeeded)
				{
					context.Response.AddHeader("X-SP-RedirectType", redirectionInfo.RedirectionType);
					context.Response.AddHeader("Location", redirectionInfo.Location);
					context.Response.AddHeader("X-Fast-PrimaryFarm", redirectionInfo.Location);
					throw new TemporaryRedirectException("Temporary Failover Redirect");
				}
			}
			timer.Sample("prcheck");
			InternalQueryContext internalQueryContext = new InternalQueryContext();
			if (flag)
			{
				internalQueryContext = Authenticate(context, timer);
			}
			timer.Sample("auth");
			endpointHandler.ReadRequest();
			internalQueryContext.Claims.AddRange(endpointHandler.ExtractClaimsFromRequest());
			ClaimsUtils.SetPrincipal(internalQueryContext.GetClaimsPrincipal());
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				foreach (Claim claim in internalQueryContext.Claims)
				{
					ULS.SendTraceTag(36512212u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Passed claim: {0}={1}, ValueType={2}, Issuer={3}, OriginalIssuer={4}", claim.ClaimType, claim.Value, claim.ValueType, claim.Issuer, claim.OriginalIssuer);
				}
			}
			timer.Sample("read");
			string throttleErrorMessage;
			bool flag3 = QueryThrottlingService.ShouldThrottleQuery(internalQueryContext.SearchScope, SsaId, out throttleErrorMessage);
			timer.Sample("throttle");
			if (flag3)
			{
				Exception ex = (Exception)((throttleErrorMessage != null) ? new QueryThrottledException(throttleErrorMessage) : new QueryThrottledException());
				ExceptionUtilities.TranslateExceptionToImsServiceFaultException(ex);
				throw ex;
			}
			SPSiteSubscriptionIdentifier val2 = new SPSiteSubscriptionIdentifier(internalQueryContext.SiteSubscriptionId);
			SPServiceContext context2 = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, val2);
			using (ServiceContextScopeFactory.GetServiceContextScope(context2))
			{
				requestResult = endpointHandler.ExecuteEndpointMethod(timer, internalQueryContext.SearchScope);
			}
		}
		catch (MethodNotFoundException ex2)
		{
			MethodNotFoundException ex3 = ex2;
			ULS.SendExceptionTag(23635787u, ULSCat.msoulscat_SEARCH_Query, (Exception)(object)ex3, "{0}", Logs.ExceptionInfo((Exception)(object)ex3));
			WriteStatusResponse(context.Response, 404, "Not Found");
		}
		catch (AuthException ex4)
		{
			AuthException ex5 = ex4;
			ULS.SendTraceTag(25809806u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "{0}: {1}", ex5.GetLoggableMessage(), Logs.ExceptionInfo((Exception)(object)ex5));
			WriteStatusResponse(context.Response, 401, "Unauthorized");
		}
		catch (BadRequestException ex6)
		{
			BadRequestException ex7 = ex6;
			ULS.SendExceptionTag(23635788u, ULSCat.msoulscat_SEARCH_Query, (Exception)(object)ex7, "{0}", Logs.ExceptionInfo((Exception)(object)ex7));
			WriteStatusResponse(context.Response, 400, ((Exception)(object)ex7).Message);
		}
		catch (TemporaryRedirectException ex8)
		{
			TemporaryRedirectException ex9 = ex8;
			ULS.SendExceptionTag(34927878u, ULSCat.msoulscat_SEARCH_Query, (Exception)(object)ex9, "{0}", Logs.ExceptionInfo((Exception)(object)ex9));
			WriteStatusResponse(context.Response, 307, "Temporary Redirect");
		}
		catch (Exception ex10)
		{
			ULS.SendExceptionTag(23183367u, ULSCat.msoulscat_SEARCH_Query, ex10, "{0}", Logs.ExceptionInfo(ex10));
			SearchServiceApplicationFault faultFromException = ExceptionUtilities.GetFaultFromException(ex10);
			if (faultFromException != null)
			{
				WriteStatusResponse(context.Response, 520, "SearchServiceApplicationFault");
				requestResult = faultFromException;
			}
			else
			{
				WriteStatusResponse(context.Response, 500, "Internal Server Error");
			}
		}
		Guid correlationId = ULS.CorrelationGet();
		context.Response.AddHeader("Endpoint-Timings", timer.GetResults());
		context.Response.AddHeader("Request-Handler-Host", Environment.MachineName.ToUpperInvariant());
		if (requestResult == null)
		{
			ULS.SendTraceTag(23611477u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "HTTP SearchQueryEndpoint full time sampling: [{0}]", timer.GetResults());
			ULS.CorrelationEnd();
			return;
		}
		byte[] responseBytes = null;
		try
		{
			responseBytes = endpointHandler.PackResult(requestResult);
			timer.Sample("pack");
			string output2 = $"QueryHandler : Endpoint method executed (including failures): result has {responseBytes.Length} bytes";
			ULS.SendTraceTag(23611476u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output2);
			responseBytes = AddExtraPayload(context, responseBytes);
		}
		finally
		{
			ULS.CorrelationEnd();
		}
		try
		{
			if (responseBytes != null)
			{
				await WriteBinaryData(context, responseBytes);
				timer.Sample("write");
			}
			ULS.CorrelationCloseExistingAndStartNew(correlationId);
			ULS.SendTraceTag(36979485u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "HTTP SearchQueryEndpoint full time sampling: [{0}]", timer.GetResults());
			ULS.CorrelationEnd();
		}
		catch (Exception ex11)
		{
			ULS.CorrelationCloseExistingAndStartNew(correlationId);
			ULS.SendTraceTag(36979486u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "HTTP SearchQueryEndpoint full time sampling: [{0}], exception: [{1}]", timer.GetResults(), ex11);
			ULS.CorrelationEnd();
			throw ex11;
		}
	}

	private static byte[] AddExtraPayload(HttpListenerContextBase context, byte[] responseBytes)
	{
		string value = context.Request.Headers.Get("Extra-Payload");
		if (!string.IsNullOrEmpty(value))
		{
			int num = Convert.ToInt32(value);
			byte[] array = new byte[responseBytes.Length + num];
			Buffer.BlockCopy(responseBytes, 0, array, 0, responseBytes.Length);
			responseBytes = array;
		}
		return responseBytes;
	}

	private InternalQueryContext Authenticate(HttpListenerContextBase context, QueryTimer timer)
	{
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		bool flag = context.Request.Headers.AllKeys.Contains("Authorization");
		InternalQueryContext internalQueryContext = new InternalQueryContext();
		Guid guid = Guid.Empty;
		if (flag)
		{
			string text = context.Request.Headers.GetValues("Authorization").FirstOrDefault();
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Replace("Bearer", string.Empty).Trim();
			}
			if (context.Request.Headers.AllKeys.Contains("X-SP-TokenType") && context.Request.Headers.GetValues("X-SP-TokenType").FirstOrDefault() == "EVO")
			{
				string text2 = ChameleonTools.ExtractRealm(context.Request.Url);
				if (string.IsNullOrEmpty(text2))
				{
					throw new BadRequestException($"Authentication realms in uri is missing or invalid [{text2}]", (Exception)null);
				}
				IPrincipal principal = EvoAuthenticationTokenHandler.Authenticate(new AuthenticationHeaderValue("Bearer", text));
				if (principal == null)
				{
					string text3 = "Unable to authenticate principal. Sending challenge to client";
					if (string.IsNullOrEmpty(text))
					{
						text3 = "Unable to authenticate principal, token is empty. Sending challenge to client";
					}
					context.Response.AddHeader("WWW-Authenticate", SpoSearchChallengeProvider.GetChallenge(text2));
					throw AuthException.WithLoggableMessage((AuthenticationFailureReason)5, text3, (Exception)null);
				}
				if (!SPAppOnlyAuthorizationAttribute.IsAuthorized(principal, text2))
				{
					throw new BadRequestException($"Unable to authorize principal {principal.GetAuthenticatedRealm()} for realm: {text2}", (Exception)null);
				}
				internalQueryContext.BootstrapToken = ClaimsUtils.GetBootstrapToken(principal, text);
				timer.Sample("token");
				internalQueryContext.SiteSubscriptionId = RealmResolver.GetSiteSubscriptionIdFromSubStore(new Guid(text2));
				timer.Sample("settings");
				internalQueryContext.Claims.Add(ClaimsUtils.CreateSPIdentityProviderClaim());
				guid = new Guid(text2);
			}
			else
			{
				AuthenticatedUser val = TokenValidator.Authenticate(context.Request.Headers, context.Request.Url);
				if (val == null)
				{
					context.Response.AddHeader("WWW-Authenticate", XapSearchChallengeProvider.GetChallenge(string.Empty));
					throw AuthException.WithLoggableMessage((AuthenticationFailureReason)5, "Unable to authenticate tenant", (Exception)null);
				}
				ULS.SendTraceTag(24413153u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Successfully authenticated user {0} with tenant id {1}", val.Puid, val.TenantGuid);
				internalQueryContext.BootstrapToken = ClaimsUtils.GetBootstrapToken(text);
				timer.Sample("token");
				internalQueryContext.SiteSubscriptionId = RealmResolver.GetSiteSubscriptionIdFromSubStore(val.TenantGuid);
				timer.Sample("settings");
				internalQueryContext.Claims.AddRange(ClaimsUtils.GetUserIdentityClaims(val));
				internalQueryContext.Claims.Add(ClaimsUtils.Create3SIdentityProviderClaim());
				guid = val.TenantGuid;
			}
			internalQueryContext.Claims.Add(ClaimsUtils.CreateEveryoneClaim());
			internalQueryContext.SearchScope = GetUserSearchScope(internalQueryContext.SiteSubscriptionId, context.Request.Headers);
		}
		else
		{
			if (!ClaimsUtils.AllowHeartbeatTenantPassthrough())
			{
				throw AuthException.WithLoggableMessage((AuthenticationFailureReason)5, "Unable to authenticate tenant, valid token is missing", (Exception)null);
			}
			internalQueryContext.Claims = ClaimsUtils.GetHeartbeatIdentityClaims();
			internalQueryContext.SiteSubscriptionId = Constants.HeartbeatTenant;
			internalQueryContext.SearchScope = Constants.HeartbeatScope;
		}
		if (guid != Guid.Empty)
		{
			RedirectionInfo redirectionInfo = TenantRedirectionHandler.GetRedirectionInfo(guid);
			if (redirectionInfo.IsRedirectionNeeded)
			{
				context.Response.AddHeader("X-SP-RedirectType", redirectionInfo.RedirectionType);
				context.Response.AddHeader("Location", redirectionInfo.Location);
				throw new TemporaryRedirectException("Temporary Failover Redirect");
			}
		}
		return internalQueryContext;
	}

	private SearchScope GetUserSearchScope(Guid sitesubscriptionId, NameValueCollection requestHeaders)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		Guid guidHeader = GetGuidHeader(requestHeaders, "X-SP-SiteId", Guid.Empty);
		Guid guidHeader2 = GetGuidHeader(requestHeaders, "X-SP-WebId", Guid.Empty);
		return new SearchScope(sitesubscriptionId, guidHeader, guidHeader2);
	}

	private Guid GetGuidHeader(NameValueCollection requestHeaders, string headerName, Guid defaultValue)
	{
		string text = requestHeaders.Get(headerName);
		if (string.IsNullOrWhiteSpace(text))
		{
			return defaultValue;
		}
		return Guid.Parse(text);
	}

	private void WriteStatusResponse(HttpListenerResponseBase response, int code, string description)
	{
		response.StatusCode = code;
		response.StatusDescription = description;
		response.ContentLength = 0;
	}

	private async Task WriteBinaryData(HttpListenerContextBase context, byte[] data)
	{
		if (data != null)
		{
			context.Response.ContentEncoding = Encoding.UTF8;
			context.Response.ContentLength = data.Length;
			await context.Response.OutputStream.WriteAsync(data, 0, data.Length);
		}
	}

	private void EnsureCorrelationIdHeaders(HttpListenerContextBase context)
	{
		string output = "Unexpected - No correlation set";
		string text = context.Request.Headers["SPResponseGuid"];
		if (!string.IsNullOrWhiteSpace(text))
		{
			text = text.Trim();
			output = $"Using correlation id from SPResponseGuid header: {text}";
		}
		if (!Guid.TryParse(text, out var result))
		{
			result = Guid.NewGuid();
			string text2 = result.ToString();
			context.Request.Headers["SPResponseGuid"] = text2;
			output = $"Created new correlation id: {text2}";
		}
		context.Response.AddHeader("SPRequestGuid", result.ToString());
		ULS.CorrelationCloseExistingAndStartNew(result);
		ULS.SendTraceTag(36979487u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output);
	}
}
