using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003783 RID: 14211
	internal class ODataHybridConnection : ODataConnection
	{
		// Token: 0x1700A784 RID: 42884
		// (get) Token: 0x06020EDA RID: 134874 RVA: 0x00B65F78 File Offset: 0x00B64178
		// (set) Token: 0x06020EDB RID: 134875 RVA: 0x00B65F80 File Offset: 0x00B64180
		public string ODataTestServerUrl { get; set; }

		// Token: 0x1700A785 RID: 42885
		// (get) Token: 0x06020EDC RID: 134876 RVA: 0x00B65F89 File Offset: 0x00B64189
		// (set) Token: 0x06020EDD RID: 134877 RVA: 0x00B65F91 File Offset: 0x00B64191
		public string ODataTestSsoApplicationId { get; set; }

		// Token: 0x06020EDE RID: 134878 RVA: 0x00B65F9C File Offset: 0x00B6419C
		private string GetFormDigest()
		{
			return string.Empty;
		}

		// Token: 0x06020EDF RID: 134879 RVA: 0x00B65FB0 File Offset: 0x00B641B0
		private ICredentials GetTestCredentials()
		{
			return null;
		}

		// Token: 0x06020EE0 RID: 134880 RVA: 0x00B65FC0 File Offset: 0x00B641C0
		public ODataHybridConnection(ILoadController loadController, ODataConnectionSettings settings, ILobSystem ls, ILobSystemInstance lsi, Uri metadataUri, string serviceVersion)
			: base(loadController, settings, ls, lsi, metadataUri, serviceVersion)
		{
		}

		// Token: 0x06020EE1 RID: 134881 RVA: 0x00B65FD1 File Offset: 0x00B641D1
		public ODataHybridConnection(ODataConnectionSettings settings, ILobSystemStruct ls, INamedPropertyDictionary lobSystemProperties, ILoadController loadController)
			: base(settings, ls, lobSystemProperties, loadController)
		{
		}

		// Token: 0x06020EE2 RID: 134882 RVA: 0x00B65FE0 File Offset: 0x00B641E0
		protected override IBCSODataRequest CreateWebRequest(string odataUrl, string httpMethod, string mimeType, IDictionary<string, string> requestHeaders, int reqTimeout, string uniqueId, ODataOperation operation)
		{
			ULS.SendTraceTag(2478283U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybrid Connection - Create Web Request");
			IList<X509Certificate2> list = new List<X509Certificate2>();
			this.reverseProxyAuthCert = base.GetProxyCertificate();
			if (this.reverseProxyAuthCert != null)
			{
				list.Add(this.reverseProxyAuthCert);
			}
			requestHeaders["Accept-Encoding"] = "gzip,deflate";
			requestHeaders["SPLobId"] = uniqueId;
			base.SetAcceptLanguage(requestHeaders);
			IDictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary = ODataHybridHeaderProcessor.FillODataRequestHeaders(odataUrl, httpMethod, mimeType, base.AuthenticationMode.ToString(), base.SsoApplicationId, base.SsoProviderImplementationId, requestHeaders);
			if (string.IsNullOrEmpty(this.ODataTestSsoApplicationId))
			{
				dictionary[HttpRequestHeader.Authorization.ToString()] = "Bearer";
			}
			dictionary["Accept"] = "*";
			dictionary["Content-Type"] = mimeType;
			this.FillODataExtensionProperties(ref dictionary);
			string connectionGroupName = ODataConnectionHelper.GetConnectionGroupName(uniqueId);
			IBCSODataRequest ibcsodataRequest = ODataLibHelper.CreateODataRequest(this.GetHybridProxyUrl(), "POST", this.GetAuthenticationCredentials(), list, base.WebProxy, 120000, dictionary, connectionGroupName, operation);
			ibcsodataRequest.PreAuthenticate = true;
			if (httpMethod == "GET" || httpMethod == "DELETE")
			{
				ODataConnectionHelper.WriteEmpyRequestBody(ibcsodataRequest);
			}
			return ibcsodataRequest;
		}

		// Token: 0x06020EE3 RID: 134883 RVA: 0x00B6612C File Offset: 0x00B6432C
		protected override IBCSODataResponse ExecuteRequest(IBCSODataRequest requestMsg)
		{
			ULS.SendTraceTag(2478284U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybrid Connection - Execute Request");
			IBCSODataResponse ibcsodataResponse = null;
			try
			{
				ibcsodataResponse = base.ExecuteRequest(requestMsg);
			}
			finally
			{
				if (this.reverseProxyAuthCert != null)
				{
					ULS.SendTraceTag(2478285U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybrid Connection - Execute Request - Releasing Reverse Proxy Certificate");
					((ODataHttpClientRequestMessage)requestMsg).RemoveCertificate(this.reverseProxyAuthCert);
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						this.DeleteCertificate(this.reverseProxyAuthCert);
					});
					this.reverseProxyAuthCert = null;
				}
			}
			return ibcsodataResponse;
		}

		// Token: 0x06020EE4 RID: 134884 RVA: 0x00B661BC File Offset: 0x00B643BC
		protected override ICredentials GetAuthenticationCredentials()
		{
			ICredentials credentials = null;
			using (new SPMonitoredScope(true, "ODataHybridConnection.GetAuthenticationCredentials - Getting OAuth Credentials", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				credentials = SPOAuth2BearerCredentials.Create(SPIdentityContext.Current);
			}
			return credentials;
		}

		// Token: 0x06020EE5 RID: 134885 RVA: 0x00B66218 File Offset: 0x00B64418
		protected override void ProcessResponseHeaders(IBCSODataResponse odataResponseMsg)
		{
			IDictionary<string, string> odataResponseHeaders = ODataHybridHeaderProcessor.GetODataResponseHeaders(odataResponseMsg.OriginalHeaders);
			foreach (string text in odataResponseHeaders.Keys)
			{
				odataResponseMsg.SetHeader(text, odataResponseHeaders[text]);
			}
		}

		// Token: 0x06020EE6 RID: 134886 RVA: 0x00B66278 File Offset: 0x00B64478
		protected override void ThrowBCSException(WebException webException)
		{
			HttpWebResponse httpWebResponse = webException.Response as HttpWebResponse;
			if (httpWebResponse == null)
			{
				CannotConnectException ex = new CannotConnectException(webException.Message, webException);
				throw ex;
			}
			HttpStatusCode statusCode = httpWebResponse.StatusCode;
			WebHeaderCollection headers = httpWebResponse.Headers;
			bool flag = false;
			List<string> list = new List<string>(headers.AllKeys);
			if (list.Contains("BCSOData-HttpStatusCode") && statusCode == HttpStatusCode.Unauthorized && list.Contains("BCSOData-CredentialsManagementUri"))
			{
				string errorMessage = this.GetErrorMessage(webException);
				string text = headers["BCSOData-CredentialsManagementUri"];
				if (!string.IsNullOrEmpty(text))
				{
					throw new HybridSsoAuthenticationException(errorMessage, webException, new Uri(text));
				}
			}
			if (!flag)
			{
				base.ThrowBCSException(webException);
			}
		}

		// Token: 0x06020EE7 RID: 134887 RVA: 0x00B66324 File Offset: 0x00B64524
		protected override string GetErrorMessage(WebException webException)
		{
			HttpWebResponse httpWebResponse = webException.Response as HttpWebResponse;
			HttpStatusCode statusCode = httpWebResponse.StatusCode;
			WebHeaderCollection headers = httpWebResponse.Headers;
			string text = string.Empty;
			bool flag = false;
			List<string> list = new List<string>(headers.AllKeys);
			if (!list.Contains("BCSOData-HttpStatusCode"))
			{
				HttpStatusCode httpStatusCode = statusCode;
				if (httpStatusCode != HttpStatusCode.Unauthorized)
				{
					if (httpStatusCode == HttpStatusCode.NotFound)
					{
						text = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_UrlNotFound");
					}
				}
				else
				{
					text = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_CsomAuthenticationError");
				}
			}
			else
			{
				flag = true;
				HttpStatusCode httpStatusCode2 = statusCode;
				if (httpStatusCode2 != HttpStatusCode.Unauthorized)
				{
					if (httpStatusCode2 == HttpStatusCode.NotFound)
					{
						text = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_UrlNotFoundOnPrem");
					}
				}
				else
				{
					text = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_AuthenticationError");
				}
			}
			string text2 = ODataConnectionHelper.TryGetODataError(httpWebResponse);
			if (!string.IsNullOrEmpty(text2))
			{
				text = string.Format(CultureInfo.CurrentCulture, "{0} {1}", new object[] { text, text2 });
			}
			if (flag && !string.IsNullOrEmpty(text) && list.Contains("SPRequestGuid"))
			{
				string text3 = headers["SPRequestGuid"];
				if (!string.IsNullOrWhiteSpace(text3))
				{
					string text4 = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataHybridCorrelationId"), new object[] { text3 });
					text = string.Format(CultureInfo.CurrentCulture, "{0} {1}", new object[] { text, text4 });
				}
			}
			return string.IsNullOrWhiteSpace(text) ? webException.Message : text;
		}

		// Token: 0x06020EE8 RID: 134888 RVA: 0x00B664AC File Offset: 0x00B646AC
		private string GetHybridProxyUrl()
		{
			string empty = string.Empty;
			return SPUrlUtility.CombineUrl(base.ProxyUri.OriginalString, "/web/ExecuteRemoteLOB");
		}

		// Token: 0x06020EE9 RID: 134889 RVA: 0x00B664D8 File Offset: 0x00B646D8
		private void FillODataExtensionProperties(ref IDictionary<string, string> newRequestHeaders)
		{
			string extensionProvider = base.ExtensionProvider;
			INamedPropertyDictionary lobSystemProperties = base.LobSystemProperties;
			if (lobSystemProperties != null && !string.IsNullOrEmpty(extensionProvider))
			{
				IDictionary<string, string> dictionary = this.ConvertToDictionary(lobSystemProperties);
				dictionary["ODataExtensionProvider"] = extensionProvider;
				ODataHybridConnection.FillProperties(dictionary, "BCSExtensionLob-", ref newRequestHeaders);
				INamedPropertyDictionary lobSystemInstanceProperties = base.LobSystemInstanceProperties;
				if (lobSystemInstanceProperties != null)
				{
					IDictionary<string, string> dictionary2 = this.ConvertToDictionary(lobSystemInstanceProperties);
					ODataHybridConnection.FillProperties(dictionary2, "BCSExtensionLsi-", ref newRequestHeaders);
				}
			}
		}

		// Token: 0x06020EEA RID: 134890 RVA: 0x00B66540 File Offset: 0x00B64740
		private IDictionary<string, string> ConvertToDictionary(INamedPropertyDictionary inputProperties)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string text in inputProperties.Keys)
			{
				string text2 = inputProperties[text] as string;
				if (!string.IsNullOrEmpty(text2))
				{
					dictionary[text] = text2;
				}
			}
			return dictionary;
		}

		// Token: 0x06020EEB RID: 134891 RVA: 0x00B665AC File Offset: 0x00B647AC
		private static void FillProperties(IDictionary<string, string> properties, string headerFilterPattern, ref IDictionary<string, string> newRequestHeaders)
		{
			foreach (string text in properties.Keys)
			{
				if (!text.StartsWith("ODataCustomHeader", StringComparison.OrdinalIgnoreCase))
				{
					string text2 = properties[text];
					if (text2 != null)
					{
						newRequestHeaders[headerFilterPattern + text] = text2;
					}
				}
			}
		}

		// Token: 0x06020EEC RID: 134892 RVA: 0x00B6661C File Offset: 0x00B6481C
		internal void DeleteCertificate(X509Certificate2 certificate)
		{
			ULS.SendTraceTag(2478286U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "OData Hybrid Connection - Deleting Certificate");
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			AsymmetricAlgorithm privateKey = certificate.PrivateKey;
			if (privateKey == null)
			{
				ULS.SendTraceTag(2478287U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ODataHybrid Connection - Delete Certificate - Certificate Private Key is null.");
				throw new InvalidOperationException("privateKey is null.");
			}
			try
			{
				CspKeyContainerInfo cspKeyContainerInfo = ((RSACryptoServiceProvider)privateKey).CspKeyContainerInfo;
				if (cspKeyContainerInfo == null)
				{
					ULS.SendTraceTag(2478288U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ODataHybrid Connection - Delete Certificate - Certificate Key Container Info is null.");
					throw new InvalidOperationException("CspKeyContainerInfo is null.");
				}
				try
				{
					ULS.SendTraceTag(2478289U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybrid Connection - Delete Certificate - Deleting Key Container.");
					CertificateManager.DeleteKeyContainer(cspKeyContainerInfo);
				}
				catch (CryptographicException ex)
				{
					ULS.SendTraceTag(2478290U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting Key Container failed. Exception details : {0} ", new object[] { ex.ToString() });
				}
			}
			finally
			{
				ULS.SendTraceTag(2478291U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybrid Connection - Delete Certificate - Clearing Private Key resources.");
				privateKey.Clear();
				certificate.PrivateKey = null;
				certificate.Reset();
			}
		}

		// Token: 0x0401AB79 RID: 109433
		private const int HybridTimeout = 120000;

		// Token: 0x0401AB7A RID: 109434
		private const string HybridCSOMUrl = "/web/ExecuteRemoteLOB";

		// Token: 0x0401AB7B RID: 109435
		private X509Certificate2 reverseProxyAuthCert;
	}
}
