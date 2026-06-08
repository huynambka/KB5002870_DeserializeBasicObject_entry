using System;
using System.Globalization;
using System.IO;
using System.Net;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

internal static class OutlookRestHelper
{
	private const string ClientRequestIdHeader = "client-request-id";

	private const string ProductionEndpoint = "https://outlook.office.com";

	private const string HttpPutMethod = "PUT";

	private const string OutlookRestNamespace = "v2.0";

	private const string SetGroupPhotoOperationFormat = "groups('{0}@{1}')/photo/$value";

	private const string GroupReadWriteAllScope = "Group.ReadWrite.All";

	private const string SkipClientAccessRulesScope = "Privilege.SkipClientAccessRules";

	private static readonly Guid KillSwitchSkipClientAccessRules = new Guid("411BD5E2-78A6-42AF-8084-1F2BB6555AB9");

	public static void SetGroupPhoto(Guid groupID, Guid siteSubscriptionID, SPUserToken currentUserToken, string mimeType, byte[] image)
	{
		string text = "Group.ReadWrite.All";
		if (!SPKillSwitch.IsActivated(KillSwitchSkipClientAccessRules, "01/31/2018", "Skip Client Access Rules Switch"))
		{
			text = text + ' ' + "Privilege.SkipClientAccessRules";
		}
		Uri endpointUri = GetEndpointUri("v2.0", string.Format(CultureInfo.InvariantCulture, "groups('{0}@{1}')/photo/$value", new object[2] { groupID, siteSubscriptionID }));
		ICredentials sPCredentialForUser = GetSPCredentialForUser(currentUserToken, text);
		WebRequest request = CreateWebRequest(endpointUri, "PUT", mimeType, sPCredentialForUser, image);
		HttpWebResponse httpWebResponse = CallOutlook(request);
		if (httpWebResponse == null)
		{
			string text2 = "OutlookRestHelper.SetGroupPhoto: Outlook service request failed, no HTTP response available";
			ULS.SendTraceTag(22147732u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text2);
			throw new InvalidOperationException(text2);
		}
		if (httpWebResponse.StatusCode != HttpStatusCode.OK)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, "OutlookRestHelper.SetGroupPhoto: Outlook service request responded with a HTTP failure code. StatusCode=[{0}], StatusDescription=[{1}], ResponseUri=[{2}]", new object[3] { httpWebResponse.StatusCode, httpWebResponse.StatusDescription, httpWebResponse.ResponseUri });
			ULS.SendTraceTag(22147733u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, text3);
			throw new InvalidOperationException(text3);
		}
		ULS.SendTraceTag(22147734u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "OutlookRestHelper.SetGroupPhoto: Outlook service request succeeded");
	}

	private static HttpWebResponse CallOutlook(WebRequest request)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("OutlookRestHelper: CallOutlook", 30000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPExecutionTimeCounter() });
		try
		{
			HttpWebResponse httpWebResponse = null;
			try
			{
				ULS.SendTraceTag(22147735u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "OutlookRestHelper.CallOutlook: Calling Outlook with URL=[{0}]", request.RequestUri);
				httpWebResponse = (HttpWebResponse)request.GetResponse();
				ULS.SendTraceTag(22147736u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "OutlookRestHelper.CallOutlook: Finished calling Outlook with URL=[{0}]", request.RequestUri);
			}
			catch (WebException ex)
			{
				ULS.SendTraceTag(22147737u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "OutlookRestHelper.CallOutlook: WebException while getting the web response. Exception=[{0}]", ex);
				httpWebResponse = ex.Response as HttpWebResponse;
				if (httpWebResponse == null)
				{
					ULS.SendTraceTag(22147738u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "OutlookRestHelper.CallOutlook: WebException while getting the web response and the HttpWebResponse is null", ex);
				}
				else
				{
					ULS.SendTraceTag(22147739u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "OutlookRestHelper.CallOutlook: WebException while getting the web response. StatusCode=[{0}], StatusDescription=[{1}], ResponseUri=[{2}]", httpWebResponse.StatusCode, httpWebResponse.StatusDescription, httpWebResponse.ResponseUri);
				}
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22147740u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "OutlookRestHelper.CallOutlook: Exception while getting the web response. Exception=[{0}]", ex2);
				throw;
			}
			finally
			{
				ULS.SendTraceTag(22147741u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "OutlookRestHelper.CallOutlook: Execution time was {0} ms.", GetExecutionTime(val));
			}
			return httpWebResponse;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static WebRequest CreateWebRequest(Uri endpointUri, string method, string contentType, ICredentials credentials, byte[] requestBody)
	{
		ULS.SendTraceTag(22147742u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "OutlookRestHelper.CreateWebRequestToOutlook: Creating WebRequest for Outlook endpoint");
		WebRequest webRequest = null;
		try
		{
			webRequest = WebRequest.Create(endpointUri);
			webRequest.Method = method;
			webRequest.Timeout = 180000;
			webRequest.ContentType = contentType;
			webRequest.Credentials = credentials;
			webRequest.PreAuthenticate = true;
			webRequest.Headers["client-request-id"] = ULS.CorrelationGetVisibleID().ToString();
			webRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			if (requestBody != null)
			{
				using Stream stream = webRequest.GetRequestStream();
				stream.Write(requestBody, 0, requestBody.Length);
				stream.Flush();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22147743u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Unexpected, "OutlookRestHelper.CreateWebRequest: Exception while creating WebRequest to Outlook endpoint: {0}", ex.ToString());
			throw;
		}
		ULS.SendTraceTag(22147744u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "OutlookRestHelper.CreateWebRequest: Created WebRequest with URL=[{0}], credentials=[{1}]", endpointUri, credentials.ToString());
		return webRequest;
	}

	private static string GetEndpointAbsoluteUrl()
	{
		return "https://outlook.office.com";
	}

	private static double GetExecutionTime(SPMonitoredScope scope)
	{
		double result = 0.0;
		try
		{
			SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
			if (monitor != null)
			{
				result = monitor.ElapsedTime.TotalMilliseconds;
			}
		}
		catch
		{
		}
		return result;
	}

	private static ICredentials GetSPCredentialForUser(SPUserToken userToken, string scopes)
	{
		ULS.SendTraceTag(22147745u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "OutlookRestHelper.GetCredentialForUser: Generating the token for the auth to Outlook endpoint");
		ICredentials credentials = null;
		try
		{
			string text = null;
			_ = SPServiceContext.Current;
			SPIdentityContext val = SPIdentityContext.Create(userToken);
			return (ICredentials)SPOAuth2BearerCredentials.CreateESTSCredential(val, scopes, text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22147746u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Unexpected, "OutlookRestHelper.GetSPCredentialForUser: Exception while getting OAuth token for user, details: {0}", ex.ToString());
			throw;
		}
	}

	private static Uri GetEndpointUri(string ns, string operation)
	{
		string endpointAbsoluteUrl = GetEndpointAbsoluteUrl();
		string uriString = endpointAbsoluteUrl + "/api/" + ns + "/" + operation;
		return new Uri(uriString);
	}
}
