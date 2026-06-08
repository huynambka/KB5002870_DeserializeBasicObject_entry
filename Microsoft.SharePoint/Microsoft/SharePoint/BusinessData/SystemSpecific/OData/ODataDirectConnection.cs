using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200377B RID: 14203
	internal class ODataDirectConnection : ODataConnection
	{
		// Token: 0x06020E77 RID: 134775 RVA: 0x00B65170 File Offset: 0x00B63370
		public ODataDirectConnection(ILoadController loadController, ODataConnectionSettings settings, ILobSystem ls, ILobSystemInstance lsi, Uri metadataUri, string serviceVersion)
			: base(loadController, settings, ls, lsi, metadataUri, serviceVersion)
		{
		}

		// Token: 0x06020E78 RID: 134776 RVA: 0x00B65181 File Offset: 0x00B63381
		public ODataDirectConnection(ODataConnectionSettings settings, ILobSystemStruct ls, INamedPropertyDictionary lobSystemProperties, ILoadController loadController)
			: base(settings, ls, lobSystemProperties, loadController)
		{
		}

		// Token: 0x06020E79 RID: 134777 RVA: 0x00B65190 File Offset: 0x00B63390
		protected override IBCSODataRequest CreateWebRequest(string odataUrl, string httpMethod, string mimeType, IDictionary<string, string> requestHeaders, int reqTimeout, string uniqueId, ODataOperation operation)
		{
			IList<X509Certificate2> list = new List<X509Certificate2>();
			X509Certificate2 serviceCertificate = this.GetServiceCertificate();
			if (serviceCertificate != null)
			{
				list.Add(serviceCertificate);
			}
			X509Certificate2 proxyCertificate = base.GetProxyCertificate();
			if (proxyCertificate != null)
			{
				list.Add(proxyCertificate);
			}
			requestHeaders["Accept"] = mimeType;
			requestHeaders["Accept-Encoding"] = "gzip,deflate";
			base.SetAcceptLanguage(requestHeaders);
			NetworkCredential networkCredential = this.GetAuthenticationCredentials() as NetworkCredential;
			this.uniqueLobId = uniqueId;
			return ODataLibHelper.CreateODataRequest(odataUrl, httpMethod, networkCredential, list, base.WebProxy, reqTimeout, requestHeaders, string.Empty, operation);
		}

		// Token: 0x06020E7A RID: 134778 RVA: 0x00B6521C File Offset: 0x00B6341C
		protected override IBCSODataResponse ExecuteRequest(IBCSODataRequest requestMsg)
		{
			ODataExtensionProvider odataExtensionProvider = this.GetODataExtensionProvider();
			HttpWebRequest originalRequest = requestMsg.OriginalRequest;
			ODataConnectionHelper.BeforeSendRequest(odataExtensionProvider, originalRequest);
			ODataConnectionHelper.SetConnectionGroup(originalRequest, odataExtensionProvider != null, this.uniqueLobId, base.AuthenticationMode);
			IBCSODataResponse ibcsodataResponse = null;
			try
			{
				ibcsodataResponse = base.ExecuteRequest(requestMsg);
			}
			catch (Exception)
			{
				ODataConnectionHelper.AfterReceiveResponse(odataExtensionProvider, null);
				throw;
			}
			if (ibcsodataResponse != null)
			{
				ODataConnectionHelper.AfterReceiveResponse(odataExtensionProvider, ibcsodataResponse.OriginalResponse);
			}
			return ibcsodataResponse;
		}

		// Token: 0x06020E7B RID: 134779 RVA: 0x00B65290 File Offset: 0x00B63490
		protected override ICredentials GetAuthenticationCredentials()
		{
			ICredentials credentials = null;
			switch (base.AuthenticationMode)
			{
			case ODataAuthenticationMode.PassThrough:
			case ODataAuthenticationMode.RevertToSelf:
				credentials = CredentialCache.DefaultNetworkCredentials;
				break;
			case ODataAuthenticationMode.Credentials:
			case ODataAuthenticationMode.WindowsCredentials:
			case ODataAuthenticationMode.DigestCredentials:
				if (base.ServiceCredentials != null)
				{
					string text = null;
					string text2 = null;
					ODataSsoHelper.GetCredentialDetails(base.ServiceCredentials, out text, out text2);
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
					{
						credentials = ODataSsoHelper.GetCredentials(base.AuthenticationMode, text, text2);
					}
				}
				break;
			case ODataAuthenticationMode.Anonymous:
				credentials = null;
				break;
			}
			return credentials;
		}

		// Token: 0x06020E7C RID: 134780 RVA: 0x00B65310 File Offset: 0x00B63510
		protected override string GetErrorMessage(WebException webException)
		{
			HttpWebResponse httpWebResponse = webException.Response as HttpWebResponse;
			HttpStatusCode statusCode = httpWebResponse.StatusCode;
			string text = string.Empty;
			HttpStatusCode httpStatusCode = statusCode;
			if (httpStatusCode != HttpStatusCode.Unauthorized)
			{
				if (httpStatusCode == HttpStatusCode.NotFound)
				{
					text = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataIncorrectUri");
				}
			}
			else
			{
				text = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_AuthenticationError");
			}
			string text2 = ODataConnectionHelper.TryGetODataError(httpWebResponse);
			if (!string.IsNullOrEmpty(text2))
			{
				string @string = Resources.ResourceManager.GetString("ApplicationRegistry_MessageExternalSystem");
				string text3 = string.Format(CultureInfo.CurrentCulture, @string, new object[] { text2 });
				text = string.Format(CultureInfo.CurrentCulture, "{0} {1}", new object[] { text, text3 });
			}
			return string.IsNullOrWhiteSpace(text) ? webException.Message : text;
		}

		// Token: 0x06020E7D RID: 134781 RVA: 0x00B653E4 File Offset: 0x00B635E4
		private X509Certificate2 GetServiceCertificate()
		{
			X509Certificate2 x509Certificate = null;
			if (base.AuthenticationMode.Equals(ODataAuthenticationMode.ClientCertificate) && base.ServiceCredentials != null)
			{
				ODataSsoHelper.GetCertificateCredentialDetails(base.ServiceCredentials, out x509Certificate);
			}
			return x509Certificate;
		}

		// Token: 0x06020E7E RID: 134782 RVA: 0x00B65424 File Offset: 0x00B63624
		private ODataExtensionProvider GetODataExtensionProvider()
		{
			ODataExtensionProvider odataExtensionProvider = null;
			string extensionProvider = base.ExtensionProvider;
			INamedPropertyDictionary lobSystemProperties = base.LobSystemProperties;
			if (lobSystemProperties != null && !string.IsNullOrEmpty(extensionProvider))
			{
				odataExtensionProvider = ODataSystemPropertyParser.GetODataExtensionProvider(extensionProvider);
				if (odataExtensionProvider != null)
				{
					INamedPropertyDictionary properties = ODataDirectConnection.GetProperties(lobSystemProperties);
					INamedPropertyDictionary namedPropertyDictionary = ((base.LobSystemInstanceProperties != null) ? ODataDirectConnection.GetProperties(base.LobSystemInstanceProperties) : null);
					odataExtensionProvider.Initialize(properties, namedPropertyDictionary);
				}
			}
			return odataExtensionProvider;
		}

		// Token: 0x06020E7F RID: 134783 RVA: 0x00B65480 File Offset: 0x00B63680
		internal static INamedPropertyDictionary GetProperties(INamedPropertyDictionary inputProps)
		{
			NamedPropertyDictionary namedPropertyDictionary = new NamedPropertyDictionary();
			foreach (string text in inputProps.Keys)
			{
				namedPropertyDictionary.Set(text, inputProps[text]);
			}
			return namedPropertyDictionary;
		}

		// Token: 0x0401AB5D RID: 109405
		private string uniqueLobId;
	}
}
