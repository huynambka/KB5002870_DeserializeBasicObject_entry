using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.IdentityModel.Tokens;
using System.Net;
using System.Text;
using Microsoft.IdentityModel.S2S.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAzureAccessControlDelegationServiceClient
{
	private const string ErrorKey = "error";

	private const string ErrorDescriptionKey = "error_description";

	private SPServiceContext m_ServiceContext;

	private Uri m_BaseManagementServiceUri;

	private Uri m_BaseTokenIssuanceServiceUri;

	private bool m_BaseServiceUrisInitialized;

	private static Guid KeepAliveSwitch = new Guid("225fbe2b-81dc-45ff-bddc-19c2b76a3fde");

	private Uri DelegationManagementBaseUri
	{
		get
		{
			InitializeBaseServiceUrls();
			return m_BaseManagementServiceUri;
		}
	}

	private Uri DelegationTokenIssuanceBaseUri
	{
		get
		{
			InitializeBaseServiceUrls();
			return m_BaseTokenIssuanceServiceUri;
		}
	}

	private SPAzureAccessControlDelegationServiceClient(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		m_ServiceContext = serviceContext;
	}

	public static SPAzureAccessControlDelegationServiceClient GetClient(SPServiceContext serviceContext)
	{
		return new SPAzureAccessControlDelegationServiceClient(serviceContext);
	}

	public SPAzureAccessControlDelegationServiceResponse ExecuteOperation(string operationName, NameValueCollection inputParameters)
	{
		if (string.IsNullOrEmpty(operationName))
		{
			throw new ArgumentNullException("operationName");
		}
		if (inputParameters == null)
		{
			throw new ArgumentNullException("inputParameters");
		}
		SPAzureAccessControlDelegationServiceResponse result = null;
		try
		{
			Uri uri = BuildTargetUri(operationName);
			string authenticatorToken = GetAuthenticatorToken(uri);
			string value = OAuth2ProtectedResourceUtility.WriteAuthorizationHeader(authenticatorToken);
			using WebClient webClient = new WebClient();
			if (!SPKillSwitch.IsActivated(KeepAliveSwitch, "08/19/2016", "KeepAlive"))
			{
				ServicePoint servicePoint = ServicePointManager.FindServicePoint(uri);
				if (servicePoint != null)
				{
					ULS.SendTraceTag(19953353u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Configuring keep alive. Endpoint: '{0}'. Time: '{1}'. Interval: '{2}'.", uri.ToString(), 15000, 20000);
					servicePoint.SetTcpKeepAlive(enabled: true, 15000, 20000);
				}
			}
			webClient.Headers.Add(HttpRequestHeader.Authorization, value);
			Guid guid = ULS.CorrelationGetVisibleID();
			webClient.Headers.Add("client-request-id", guid.ToString());
			byte[] bytes = null;
			using (new SPOutboundCallScope("SPAzureAccessControlDelegationServiceClient_ExecuteOperation"))
			{
				using (new SPMonitoredScope("ExecuteDelegationServiceOperation: " + operationName))
				{
					bytes = webClient.UploadValues(uri.ToString(), inputParameters);
				}
			}
			string rawResponse = Encoding.UTF8.GetString(bytes);
			try
			{
				string text = webClient.ResponseHeaders["request-id"];
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(1888645u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Medium, "Azure Access Control request ID for operation '{0}' is '{1}'.", operationName, text);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1888646u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.High, "Azure Access Control request ID could not be parsed.  Exception details: {0}", ex.ToString());
			}
			result = new SPAzureAccessControlDelegationServiceResponse(SPAzureAccessControlDelegationServiceResponseCode.OK, rawResponse);
		}
		catch (WebException ex2)
		{
			HttpWebResponse httpWebResponse = ex2.Response as HttpWebResponse;
			try
			{
				if (httpWebResponse != null)
				{
					string responseHeader = httpWebResponse.GetResponseHeader("request-id");
					if (!string.IsNullOrEmpty(responseHeader))
					{
						ULS.SendTraceTag(1888647u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Medium, "Azure Access Control request ID for operation '{0}' is '{1}'.", operationName, responseHeader);
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1888648u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.High, "Azure Access Control request ID could not be parsed.  Exception details: {0}", ex3.ToString());
			}
			if (httpWebResponse == null || HttpStatusCode.BadRequest != httpWebResponse.StatusCode)
			{
				ULS.SendTraceTag(1446174u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "An error occurred during a call to the delegation service.  Exception details: {0}", ex2.ToString());
				throw;
			}
			Stream responseStream = httpWebResponse.GetResponseStream();
			using StreamReader streamReader = new StreamReader(responseStream);
			string rawResponse2 = streamReader.ReadToEnd();
			result = new SPAzureAccessControlDelegationServiceResponse(SPAzureAccessControlDelegationServiceResponseCode.Error, rawResponse2);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(1446175u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "An error occurred during a call to the delegation service.  Exception details: {0}", ex4.ToString());
			throw;
		}
		return result;
	}

	private string GetAuthenticatorToken(Uri requestUri)
	{
		if (null == requestUri)
		{
			throw new ArgumentNullException("requestUri");
		}
		SecurityToken authenticatorToken = SPOAuth2SecurityTokenManager.GetAuthenticatorToken(m_ServiceContext, requestUri);
		if (!(authenticatorToken is GenericXmlSecurityToken genericXmlSecurityToken))
		{
			throw new NotSupportedException();
		}
		byte[] bytes = Convert.FromBase64String(genericXmlSecurityToken.TokenXml.InnerText);
		return Encoding.UTF8.GetString(bytes);
	}

	private Uri BuildTargetUri(string operationName)
	{
		if (string.IsNullOrEmpty(operationName))
		{
			throw new ArgumentNullException("operationName");
		}
		Uri uri = null;
		switch (operationName)
		{
		case "RequestAccessToken":
			uri = DelegationTokenIssuanceBaseUri;
			break;
		case "CreateOrUpdateDelegation":
		case "ReadDelegation":
		case "DeleteDelegation":
			uri = DelegationManagementBaseUri;
			break;
		default:
			throw new ArgumentOutOfRangeException("operationName");
		}
		UriBuilder uriBuilder = new UriBuilder(uri);
		uriBuilder.Path = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { uriBuilder.Path, operationName });
		return uriBuilder.Uri;
	}

	private void InitializeBaseServiceUrls()
	{
		if (!m_BaseServiceUrisInitialized)
		{
			SPSecurityTokenServiceConnectionInformation sPSecurityTokenServiceConnectionInformation = SPSecurityTokenServiceDiscoveryManager.DiscoverApplicationSecurityTokenService(m_ServiceContext);
			m_BaseManagementServiceUri = sPSecurityTokenServiceConnectionInformation.DelegationManagementServiceEndpointUri;
			m_BaseTokenIssuanceServiceUri = sPSecurityTokenServiceConnectionInformation.DelegationTokenIssuanceEndpointUri;
			m_BaseServiceUrisInitialized = true;
		}
	}

	internal void HandleUnexpectedError(SPAzureAccessControlDelegationServiceResponse delegationServiceResponse)
	{
		if (delegationServiceResponse == null)
		{
			throw new ArgumentNullException("delegationServiceResponse");
		}
		if (SPAzureAccessControlDelegationServiceResponseCode.Error != delegationServiceResponse.ResponseCode)
		{
			return;
		}
		Dictionary<string, object> dictionary = delegationServiceResponse.DecodeResponse<Dictionary<string, object>>();
		if (dictionary != null)
		{
			if (dictionary.ContainsKey("error"))
			{
				string text = dictionary["error"] as string;
				string text2 = null;
				if (dictionary.ContainsKey("error_description"))
				{
					text2 = dictionary["error_description"] as string;
				}
				string message = SPResource.GetString("AzureAccessControlDelegationServiceUnexpectedError", text, text2);
				throw new InvalidOperationException(message);
			}
		}
		else
		{
			ULS.SendTraceTag(1446176u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "An unexpected response was received from the delegation service.  Response: '{0}'", delegationServiceResponse.RawResponse);
		}
	}
}
