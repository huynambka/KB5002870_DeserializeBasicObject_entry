using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class ODataDirectConnection : ODataConnection
{
	private string uniqueLobId;

	public ODataDirectConnection(ILoadController loadController, ODataConnectionSettings settings, ILobSystem ls, ILobSystemInstance lsi, Uri metadataUri, string serviceVersion)
		: base(loadController, settings, ls, lsi, metadataUri, serviceVersion)
	{
	}

	public ODataDirectConnection(ODataConnectionSettings settings, ILobSystemStruct ls, INamedPropertyDictionary lobSystemProperties, ILoadController loadController)
		: base(settings, ls, lobSystemProperties, loadController)
	{
	}

	protected override IBCSODataRequest CreateWebRequest(string odataUrl, string httpMethod, string mimeType, IDictionary<string, string> requestHeaders, int reqTimeout, string uniqueId, ODataOperation operation)
	{
		IList<X509Certificate2> list = new List<X509Certificate2>();
		X509Certificate2 serviceCertificate = GetServiceCertificate();
		if (serviceCertificate != null)
		{
			list.Add(serviceCertificate);
		}
		X509Certificate2 proxyCertificate = GetProxyCertificate();
		if (proxyCertificate != null)
		{
			list.Add(proxyCertificate);
		}
		requestHeaders["Accept"] = mimeType;
		requestHeaders["Accept-Encoding"] = "gzip,deflate";
		SetAcceptLanguage(requestHeaders);
		NetworkCredential credentials = GetAuthenticationCredentials() as NetworkCredential;
		uniqueLobId = uniqueId;
		return ODataLibHelper.CreateODataRequest(odataUrl, httpMethod, credentials, list, base.WebProxy, reqTimeout, requestHeaders, string.Empty, operation);
	}

	protected override IBCSODataResponse ExecuteRequest(IBCSODataRequest requestMsg)
	{
		ODataExtensionProvider oDataExtensionProvider = GetODataExtensionProvider();
		HttpWebRequest originalRequest = requestMsg.OriginalRequest;
		ODataConnectionHelper.BeforeSendRequest(oDataExtensionProvider, originalRequest);
		ODataConnectionHelper.SetConnectionGroup(originalRequest, oDataExtensionProvider != null, uniqueLobId, base.AuthenticationMode);
		IBCSODataResponse iBCSODataResponse = null;
		try
		{
			iBCSODataResponse = base.ExecuteRequest(requestMsg);
		}
		catch (Exception)
		{
			ODataConnectionHelper.AfterReceiveResponse(oDataExtensionProvider, null);
			throw;
		}
		if (iBCSODataResponse != null)
		{
			ODataConnectionHelper.AfterReceiveResponse(oDataExtensionProvider, iBCSODataResponse.OriginalResponse);
		}
		return iBCSODataResponse;
	}

	protected override ICredentials GetAuthenticationCredentials()
	{
		ICredentials result = null;
		switch (base.AuthenticationMode)
		{
		case ODataAuthenticationMode.Anonymous:
			result = null;
			break;
		case ODataAuthenticationMode.PassThrough:
		case ODataAuthenticationMode.RevertToSelf:
			result = CredentialCache.DefaultNetworkCredentials;
			break;
		case ODataAuthenticationMode.Credentials:
		case ODataAuthenticationMode.WindowsCredentials:
		case ODataAuthenticationMode.DigestCredentials:
			if (base.ServiceCredentials != null)
			{
				string username = null;
				string password = null;
				ODataSsoHelper.GetCredentialDetails(base.ServiceCredentials, out username, out password);
				if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
				{
					result = ODataSsoHelper.GetCredentials(base.AuthenticationMode, username, password);
				}
			}
			break;
		}
		return result;
	}

	protected override string GetErrorMessage(WebException webException)
	{
		HttpWebResponse httpWebResponse = webException.Response as HttpWebResponse;
		HttpStatusCode statusCode = httpWebResponse.StatusCode;
		string text = string.Empty;
		switch (statusCode)
		{
		case HttpStatusCode.NotFound:
			text = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataIncorrectUri");
			break;
		case HttpStatusCode.Unauthorized:
			text = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_AuthenticationError");
			break;
		}
		string text2 = ODataConnectionHelper.TryGetODataError(httpWebResponse);
		if (!string.IsNullOrEmpty(text2))
		{
			string format = Resources.ResourceManager.GetString("ApplicationRegistry_MessageExternalSystem");
			string text3 = string.Format(CultureInfo.CurrentCulture, format, new object[1] { text2 });
			text = string.Format(CultureInfo.CurrentCulture, "{0} {1}", new object[2] { text, text3 });
		}
		return string.IsNullOrWhiteSpace(text) ? webException.Message : text;
	}

	private X509Certificate2 GetServiceCertificate()
	{
		X509Certificate2 certificate = null;
		if (base.AuthenticationMode.Equals(ODataAuthenticationMode.ClientCertificate) && base.ServiceCredentials != null)
		{
			ODataSsoHelper.GetCertificateCredentialDetails(base.ServiceCredentials, out certificate);
		}
		return certificate;
	}

	private ODataExtensionProvider GetODataExtensionProvider()
	{
		ODataExtensionProvider val = null;
		string extensionProvider = base.ExtensionProvider;
		INamedPropertyDictionary val2 = base.LobSystemProperties;
		if (val2 != null && !string.IsNullOrEmpty(extensionProvider))
		{
			val = ODataSystemPropertyParser.GetODataExtensionProvider(extensionProvider);
			if (val != null)
			{
				INamedPropertyDictionary properties = GetProperties(val2);
				INamedPropertyDictionary val3 = ((base.LobSystemInstanceProperties != null) ? GetProperties(base.LobSystemInstanceProperties) : null);
				val.Initialize(properties, val3);
			}
		}
		return val;
	}

	internal static INamedPropertyDictionary GetProperties(INamedPropertyDictionary inputProps)
	{
		NamedPropertyDictionary namedPropertyDictionary = new NamedPropertyDictionary();
		foreach (string key in ((IReadOnlyDictionary<string, object>)(object)inputProps).Keys)
		{
			namedPropertyDictionary.Set(key, ((IReadOnlyDictionary<string, object>)(object)inputProps)[key]);
		}
		return (INamedPropertyDictionary)(object)namedPropertyDictionary;
	}
}
