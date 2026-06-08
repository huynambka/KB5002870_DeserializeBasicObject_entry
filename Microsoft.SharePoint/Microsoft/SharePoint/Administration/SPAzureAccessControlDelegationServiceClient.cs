using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.IO;
using System.Net;
using System.Text;
using Microsoft.IdentityModel.S2S.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200037E RID: 894
	internal sealed class SPAzureAccessControlDelegationServiceClient
	{
		// Token: 0x06002A80 RID: 10880 RVA: 0x001ECC86 File Offset: 0x001EAE86
		private SPAzureAccessControlDelegationServiceClient(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.m_ServiceContext = serviceContext;
		}

		// Token: 0x06002A81 RID: 10881 RVA: 0x001ECCA9 File Offset: 0x001EAEA9
		public static SPAzureAccessControlDelegationServiceClient GetClient(SPServiceContext serviceContext)
		{
			return new SPAzureAccessControlDelegationServiceClient(serviceContext);
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x001ECCB4 File Offset: 0x001EAEB4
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
			SPAzureAccessControlDelegationServiceResponse spazureAccessControlDelegationServiceResponse = null;
			try
			{
				Uri uri = this.BuildTargetUri(operationName);
				string authenticatorToken = this.GetAuthenticatorToken(uri);
				string text = OAuth2ProtectedResourceUtility.WriteAuthorizationHeader(authenticatorToken);
				using (WebClient webClient = new WebClient())
				{
					if (!SPKillSwitch.IsActivated(SPAzureAccessControlDelegationServiceClient.KeepAliveSwitch, "08/19/2016", "KeepAlive"))
					{
						ServicePoint servicePoint = ServicePointManager.FindServicePoint(uri);
						if (servicePoint != null)
						{
							ULS.SendTraceTag(19953353U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Configuring keep alive. Endpoint: '{0}'. Time: '{1}'. Interval: '{2}'.", new object[]
							{
								uri.ToString(),
								15000,
								20000
							});
							servicePoint.SetTcpKeepAlive(true, 15000, 20000);
						}
					}
					webClient.Headers.Add(HttpRequestHeader.Authorization, text);
					Guid guid = ULS.CorrelationGetVisibleID();
					webClient.Headers.Add("client-request-id", guid.ToString());
					byte[] array = null;
					using (new SPOutboundCallScope("SPAzureAccessControlDelegationServiceClient_ExecuteOperation"))
					{
						using (new SPMonitoredScope("ExecuteDelegationServiceOperation: " + operationName))
						{
							array = webClient.UploadValues(uri.ToString(), inputParameters);
						}
					}
					string @string = Encoding.UTF8.GetString(array);
					try
					{
						string text2 = webClient.ResponseHeaders["request-id"];
						if (!string.IsNullOrEmpty(text2))
						{
							ULS.SendTraceTag(1888645U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Medium, "Azure Access Control request ID for operation '{0}' is '{1}'.", new object[] { operationName, text2 });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1888646U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.High, "Azure Access Control request ID could not be parsed.  Exception details: {0}", new object[] { ex.ToString() });
					}
					spazureAccessControlDelegationServiceResponse = new SPAzureAccessControlDelegationServiceResponse(SPAzureAccessControlDelegationServiceResponseCode.OK, @string);
				}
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
							ULS.SendTraceTag(1888647U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Medium, "Azure Access Control request ID for operation '{0}' is '{1}'.", new object[] { operationName, responseHeader });
						}
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1888648U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.High, "Azure Access Control request ID could not be parsed.  Exception details: {0}", new object[] { ex3.ToString() });
				}
				if (httpWebResponse != null && HttpStatusCode.BadRequest == httpWebResponse.StatusCode)
				{
					Stream responseStream = httpWebResponse.GetResponseStream();
					using (StreamReader streamReader = new StreamReader(responseStream))
					{
						string text3 = streamReader.ReadToEnd();
						spazureAccessControlDelegationServiceResponse = new SPAzureAccessControlDelegationServiceResponse(SPAzureAccessControlDelegationServiceResponseCode.Error, text3);
						goto IL_02D6;
					}
					goto IL_02A9;
					IL_02D6:
					return spazureAccessControlDelegationServiceResponse;
				}
				IL_02A9:
				ULS.SendTraceTag(1446174U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "An error occurred during a call to the delegation service.  Exception details: {0}", new object[] { ex2.ToString() });
				throw;
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(1446175U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "An error occurred during a call to the delegation service.  Exception details: {0}", new object[] { ex4.ToString() });
				throw;
			}
			return spazureAccessControlDelegationServiceResponse;
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x001ED090 File Offset: 0x001EB290
		private string GetAuthenticatorToken(Uri requestUri)
		{
			if (null == requestUri)
			{
				throw new ArgumentNullException("requestUri");
			}
			SecurityToken authenticatorToken = SPOAuth2SecurityTokenManager.GetAuthenticatorToken(this.m_ServiceContext, requestUri);
			GenericXmlSecurityToken genericXmlSecurityToken = authenticatorToken as GenericXmlSecurityToken;
			if (genericXmlSecurityToken == null)
			{
				throw new NotSupportedException();
			}
			byte[] array = Convert.FromBase64String(genericXmlSecurityToken.TokenXml.InnerText);
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x001ED0EC File Offset: 0x001EB2EC
		private Uri BuildTargetUri(string operationName)
		{
			if (string.IsNullOrEmpty(operationName))
			{
				throw new ArgumentNullException("operationName");
			}
			if (operationName != null)
			{
				Uri uri;
				if (!(operationName == "RequestAccessToken"))
				{
					if (!(operationName == "CreateOrUpdateDelegation") && !(operationName == "ReadDelegation") && !(operationName == "DeleteDelegation"))
					{
						goto IL_0062;
					}
					uri = this.DelegationManagementBaseUri;
				}
				else
				{
					uri = this.DelegationTokenIssuanceBaseUri;
				}
				UriBuilder uriBuilder = new UriBuilder(uri);
				uriBuilder.Path = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[] { uriBuilder.Path, operationName });
				return uriBuilder.Uri;
			}
			IL_0062:
			throw new ArgumentOutOfRangeException("operationName");
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06002A85 RID: 10885 RVA: 0x001ED19D File Offset: 0x001EB39D
		private Uri DelegationManagementBaseUri
		{
			get
			{
				this.InitializeBaseServiceUrls();
				return this.m_BaseManagementServiceUri;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06002A86 RID: 10886 RVA: 0x001ED1AB File Offset: 0x001EB3AB
		private Uri DelegationTokenIssuanceBaseUri
		{
			get
			{
				this.InitializeBaseServiceUrls();
				return this.m_BaseTokenIssuanceServiceUri;
			}
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x001ED1BC File Offset: 0x001EB3BC
		private void InitializeBaseServiceUrls()
		{
			if (!this.m_BaseServiceUrisInitialized)
			{
				SPSecurityTokenServiceConnectionInformation spsecurityTokenServiceConnectionInformation = SPSecurityTokenServiceDiscoveryManager.DiscoverApplicationSecurityTokenService(this.m_ServiceContext);
				this.m_BaseManagementServiceUri = spsecurityTokenServiceConnectionInformation.DelegationManagementServiceEndpointUri;
				this.m_BaseTokenIssuanceServiceUri = spsecurityTokenServiceConnectionInformation.DelegationTokenIssuanceEndpointUri;
				this.m_BaseServiceUrisInitialized = true;
			}
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x001ED1FC File Offset: 0x001EB3FC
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
					string @string = SPResource.GetString("AzureAccessControlDelegationServiceUnexpectedError", new object[] { text, text2 });
					throw new InvalidOperationException(@string);
				}
			}
			else
			{
				ULS.SendTraceTag(1446176U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "An unexpected response was received from the delegation service.  Response: '{0}'", new object[] { delegationServiceResponse.RawResponse });
			}
		}

		// Token: 0x04001F9C RID: 8092
		private const string ErrorKey = "error";

		// Token: 0x04001F9D RID: 8093
		private const string ErrorDescriptionKey = "error_description";

		// Token: 0x04001F9E RID: 8094
		private SPServiceContext m_ServiceContext;

		// Token: 0x04001F9F RID: 8095
		private Uri m_BaseManagementServiceUri;

		// Token: 0x04001FA0 RID: 8096
		private Uri m_BaseTokenIssuanceServiceUri;

		// Token: 0x04001FA1 RID: 8097
		private bool m_BaseServiceUrisInitialized;

		// Token: 0x04001FA2 RID: 8098
		private static Guid KeepAliveSwitch = new Guid("225fbe2b-81dc-45ff-bddc-19c2b76a3fde");
	}
}
