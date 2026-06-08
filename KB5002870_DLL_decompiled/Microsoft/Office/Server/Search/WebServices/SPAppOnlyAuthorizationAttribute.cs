using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebServices.Authentication;

namespace Microsoft.Office.Server.Search.WebServices;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SPAppOnlyAuthorizationAttribute : FilterAttribute, IAuthorizationFilter, IFilter
{
	private const string SharePointAppId = "00000003-0000-0ff1-ce00-000000000000";

	private const string AuthorizationDeniedMessage = "Authorization has been denied for this request.";

	internal static bool IsAuthorized(IPrincipal principal, string expectedRealm)
	{
		string authenticatedRealm = principal.GetAuthenticatedRealm();
		string applicationId = principal.GetApplicationId();
		if (!string.IsNullOrEmpty(authenticatedRealm) && !string.IsNullOrEmpty(applicationId) && string.Equals(applicationId, "00000003-0000-0ff1-ce00-000000000000", StringComparison.OrdinalIgnoreCase) && string.Equals(expectedRealm, authenticatedRealm, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private bool IsAuthorized(HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		try
		{
			AuthenticationHeaderValue authorization = actionContext.Request.Headers.Authorization;
			IPrincipal principal = actionContext.Request.Properties["ActorPrincipal"] as IPrincipal;
			if (authorization != null && principal != null && authorization.Scheme == "Bearer" && !string.IsNullOrWhiteSpace(authorization.Parameter))
			{
				string text = ChameleonTools.ExtractRealm(actionContext.Request.RequestUri);
				bool flag = IsAuthorized(principal, text);
				if (!flag)
				{
					ULS.SendTraceTag(35780124u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SPAppOnlyAuthorizationAttribute: Unauthorized request. Realm to be authorized: {0}", text);
				}
				return flag;
			}
			return false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25236033u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SPAppOnlyAuthorizationAttribute: Failed to validate realms or application ID. Exception: {0}", ex);
		}
		return false;
	}

	public async Task<HttpResponseMessage> ExecuteAuthorizationFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
	{
		Verify.NotNull<HttpActionContext>(actionContext, "actionContext");
		Verify.NotNull<Func<Task<HttpResponseMessage>>>(continuation, "continuation");
		if (!IsAuthorized(actionContext, cancellationToken))
		{
			actionContext.Response = HttpRequestMessageExtensions.CreateErrorResponse(actionContext.ControllerContext.Request, HttpStatusCode.Unauthorized, "Authorization has been denied for this request.");
			return actionContext.Response;
		}
		return await continuation();
	}
}
