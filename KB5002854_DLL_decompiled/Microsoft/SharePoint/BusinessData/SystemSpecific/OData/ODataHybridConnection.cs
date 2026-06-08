using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class ODataHybridConnection : ODataConnection
{
	private const int HybridTimeout = 120000;

	private const string HybridCSOMUrl = "/web/ExecuteRemoteLOB";

	private X509Certificate2 reverseProxyAuthCert;

	public string ODataTestServerUrl { get; set; }

	public string ODataTestSsoApplicationId { get; set; }

	private string GetFormDigest()
	{
		return string.Empty;
	}

	private ICredentials GetTestCredentials()
	{
		return null;
	}

	public ODataHybridConnection(ILoadController loadController, ODataConnectionSettings settings, ILobSystem ls, ILobSystemInstance lsi, Uri metadataUri, string serviceVersion)
		: base(loadController, settings, ls, lsi, metadataUri, serviceVersion)
	{
	}

	public ODataHybridConnection(ODataConnectionSettings settings, ILobSystemStruct ls, INamedPropertyDictionary lobSystemProperties, ILoadController loadController)
		: base(settings, ls, lobSystemProperties, loadController)
	{
	}

	protected override IBCSODataRequest CreateWebRequest(string odataUrl, string httpMethod, string mimeType, IDictionary<string, string> requestHeaders, int reqTimeout, string uniqueId, ODataOperation operation)
	{
		ULS.SendTraceTag(2478283u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybrid Connection - Create Web Request");
		IList<X509Certificate2> list = new List<X509Certificate2>();
		reverseProxyAuthCert = GetProxyCertificate();
		if (reverseProxyAuthCert != null)
		{
			list.Add(reverseProxyAuthCert);
		}
		requestHeaders["Accept-Encoding"] = "gzip,deflate";
		requestHeaders["SPLobId"] = uniqueId;
		SetAcceptLanguage(requestHeaders);
		IDictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary = ODataHybridHeaderProcessor.FillODataRequestHeaders(odataUrl, httpMethod, mimeType, base.AuthenticationMode.ToString(), base.SsoApplicationId, base.SsoProviderImplementationId, requestHeaders);
		if (string.IsNullOrEmpty(ODataTestSsoApplicationId))
		{
			dictionary[HttpRequestHeader.Authorization.ToString()] = "Bearer";
		}
		dictionary["Accept"] = "*";
		dictionary["Content-Type"] = mimeType;
		FillODataExtensionProperties(ref dictionary);
		string connectionGroupName = ODataConnectionHelper.GetConnectionGroupName(uniqueId);
		IBCSODataRequest iBCSODataRequest = ODataLibHelper.CreateODataRequest(GetHybridProxyUrl(), "POST", GetAuthenticationCredentials(), list, base.WebProxy, 120000, dictionary, connectionGroupName, operation);
		iBCSODataRequest.PreAuthenticate = true;
		if (httpMethod == "GET" || httpMethod == "DELETE")
		{
			ODataConnectionHelper.WriteEmpyRequestBody(iBCSODataRequest);
		}
		return iBCSODataRequest;
	}

	protected override IBCSODataResponse ExecuteRequest(IBCSODataRequest requestMsg)
	{
		ULS.SendTraceTag(2478284u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybrid Connection - Execute Request");
		IBCSODataResponse iBCSODataResponse = null;
		try
		{
			return base.ExecuteRequest(requestMsg);
		}
		finally
		{
			if (reverseProxyAuthCert != null)
			{
				ULS.SendTraceTag(2478285u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybrid Connection - Execute Request - Releasing Reverse Proxy Certificate");
				((ODataHttpClientRequestMessage)requestMsg).RemoveCertificate(reverseProxyAuthCert);
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					DeleteCertificate(reverseProxyAuthCert);
				});
				reverseProxyAuthCert = null;
			}
		}
	}

	protected override ICredentials GetAuthenticationCredentials()
	{
		ICredentials credentials = null;
		using (new SPMonitoredScope(true, "ODataHybridConnection.GetAuthenticationCredentials - Getting OAuth Credentials", TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
		{
			return SPOAuth2BearerCredentials.Create(SPIdentityContext.Current);
		}
	}

	protected override void ProcessResponseHeaders(IBCSODataResponse odataResponseMsg)
	{
		IDictionary<string, string> oDataResponseHeaders = ODataHybridHeaderProcessor.GetODataResponseHeaders(odataResponseMsg.OriginalHeaders);
		foreach (string key in oDataResponseHeaders.Keys)
		{
			((IODataResponseMessage)odataResponseMsg).SetHeader(key, oDataResponseHeaders[key]);
		}
	}

	protected override void ThrowBCSException(WebException webException)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (!(webException.Response is HttpWebResponse { StatusCode: var statusCode, Headers: var headers }))
		{
			CannotConnectException ex = new CannotConnectException(webException.Message, (Exception)webException);
			throw ex;
		}
		bool flag = false;
		List<string> list = new List<string>(headers.AllKeys);
		if (list.Contains("BCSOData-HttpStatusCode") && statusCode == HttpStatusCode.Unauthorized && list.Contains("BCSOData-CredentialsManagementUri"))
		{
			string errorMessage = GetErrorMessage(webException);
			string text = headers["BCSOData-CredentialsManagementUri"];
			if (!string.IsNullOrEmpty(text))
			{
				flag = true;
				throw new HybridSsoAuthenticationException(errorMessage, (Exception)webException, new Uri(text));
			}
		}
		if (!flag)
		{
			base.ThrowBCSException(webException);
		}
	}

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
			switch (statusCode)
			{
			case HttpStatusCode.NotFound:
				text = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_UrlNotFound");
				break;
			case HttpStatusCode.Unauthorized:
				text = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_CsomAuthenticationError");
				break;
			}
		}
		else
		{
			flag = true;
			switch (statusCode)
			{
			case HttpStatusCode.NotFound:
				text = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_UrlNotFoundOnPrem");
				break;
			case HttpStatusCode.Unauthorized:
				text = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_AuthenticationError");
				break;
			}
		}
		string text2 = ODataConnectionHelper.TryGetODataError(httpWebResponse);
		if (!string.IsNullOrEmpty(text2))
		{
			text = string.Format(CultureInfo.CurrentCulture, "{0} {1}", new object[2] { text, text2 });
		}
		if (flag && !string.IsNullOrEmpty(text) && list.Contains("SPRequestGuid"))
		{
			string text3 = headers["SPRequestGuid"];
			if (!string.IsNullOrWhiteSpace(text3))
			{
				string text4 = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataHybridCorrelationId"), new object[1] { text3 });
				text = string.Format(CultureInfo.CurrentCulture, "{0} {1}", new object[2] { text, text4 });
			}
		}
		return string.IsNullOrWhiteSpace(text) ? webException.Message : text;
	}

	private string GetHybridProxyUrl()
	{
		string empty = string.Empty;
		return SPUrlUtility.CombineUrl(base.ProxyUri.OriginalString, "/web/ExecuteRemoteLOB");
	}

	private void FillODataExtensionProperties(ref IDictionary<string, string> newRequestHeaders)
	{
		string extensionProvider = base.ExtensionProvider;
		INamedPropertyDictionary val = base.LobSystemProperties;
		if (val != null && !string.IsNullOrEmpty(extensionProvider))
		{
			IDictionary<string, string> dictionary = ConvertToDictionary(val);
			dictionary["ODataExtensionProvider"] = extensionProvider;
			FillProperties(dictionary, "BCSExtensionLob-", ref newRequestHeaders);
			INamedPropertyDictionary lobSystemInstanceProperties = base.LobSystemInstanceProperties;
			if (lobSystemInstanceProperties != null)
			{
				IDictionary<string, string> properties = ConvertToDictionary(lobSystemInstanceProperties);
				FillProperties(properties, "BCSExtensionLsi-", ref newRequestHeaders);
			}
		}
	}

	private IDictionary<string, string> ConvertToDictionary(INamedPropertyDictionary inputProperties)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string key in ((IReadOnlyDictionary<string, object>)(object)inputProperties).Keys)
		{
			string value = ((IReadOnlyDictionary<string, object>)(object)inputProperties)[key] as string;
			if (!string.IsNullOrEmpty(value))
			{
				dictionary[key] = value;
			}
		}
		return dictionary;
	}

	private static void FillProperties(IDictionary<string, string> properties, string headerFilterPattern, ref IDictionary<string, string> newRequestHeaders)
	{
		foreach (string key in properties.Keys)
		{
			if (!key.StartsWith("ODataCustomHeader", StringComparison.OrdinalIgnoreCase))
			{
				string text = properties[key];
				if (text != null)
				{
					newRequestHeaders[headerFilterPattern + key] = text;
				}
			}
		}
	}

	internal void DeleteCertificate(X509Certificate2 certificate)
	{
		ULS.SendTraceTag(2478286u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "OData Hybrid Connection - Deleting Certificate");
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		AsymmetricAlgorithm privateKey = certificate.PrivateKey;
		if (privateKey == null)
		{
			ULS.SendTraceTag(2478287u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ODataHybrid Connection - Delete Certificate - Certificate Private Key is null.");
			throw new InvalidOperationException("privateKey is null.");
		}
		try
		{
			CspKeyContainerInfo cspKeyContainerInfo = ((RSACryptoServiceProvider)privateKey).CspKeyContainerInfo;
			if (cspKeyContainerInfo == null)
			{
				ULS.SendTraceTag(2478288u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ODataHybrid Connection - Delete Certificate - Certificate Key Container Info is null.");
				throw new InvalidOperationException("CspKeyContainerInfo is null.");
			}
			try
			{
				ULS.SendTraceTag(2478289u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybrid Connection - Delete Certificate - Deleting Key Container.");
				CertificateManager.DeleteKeyContainer(cspKeyContainerInfo);
			}
			catch (CryptographicException ex)
			{
				ULS.SendTraceTag(2478290u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting Key Container failed. Exception details : {0} ", ex.ToString());
			}
		}
		finally
		{
			ULS.SendTraceTag(2478291u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybrid Connection - Delete Certificate - Clearing Private Key resources.");
			privateKey.Clear();
			certificate.PrivateKey = null;
			certificate.Reset();
		}
	}
}
