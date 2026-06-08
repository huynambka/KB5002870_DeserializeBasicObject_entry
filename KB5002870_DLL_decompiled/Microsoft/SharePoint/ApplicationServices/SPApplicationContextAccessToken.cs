using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationServices;

internal sealed class SPApplicationContextAccessToken
{
	internal string AccessTokenValue { get; private set; }

	internal DateTime ValidTo { get; private set; }

	internal string DiagnosticString
	{
		get
		{
			string text = AccessTokenValue;
			if (!string.IsNullOrEmpty(text))
			{
				int num = text.LastIndexOf('.') + 1;
				if (-1 == num)
				{
					num = text.Length;
				}
				text = text.Substring(0, num);
			}
			return string.Format(CultureInfo.InvariantCulture, "[AccessTokenValue: {0}]", new object[1] { text });
		}
	}

	public SPApplicationContextAccessToken(string accessTokenValue)
	{
		if (string.IsNullOrWhiteSpace(accessTokenValue))
		{
			throw new ArgumentNullException("accessTokenValue");
		}
		AccessTokenValue = accessTokenValue;
		ValidTo = DateTime.MinValue;
	}

	public SPApplicationContextAccessToken(string accessTokenValue, DateTime validTo)
		: this(accessTokenValue)
	{
		ValidTo = validTo;
	}

	internal static SPApplicationContextAccessToken IssueApplicationContextAccessToken(SPServiceContext serviceContext, SPApplicationContextAccessTokenCreationParameters creationParameters)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (creationParameters == null)
		{
			throw new ArgumentNullException("creationParameters");
		}
		SPAzureAccessControlDelegationServiceClient client = SPAzureAccessControlDelegationServiceClient.GetClient(serviceContext);
		NameValueCollection creationClaims = creationParameters.CreationClaims;
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2397657u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPApplicationContextAccessToken.IssueApplicationContextAccessToken: Sending a request to issue an application context access token with the following parameters: {0}.", creationParameters.DiagnosticString);
		}
		SPAzureAccessControlDelegationServiceResponse delegationServiceResponse = null;
		using (new SPMonitoredScope("Getting Application Context Access Token", SPMonitoredScopeThreshold.Local.MarketplaceOutgoingThreshold))
		{
			try
			{
				delegationServiceResponse = client.ExecuteOperation("RequestAccessToken", creationClaims);
			}
			catch (WebException)
			{
				if (!ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(3551945u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPApplicationContextAccessToken.IssueApplicationContextAccessToken: Request failed to issue an application context access token with the following parameters: {0}.", creationParameters.DiagnosticString);
				}
				ULS.SendMappedEventTag(3551946u, ULSEvent.eventWSS_ContextTokenRequestFailed, "SPApplicationContextAccessToken.IssueApplicationContextAccessToken: Failed to send request. CorrelationId:", ULS.CorrelationGetVisibleID().ToString());
				throw;
			}
		}
		SPAzureAccessControlRequestAccessTokenResponse responseOrThrow = GetResponseOrThrow<SPAzureAccessControlRequestAccessTokenResponse>(client, delegationServiceResponse);
		if (string.IsNullOrEmpty(responseOrThrow.Access_Token))
		{
			ULS.SendTraceTag(2397658u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPApplicationContextAccessToken.IssueApplicationContextAccessToken: Access token returned from ACS is null.");
			throw new SPException("Empty Access Token");
		}
		SPApplicationContextAccessToken sPApplicationContextAccessToken = new SPApplicationContextAccessToken(responseOrThrow.Access_Token);
		ULS.SendTraceTag(2397659u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPApplicationContextAccessToken.IssueApplicationContextAccessToken: Token: {0}.", sPApplicationContextAccessToken.DiagnosticString);
		return sPApplicationContextAccessToken;
	}

	private static T GetResponseOrThrow<T>(SPAzureAccessControlDelegationServiceClient delegationServiceClient, SPAzureAccessControlDelegationServiceResponse delegationServiceResponse) where T : class
	{
		if (delegationServiceClient == null)
		{
			throw new ArgumentNullException("delegationServiceClient");
		}
		if (delegationServiceResponse == null)
		{
			ULS.SendTraceTag(2397660u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationContextAccessToken.GetResponseOrThrow: Got null delegation service response.");
			throw new InvalidOperationException("Delegation Service returned a null response.");
		}
		if (SPAzureAccessControlDelegationServiceResponseCode.Error == delegationServiceResponse.ResponseCode)
		{
			SPAzureAccessControlDelegationServiceError sPAzureAccessControlDelegationServiceError = delegationServiceResponse.DecodeResponse<SPAzureAccessControlDelegationServiceError>();
			if (string.Equals("consent_required", sPAzureAccessControlDelegationServiceError.Error))
			{
				ULS.SendMappedEventTag(2397661u, ULSEvent.eventWSS_ContextTokenRequestFailed, "SPApplicationContextAccessToken.GetResponseOrThrow: Getting an IFrame token doesn't require Consent. Protocol violation!. CorrelationId:", ULS.CorrelationGetVisibleID().ToString());
				throw new SPException(SPResource.GetString("AzureAccessControlDelegationCreationRequiresConsent"));
			}
			ULS.SendMappedEventTag(2397662u, ULSEvent.eventWSS_ContextTokenRequestFailed, "SPApplicationContextAccessToken.GetResponseOrThrow: Failed to get token. CorrelationId:", ULS.CorrelationGetVisibleID().ToString());
			delegationServiceClient.HandleUnexpectedError(delegationServiceResponse);
		}
		return delegationServiceResponse.DecodeResponse<T>();
	}
}
