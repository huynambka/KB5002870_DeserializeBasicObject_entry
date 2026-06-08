using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001001 RID: 4097
	internal sealed class SPApplicationContextAccessToken
	{
		// Token: 0x0600A64A RID: 42570 RVA: 0x0043901C File Offset: 0x0043721C
		public SPApplicationContextAccessToken(string accessTokenValue)
		{
			if (string.IsNullOrWhiteSpace(accessTokenValue))
			{
				throw new ArgumentNullException("accessTokenValue");
			}
			this.AccessTokenValue = accessTokenValue;
			this.ValidTo = DateTime.MinValue;
		}

		// Token: 0x0600A64B RID: 42571 RVA: 0x00439049 File Offset: 0x00437249
		public SPApplicationContextAccessToken(string accessTokenValue, DateTime validTo)
			: this(accessTokenValue)
		{
			this.ValidTo = validTo;
		}

		// Token: 0x17003285 RID: 12933
		// (get) Token: 0x0600A64C RID: 42572 RVA: 0x00439059 File Offset: 0x00437259
		// (set) Token: 0x0600A64D RID: 42573 RVA: 0x00439061 File Offset: 0x00437261
		internal string AccessTokenValue { get; private set; }

		// Token: 0x17003286 RID: 12934
		// (get) Token: 0x0600A64E RID: 42574 RVA: 0x0043906A File Offset: 0x0043726A
		// (set) Token: 0x0600A64F RID: 42575 RVA: 0x00439072 File Offset: 0x00437272
		internal DateTime ValidTo { get; private set; }

		// Token: 0x17003287 RID: 12935
		// (get) Token: 0x0600A650 RID: 42576 RVA: 0x0043907C File Offset: 0x0043727C
		internal string DiagnosticString
		{
			get
			{
				string text = this.AccessTokenValue;
				if (!string.IsNullOrEmpty(text))
				{
					int num = text.LastIndexOf('.') + 1;
					if (-1 == num)
					{
						num = text.Length;
					}
					text = text.Substring(0, num);
				}
				return string.Format(CultureInfo.InvariantCulture, "[AccessTokenValue: {0}]", new object[] { text });
			}
		}

		// Token: 0x0600A651 RID: 42577 RVA: 0x004390D4 File Offset: 0x004372D4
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
				ULS.SendTraceTag(2397657U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPApplicationContextAccessToken.IssueApplicationContextAccessToken: Sending a request to issue an application context access token with the following parameters: {0}.", new object[] { creationParameters.DiagnosticString });
			}
			SPAzureAccessControlDelegationServiceResponse spazureAccessControlDelegationServiceResponse = null;
			using (new SPMonitoredScope("Getting Application Context Access Token", SPMonitoredScopeThreshold.Local.MarketplaceOutgoingThreshold, new ISPScopedPerformanceMonitor[0]))
			{
				try
				{
					spazureAccessControlDelegationServiceResponse = client.ExecuteOperation("RequestAccessToken", creationClaims);
				}
				catch (WebException)
				{
					if (!ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(3551945U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPApplicationContextAccessToken.IssueApplicationContextAccessToken: Request failed to issue an application context access token with the following parameters: {0}.", new object[] { creationParameters.DiagnosticString });
					}
					ULS.SendMappedEventTag(3551946U, ULSEvent.eventWSS_ContextTokenRequestFailed, new object[]
					{
						"SPApplicationContextAccessToken.IssueApplicationContextAccessToken: Failed to send request. CorrelationId:",
						ULS.CorrelationGetVisibleID().ToString()
					});
					throw;
				}
			}
			SPAzureAccessControlRequestAccessTokenResponse responseOrThrow = SPApplicationContextAccessToken.GetResponseOrThrow<SPAzureAccessControlRequestAccessTokenResponse>(client, spazureAccessControlDelegationServiceResponse);
			if (string.IsNullOrEmpty(responseOrThrow.Access_Token))
			{
				ULS.SendTraceTag(2397658U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPApplicationContextAccessToken.IssueApplicationContextAccessToken: Access token returned from ACS is null.");
				throw new SPException("Empty Access Token");
			}
			SPApplicationContextAccessToken spapplicationContextAccessToken = new SPApplicationContextAccessToken(responseOrThrow.Access_Token);
			ULS.SendTraceTag(2397659U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPApplicationContextAccessToken.IssueApplicationContextAccessToken: Token: {0}.", new object[] { spapplicationContextAccessToken.DiagnosticString });
			return spapplicationContextAccessToken;
		}

		// Token: 0x0600A652 RID: 42578 RVA: 0x00439288 File Offset: 0x00437488
		private static T GetResponseOrThrow<T>(SPAzureAccessControlDelegationServiceClient delegationServiceClient, SPAzureAccessControlDelegationServiceResponse delegationServiceResponse) where T : class
		{
			if (delegationServiceClient == null)
			{
				throw new ArgumentNullException("delegationServiceClient");
			}
			if (delegationServiceResponse == null)
			{
				ULS.SendTraceTag(2397660U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationContextAccessToken.GetResponseOrThrow: Got null delegation service response.");
				throw new InvalidOperationException("Delegation Service returned a null response.");
			}
			if (SPAzureAccessControlDelegationServiceResponseCode.Error == delegationServiceResponse.ResponseCode)
			{
				SPAzureAccessControlDelegationServiceError spazureAccessControlDelegationServiceError = delegationServiceResponse.DecodeResponse<SPAzureAccessControlDelegationServiceError>();
				if (string.Equals("consent_required", spazureAccessControlDelegationServiceError.Error))
				{
					ULS.SendMappedEventTag(2397661U, ULSEvent.eventWSS_ContextTokenRequestFailed, new object[]
					{
						"SPApplicationContextAccessToken.GetResponseOrThrow: Getting an IFrame token doesn't require Consent. Protocol violation!. CorrelationId:",
						ULS.CorrelationGetVisibleID().ToString()
					});
					throw new SPException(SPResource.GetString("AzureAccessControlDelegationCreationRequiresConsent", new object[0]));
				}
				ULS.SendMappedEventTag(2397662U, ULSEvent.eventWSS_ContextTokenRequestFailed, new object[]
				{
					"SPApplicationContextAccessToken.GetResponseOrThrow: Failed to get token. CorrelationId:",
					ULS.CorrelationGetVisibleID().ToString()
				});
				delegationServiceClient.HandleUnexpectedError(delegationServiceResponse);
			}
			return delegationServiceResponse.DecodeResponse<T>();
		}
	}
}
