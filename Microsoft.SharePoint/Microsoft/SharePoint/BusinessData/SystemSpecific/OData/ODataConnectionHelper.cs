using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Claims;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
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

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003775 RID: 14197
	internal static class ODataConnectionHelper
	{
		// Token: 0x06020E2E RID: 134702 RVA: 0x00B63FE4 File Offset: 0x00B621E4
		internal static string TryGetODataError(HttpWebResponse webResp)
		{
			string text = null;
			try
			{
				if (webResp != null && webResp.ContentType.IndexOf("xml", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					using (IBCSODataResponse ibcsodataResponse = new ODataHttpClientResponseMessage(webResp, ODataOperation.Service))
					{
						WebHeaderCollection originalHeaders = ibcsodataResponse.OriginalHeaders;
						IEnumerable<string> enumerable = new List<string>(originalHeaders.AllKeys);
						foreach (string text2 in enumerable)
						{
							ibcsodataResponse.SetHeader(text2, originalHeaders[text2]);
						}
						text = ODataLibHelper.ReadErrorMessage(ibcsodataResponse);
					}
				}
			}
			catch (WebException ex)
			{
				ULS.SendTraceTag(1974617U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Web Exception while reading OData error response: {0} ", new object[] { ex.ToString() });
			}
			catch (XmlException ex2)
			{
				ULS.SendTraceTag(1974618U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Xml Exception while reading OData error response: {0} ", new object[] { ex2.ToString() });
			}
			catch (ODataException ex3)
			{
				ULS.SendTraceTag(2156191U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "OData Exception while reading OData error response: {0} ", new object[] { ex3.ToString() });
			}
			return text;
		}

		// Token: 0x06020E2F RID: 134703 RVA: 0x00B64148 File Offset: 0x00B62348
		internal static void BeforeSendRequest(ODataExtensionProvider provider, HttpWebRequest request)
		{
			if (provider != null)
			{
				ULS.SendTraceTag(1974619U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnection.BeforeSendRequest - BeforeSendRequest - Started");
				using (new SPMonitoredScope(true, "ODataConnection.BeforeSendRequest - Executing OData Extension Provider", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(1000U)
				}))
				{
					try
					{
						provider.BeforeSendRequest(request);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1974620U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to execute BeforeSendRequest on the ODataExtensionProvider with Type : {0}", new object[] { provider.GetType().FullName });
						ULS.SendTraceTag(1974621U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
						throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataExtensionProviderError"), new object[] { provider.GetType().FullName }), ex);
					}
				}
				ULS.SendTraceTag(1974622U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnection.BeforeSendRequest - BeforeSendRequest - Completed");
			}
		}

		// Token: 0x06020E30 RID: 134704 RVA: 0x00B64258 File Offset: 0x00B62458
		internal static void AfterReceiveResponse(ODataExtensionProvider provider, HttpWebResponse response)
		{
			if (provider != null)
			{
				ULS.SendTraceTag(1974623U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnection.BeforeSendRequest - AfterReceiveResponse - Started");
				using (new SPMonitoredScope(true, "ODataConnection.AfterReceiveResponse - Executing OData Extension Provider", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(1000U)
				}))
				{
					try
					{
						provider.AfterReceiveResponse(response);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1974624U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to execute AfterReceiveResponse on the ODataExtensionProvider with Type : {0}", new object[] { provider.GetType().FullName });
						ULS.SendTraceTag(1974625U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
						throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataExtensionProviderError"), new object[] { provider.GetType().FullName }), ex);
					}
				}
				ULS.SendTraceTag(1974626U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnection.BeforeSendRequest - AfterReceiveResponse - Completed");
			}
		}

		// Token: 0x06020E31 RID: 134705 RVA: 0x00B64368 File Offset: 0x00B62568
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
					text3 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[] { id, text2, text4 });
					goto IL_0112;
				}
				goto IL_0112;
			case ODataAuthenticationMode.ClientCertificate:
				text3 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[] { id, text2, text });
				goto IL_0112;
			}
			text3 = null;
			IL_0112:
			if (!string.IsNullOrEmpty(text3))
			{
				ULS.SendTraceTag(2101475U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionHelper.GetConnectionGroupName - Connection Name from Authentication Mode : {0}", new object[] { text3 });
			}
			return text3;
		}

		// Token: 0x06020E32 RID: 134706 RVA: 0x00B644B8 File Offset: 0x00B626B8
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
					text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[] { uniqueId, text2, appIdentifier });
				}
			}
			else
			{
				Microsoft.IdentityModel.Claims.Claim nameIdentifierClaim = ODataConnectionHelper.GetNameIdentifierClaim();
				if (nameIdentifierClaim != null && !string.IsNullOrEmpty(nameIdentifierClaim.Value))
				{
					text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[]
					{
						uniqueId,
						text2,
						nameIdentifierClaim.Value.ToString()
					});
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(2101504U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionHelper.GetConnectionGroupName - Connection Name from Claims : {0}", new object[] { text });
			}
			return text;
		}

		// Token: 0x06020E33 RID: 134707 RVA: 0x00B645D4 File Offset: 0x00B627D4
		internal static void SetConnectionGroup(HttpWebRequest webRequest, bool isExtnProviderConfigured, string uniqueLobId, ODataAuthenticationMode authenticationMode)
		{
			ULS.SendTraceTag(2220166U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionHelper - SetConnectionGroup - Enter.");
			string text = null;
			bool flag = authenticationMode == ODataAuthenticationMode.Credentials || authenticationMode == ODataAuthenticationMode.DigestCredentials || authenticationMode == ODataAuthenticationMode.WindowsCredentials || authenticationMode == ODataAuthenticationMode.ClientCertificate || (authenticationMode == ODataAuthenticationMode.Anonymous && isExtnProviderConfigured);
			if (flag)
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
					text = ODataConnectionHelper.GetConnectionGroupName(uniqueLobId, authenticationMode, networkCredential, x509Certificate);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(2220167U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionHelper.SetConnectionGroup - Connection Name : {0}", new object[] { text });
				webRequest.ConnectionGroupName = text;
			}
			ULS.SendTraceTag(2220168U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataConnectionHelper - SetConnectionGroup - Exit.");
		}

		// Token: 0x06020E34 RID: 134708 RVA: 0x00B646A0 File Offset: 0x00B628A0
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

		// Token: 0x06020E35 RID: 134709 RVA: 0x00B646D8 File Offset: 0x00B628D8
		internal static bool IsAppScopedRequest(ILobSystemStruct lobSystemStruct)
		{
			bool flag = false;
			ILobSystem lobSystem = lobSystemStruct as ILobSystem;
			if (lobSystem != null)
			{
				string empty = string.Empty;
				flag = BdcClientUtil.IsAppScopedRequestContext(lobSystem.Catalog, out empty);
			}
			return flag;
		}

		// Token: 0x06020E36 RID: 134710 RVA: 0x00B64708 File Offset: 0x00B62908
		internal static void WriteEmpyRequestBody(IBCSODataRequest odataRequest)
		{
			using (TextWriter textWriter = new StreamWriter(odataRequest.GetStream()))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(string));
				xmlSerializer.Serialize(textWriter, string.Empty);
			}
		}

		// Token: 0x06020E37 RID: 134711 RVA: 0x00B6475C File Offset: 0x00B6295C
		private static Microsoft.IdentityModel.Claims.Claim GetNameIdentifierClaim()
		{
			Microsoft.IdentityModel.Claims.Claim claim = null;
			IClaimsPrincipal claimsPrincipal = Thread.CurrentPrincipal as IClaimsPrincipal;
			if (claimsPrincipal != null && claimsPrincipal.Identities.Count > 0)
			{
				IClaimsIdentity claimsIdentity = claimsPrincipal.Identities[0];
				foreach (Microsoft.IdentityModel.Claims.Claim claim2 in claimsIdentity.Claims)
				{
					if (claim == null && claim2.ClaimType == global::System.IdentityModel.Claims.ClaimTypes.NameIdentifier)
					{
						ULS.SendTraceTag(2101505U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ICP.NameIdentifier: '{0}'", new object[] { claim2.Value });
						claim = claim2;
						break;
					}
				}
			}
			return claim;
		}
	}
}
