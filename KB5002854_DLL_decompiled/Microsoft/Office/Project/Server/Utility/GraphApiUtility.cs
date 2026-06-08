using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Utility;

public static class GraphApiUtility
{
	private const string graphUriUserFormat = "https://{0}/{1}/users/{2}?api-version=1.2-preview";

	private const string graphApiEndpointProd = "graph.windows.net";

	private const string graphApiEndpointEDog = "graph.ppe.windows.net";

	public static bool DoesUserHaveProjectClientSubscription()
	{
		List<Guid> list = new List<Guid>();
		list.Add(new Guid("fafd7243-e5c1-4a3a-9e40-495efcb1d3c3"));
		list.Add(new Guid("4a0f4bc7-90d5-4fb6-9c0e-7db11a277e31"));
		list.Add(new Guid("7961d61b-3818-461a-ac8c-257eeb8d035b"));
		list.Add(new Guid("45c6831b-ad74-4c7f-bd03-7c2b3fa39067"));
		List<Guid> list2 = list;
		try
		{
			AADUser userInfo = GetUserInfo();
			if (userInfo == null)
			{
				ULS.SendTraceTag(4544645u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "DoesUserHaveProjectClientSubscription: GetUserInfo returned null. so false is being returned");
				return false;
			}
			foreach (assignedPlan assignedPlan in userInfo.assignedPlans)
			{
				if (list2.Contains(assignedPlan.servicePlanId))
				{
					if (assignedPlan.capabilityStatus == "Enabled")
					{
						ULS.SendTraceTag(4494942u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "DoesUserHaveProjectClientSubscription: PROJECT_CLIENT_SUBSCRIPTION enabled for user");
						return true;
					}
					ULS.SendTraceTag(4494943u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "DoesUserHaveProjectClientSubscription: PROJECT_CLIENT_SUBSCRIPTION disabled for user");
					return false;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4494944u, ULSCat.msoulscat_PS_ProjectWebAccess, ex, "DoesUserHaveProjectClientSubscription hit an exception. msg = [{0}] stackTrace=[{1}] type=[{2}]", ex.Message, ex.StackTrace, ex.GetType());
			return false;
		}
		ULS.SendTraceTag(4544646u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "DoesUserHaveProjectClientSubscription: No matching plan was found for the user, so false is being returned");
		return false;
	}

	private static AADUser GetUserInfo()
	{
		string authenticationRealmForContext = GetAuthenticationRealmForContext(SPServiceContext.Current);
		if (authenticationRealmForContext == null)
		{
			ULS.SendTraceTag(4494945u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "GetUserInfo: No tenantobjectid returned, likely on prem. Returning null.");
			return null;
		}
		string graphApiGetUserInfoEndpointUrl = GetGraphApiGetUserInfoEndpointUrl(authenticationRealmForContext);
		if (string.IsNullOrEmpty(graphApiGetUserInfoEndpointUrl))
		{
			ULS.SendTraceTag(4544647u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "GetUserInfo: GetGraphApiGetUserInfoEndpointUrl returned null. Returning null.");
			return null;
		}
		try
		{
			using WebResponse webResponse = CallGraphApiMethod(graphApiGetUserInfoEndpointUrl, "GET", null);
			if (((HttpWebResponse)webResponse).StatusCode != HttpStatusCode.OK)
			{
				ULS.SendTraceTag(6051282u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Call to Graph APIs returned with HTTP Status code other than OK. HttpStatusCode: [{0}]", ((HttpWebResponse)webResponse).StatusCode);
				return null;
			}
			using Stream stream = webResponse.GetResponseStream();
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(AADUser));
			return (AADUser)dataContractJsonSerializer.ReadObject(stream);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4494947u, ULSCat.msoulscat_PS_ProjectWebAccess, ex, "Call to Graph APIs failed with an exception. msg = [{0}] stackTrace=[{1}] type=[{2}]", ex.Message, ex.StackTrace, ex.GetType());
			throw;
		}
	}

	private static string GetGraphApiGetUserInfoEndpointUrl(string tenantObjectId)
	{
		if (SPContext.Current == null)
		{
			ULS.SendTraceTag(4494976u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "GetGraphApiGetUserInfoEndpointUrl: SPContext.Current is null. Returning null.");
			return null;
		}
		string text = ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(4544648u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "GetGraphApiGetUserInfoEndpointUrl: loginname is null or empty for current user. Returning null.");
			return null;
		}
		if (SPClaimProviderManager.IsEncodedClaim(text))
		{
			SPClaim val = SPClaimProviderManager.Local.DecodeClaim(text);
			if (val != null)
			{
				text = val.Value;
			}
		}
		string graphApiEndpoint = GetGraphApiEndpoint();
		if (string.IsNullOrEmpty(graphApiEndpoint))
		{
			ULS.SendTraceTag(4736330u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "GetGraphApiGetUserInfoEndpointUrl: graphApiEndpoint is null or empty. Returning null.");
			return null;
		}
		return $"https://{graphApiEndpoint}/{tenantObjectId}/users/{text}?api-version=1.2-preview";
	}

	private static string GetGraphApiEndpoint()
	{
		string url = SPContext.Current.Site.Url;
		if (url.Contains("spoppe.com"))
		{
			ULS.SendTraceTag(4736331u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "GetGraphApiEndpoint: Site ends with spoppe.com so returning Edog endpoint");
			return "graph.ppe.windows.net";
		}
		if (url.Contains("sharepoint.com"))
		{
			ULS.SendTraceTag(4736332u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "GetGraphApiEndpoint: Site ends with sharepoint.com so returning Prod endpoint");
			return "graph.windows.net";
		}
		ULS.SendTraceTag(4736333u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "GetGraphApiEndpoint: Site is not in Edog or Prod, not supported environment for GraphApi. Returning null.");
		return null;
	}

	private static string GetAuthenticationRealmForContext(SPServiceContext serviceContext)
	{
		if (serviceContext == (SPServiceContext)null)
		{
			ULS.SendTraceTag(4494980u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "GetAuthenticationRealmForContext: Passed in serviceContext was null. Returning null.");
			return null;
		}
		string text = null;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
		if (settings == null)
		{
			ULS.SendTraceTag(4494981u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Unexpected, "GetAuthenticationRealmForContext: siteSubscriptionSettings was null, throwing InvalidOperationException");
			throw new InvalidOperationException("GetAuthenticationRealmForContext: siteSubscriptionSettings was null for passed in SPServiceContext.");
		}
		settings.TryGetAdminProperty("MS.SP.AuthRealm", ref text);
		if (string.IsNullOrEmpty(text) && SPSiteSubscriptionIdentifier.op_Implicit(serviceContext.SiteSubscriptionId) != Guid.Empty)
		{
			text = ((object)serviceContext.SiteSubscriptionId).ToString();
		}
		return text;
	}

	private static WebResponse CallGraphApiMethod(string graphApiUrl, string requestMethod, string jsonBody)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		CodeToRunElevated val = null;
		HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreateForMSFTHost(new Uri(graphApiUrl), SPContext.Current, (Type)null, "unknown");
		httpWebRequest.Method = requestMethod;
		SPOAuth2BearerCredentials tenantCredentials = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					tenantCredentials = SPOAuth2BearerCredentials.Create();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			httpWebRequest.Credentials = (ICredentials)tenantCredentials;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4494996u, ULSCat.msoulscat_PS_ProjectWebAccess, ex, "CallGraphApiMethod: get User info call to generate tenant S2S token failed. Exception: msg=[{0}] stackTrace=[{1}] type=[{2}]", ex.Message, ex.StackTrace, ex.GetType());
			throw;
		}
		if (!string.IsNullOrEmpty(jsonBody))
		{
			using StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			httpWebRequest.ContentType = "application/json";
			streamWriter.WriteLine(jsonBody);
			streamWriter.Close();
		}
		try
		{
			return httpWebRequest.GetResponse();
		}
		catch (WebException ex2)
		{
			if (ex2.Status == WebExceptionStatus.ProtocolError)
			{
				ULS.SendTraceTag(6051283u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, "Call to Graph APIs failed. HttpStatusCode: [{0}], HttpStatusDescription: [{1}], GraphApiEndpoint: [{2}], Exception: msg=[{3}] stackTrace=[{4}] type=[{5}]", ((HttpWebResponse)ex2.Response).StatusCode, ((HttpWebResponse)ex2.Response).StatusDescription, graphApiUrl, ex2.Message, ex2.StackTrace, ex2.GetType());
				return ex2.Response;
			}
			ULS.SendTraceTag(6051284u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, "Call to Graph APIs failed. GraphApiEndpoint: [{0}], Exception: msg=[{1}] stackTrace=[{2}] type=[{3}]", graphApiUrl, ex2.Message, ex2.StackTrace, ex2.GetType());
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(4494998u, ULSCat.msoulscat_PS_ProjectWebAccess, ex3, "Call to Graph APIs failed. GraphApiEndpoint: [{0}], Exception: msg=[{1}] stackTrace=[{2}] type=[{3}]", graphApiUrl, ex3.Message, ex3.StackTrace, ex3.GetType());
			throw;
		}
	}
}
