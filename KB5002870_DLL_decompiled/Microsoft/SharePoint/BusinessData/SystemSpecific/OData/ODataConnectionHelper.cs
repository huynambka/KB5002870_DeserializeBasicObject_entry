using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IdentityModel.Claims;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific.OData;
using Microsoft.Data.OData;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal static class ODataConnectionHelper
{
	internal static string TryGetODataError(HttpWebResponse webResp)
	{
		//IL_00e6: Expected O, but got Unknown
		string result = null;
		try
		{
			if (webResp != null && webResp.ContentType.IndexOf("xml", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				using IBCSODataResponse iBCSODataResponse = new ODataHttpClientResponseMessage(webResp, ODataOperation.Service);
				WebHeaderCollection originalHeaders = iBCSODataResponse.OriginalHeaders;
				IEnumerable<string> enumerable = new List<string>(originalHeaders.AllKeys);
				foreach (string item in enumerable)
				{
					((IODataResponseMessage)iBCSODataResponse).SetHeader(item, originalHeaders[item]);
				}
				result = ODataLibHelper.ReadErrorMessage(iBCSODataResponse);
			}
		}
		catch (WebException ex)
		{
			ULS.SendTraceTag(1974617u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Web Exception while reading OData error response: {0} ", ex.ToString());
		}
		catch (XmlException ex2)
		{
			ULS.SendTraceTag(1974618u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Xml Exception while reading OData error response: {0} ", ex2.ToString());
		}
		catch (ODataException ex3)
		{
			ODataException ex4 = ex3;
			ULS.SendTraceTag(2156191u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "OData Exception while reading OData error response: {0} ", ((object)ex4).ToString());
		}
		return result;
	}

	internal static void BeforeSendRequest(ODataExtensionProvider provider, HttpWebRequest request)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (provider == null)
		{
			return;
		}
		ULS.SendTraceTag(1974619u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnection.BeforeSendRequest - BeforeSendRequest - Started");
		using (new SPMonitoredScope(true, "ODataConnection.BeforeSendRequest - Executing OData Extension Provider", TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
		{
			try
			{
				provider.BeforeSendRequest(request);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1974620u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to execute BeforeSendRequest on the ODataExtensionProvider with Type : {0}", ((object)provider).GetType().FullName);
				ULS.SendTraceTag(1974621u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataExtensionProviderError"), new object[1] { ((object)provider).GetType().FullName }), ex);
			}
		}
		ULS.SendTraceTag(1974622u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnection.BeforeSendRequest - BeforeSendRequest - Completed");
	}

	internal static void AfterReceiveResponse(ODataExtensionProvider provider, HttpWebResponse response)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (provider == null)
		{
			return;
		}
		ULS.SendTraceTag(1974623u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnection.BeforeSendRequest - AfterReceiveResponse - Started");
		using (new SPMonitoredScope(true, "ODataConnection.AfterReceiveResponse - Executing OData Extension Provider", TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
		{
			try
			{
				provider.AfterReceiveResponse(response);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1974624u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to execute AfterReceiveResponse on the ODataExtensionProvider with Type : {0}", ((object)provider).GetType().FullName);
				ULS.SendTraceTag(1974625u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataExtensionProviderError"), new object[1] { ((object)provider).GetType().FullName }), ex);
			}
		}
		ULS.SendTraceTag(1974626u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnection.BeforeSendRequest - AfterReceiveResponse - Completed");
	}

	internal static string GetConnectionGroupName(string id, ODataAuthenticationMode authenticationMode, NetworkCredential credential, X509Certificate svcAuthCert)
	{
		string text = string.Empty;
		if (svcAuthCert != null)
		{
			text = svcAuthCert.Subject;
		}
		string text2 = string.Empty;
		if (SPServiceContext.Current != null && SPServiceContext.Current.SiteSubscriptionId != null && SPServiceContext.Current.SiteSubscriptionId.Id != Guid.Empty)
		{
			text2 = SPServiceContext.Current.SiteSubscriptionId.ToString();
		}
		string text3 = null;
		switch (authenticationMode)
		{
		case ODataAuthenticationMode.ClientCertificate:
			text3 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { id, text2, text });
			break;
		case ODataAuthenticationMode.Credentials:
		case ODataAuthenticationMode.WindowsCredentials:
		case ODataAuthenticationMode.DigestCredentials:
			if (credential != null)
			{
				string text4 = credential.UserName;
				string domain = credential.Domain;
				if (authenticationMode != ODataAuthenticationMode.DigestCredentials && !string.IsNullOrEmpty(domain))
				{
					text4 = domain + "\\" + text4;
				}
				text3 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { id, text2, text4 });
			}
			break;
		default:
			text3 = null;
			break;
		}
		if (!string.IsNullOrEmpty(text3))
		{
			ULS.SendTraceTag(2101475u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionHelper.GetConnectionGroupName - Connection Name from Authentication Mode : {0}", text3);
		}
		return text3;
	}

	internal static string GetConnectionGroupName(string uniqueId)
	{
		string text = null;
		string text2 = string.Empty;
		if (SPServiceContext.Current != null && SPServiceContext.Current.SiteSubscriptionId != null && SPServiceContext.Current.SiteSubscriptionId.Id != Guid.Empty)
		{
			text2 = SPServiceContext.Current.SiteSubscriptionId.ToString();
		}
		if (SPSecurity.ImpersonatingSelf)
		{
			if (SPAppRequestContext.Current != null)
			{
				string appIdentifier = SPAppRequestContext.Current.AppIdentifier;
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { uniqueId, text2, appIdentifier });
			}
		}
		else
		{
			Claim nameIdentifierClaim = GetNameIdentifierClaim();
			if (nameIdentifierClaim != null && !string.IsNullOrEmpty(nameIdentifierClaim.Value))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
				{
					uniqueId,
					text2,
					nameIdentifierClaim.Value.ToString()
				});
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(2101504u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionHelper.GetConnectionGroupName - Connection Name from Claims : {0}", text);
		}
		return text;
	}

	internal static void SetConnectionGroup(HttpWebRequest webRequest, bool isExtnProviderConfigured, string uniqueLobId, ODataAuthenticationMode authenticationMode)
	{
		ULS.SendTraceTag(2220166u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionHelper - SetConnectionGroup - Enter.");
		string text = null;
		if (authenticationMode == ODataAuthenticationMode.Credentials || authenticationMode == ODataAuthenticationMode.DigestCredentials || authenticationMode == ODataAuthenticationMode.WindowsCredentials || authenticationMode == ODataAuthenticationMode.ClientCertificate || (authenticationMode == ODataAuthenticationMode.Anonymous && isExtnProviderConfigured))
		{
			NetworkCredential networkCredential = webRequest.Credentials as NetworkCredential;
			X509CertificateCollection clientCertificates = webRequest.ClientCertificates;
			X509Certificate x509Certificate = null;
			if (clientCertificates != null && clientCertificates.Count > 0)
			{
				x509Certificate = clientCertificates[0];
			}
			if (x509Certificate != null || networkCredential != null)
			{
				text = GetConnectionGroupName(uniqueLobId, authenticationMode, networkCredential, x509Certificate);
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(2220167u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionHelper.SetConnectionGroup - Connection Name : {0}", text);
			webRequest.ConnectionGroupName = text;
		}
		ULS.SendTraceTag(2220168u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionHelper - SetConnectionGroup - Exit.");
	}

	internal static void AddConnectionGroup(HttpWebRequest webRequest)
	{
		if (webRequest != null)
		{
			string connectionGroupName = webRequest.ConnectionGroupName;
			if (!string.IsNullOrEmpty(connectionGroupName) && webRequest.ServicePoint != null)
			{
				ODataConnectionGroupCleanup.Instance.AddConnectionGroup(connectionGroupName, webRequest.ServicePoint);
			}
		}
	}

	internal static bool IsAppScopedRequest(ILobSystemStruct lobSystemStruct)
	{
		bool result = false;
		ILobSystem val = (ILobSystem)(object)((lobSystemStruct is ILobSystem) ? lobSystemStruct : null);
		if (val != null)
		{
			string appIdentifier = string.Empty;
			result = BdcClientUtil.IsAppScopedRequestContext(val.Catalog, out appIdentifier);
		}
		return result;
	}

	internal static void WriteEmpyRequestBody(IBCSODataRequest odataRequest)
	{
		using TextWriter textWriter = new StreamWriter(((IODataRequestMessage)odataRequest).GetStream());
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(string));
		xmlSerializer.Serialize(textWriter, string.Empty);
	}

	private static Claim GetNameIdentifierClaim()
	{
		Claim val = null;
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		IClaimsPrincipal val2 = (IClaimsPrincipal)((currentPrincipal is IClaimsPrincipal) ? currentPrincipal : null);
		if (val2 != null && val2.Identities.Count > 0)
		{
			IClaimsIdentity val3 = val2.Identities[0];
			foreach (Claim claim in val3.Claims)
			{
				if (val == null && claim.ClaimType == ClaimTypes.NameIdentifier)
				{
					ULS.SendTraceTag(2101505u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ICP.NameIdentifier: '{0}'", claim.Value);
					val = claim;
					break;
				}
			}
		}
		return val;
	}
}
