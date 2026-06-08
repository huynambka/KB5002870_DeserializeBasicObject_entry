using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003784 RID: 14212
	internal static class ODataHybridHelper
	{
		// Token: 0x06020EEE RID: 134894 RVA: 0x00B66738 File Offset: 0x00B64938
		public static Stream InvokeODataService(Stream inputStream, SPContext ctx = null)
		{
			HttpRequest request = HttpContext.Current.Request;
			NameValueCollection headers = request.Headers;
			CultureInfo cultureInfo = ODataHybridHelper.SwitchCulture(headers);
			Guid spoCorrelationId = ODataHybridHelper.GetSpoCorrelationId();
			string spoLobId = ODataHybridHelper.GetSpoLobId();
			Stream stream2;
			try
			{
				ULS.SendTraceTag(2119685U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper::InvokeODataService Enter. SPO CorrelationId - {0}", new object[] { spoCorrelationId.ToString() });
				Stream stream = null;
				using (new SPMonitoredScope(true, "ODataHybridHelper.InvokeODataService - Executing OData Service from On-Prem.", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(1000U)
				}))
				{
					SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
					ODataHybridHeaderProcessor.ValidateODataHeaders(headers);
					string text;
					string text2;
					ODataAuthenticationMode odataAuthenticationMode;
					string text3;
					string text4;
					ODataHybridHeaderProcessor.GetODataServiceInfo(headers, out text, out text2, out odataAuthenticationMode, out text3, out text4);
					string text5;
					if (!ODataHybridHelper.IsUrlInExecuteRemoteLOBAllowlistHosts(text, out text5))
					{
						throw new ODataHybridException(text5);
					}
					ULS.SendTraceTag(2119686U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper::InvokeODataService. Service Uri - {0}. SPO CorrelationId - {1}.", new object[]
					{
						text,
						spoCorrelationId.ToString()
					});
					ULS.SendTraceTag(2119687U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper::InvokeODataService. Http Method - {0}. SPO CorrelationId - {1}.", new object[]
					{
						text2,
						spoCorrelationId.ToString()
					});
					ULS.SendTraceTag(2119688U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper::InvokeODataService. AuthenticationMode - {0}. SPO CorrelationId - {1}.", new object[]
					{
						odataAuthenticationMode,
						spoCorrelationId.ToString()
					});
					HttpWebRequest httpWebRequest;
					if (ctx != null)
					{
						httpWebRequest = SPWebRequest.SafeCreate(new Uri(text), ctx) as HttpWebRequest;
					}
					else
					{
						httpWebRequest = WebRequest.Create(text) as HttpWebRequest;
					}
					httpWebRequest.UserAgent = "Microsoft.Sharepoint";
					httpWebRequest.Method = text2;
					IDictionary<string, string> odataRequestHeaders = ODataHybridHeaderProcessor.GetODataRequestHeaders(headers);
					ODataHybridHelper.SetRequestHeaders(httpWebRequest, odataRequestHeaders);
					if (text2 == "POST" || text2 == "PUT")
					{
						ULS.SendTraceTag(2119689U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper::InvokeODataService - Copying input stream to HttpWebRequest. SPO CorrelationId - {0}", new object[] { spoCorrelationId.ToString() });
						using (Stream requestStream = httpWebRequest.GetRequestStream())
						{
							inputStream.CopyTo(requestStream);
						}
					}
					HttpWebResponse httpWebResponse = null;
					if (odataAuthenticationMode == ODataAuthenticationMode.PassThrough)
					{
						httpWebResponse = ODataHybridHelper.ExecuteThroughC2WTS(httpWebRequest, spoLobId, odataAuthenticationMode, spoCorrelationId);
					}
					else
					{
						try
						{
							ODataHybridHelper.SetRequestAuthentication(httpWebRequest, odataAuthenticationMode, text3, text4, spoCorrelationId);
							httpWebResponse = ODataHybridHelper.ExecuteRequest(httpWebRequest, spoLobId, odataAuthenticationMode, spoCorrelationId);
						}
						catch (ODataHybridException ex)
						{
							if (ex.StatusCode == HttpStatusCode.Unauthorized && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
							{
								ODataHybridHelper.SetCredentialsUriHeader(text3, text4, spoCorrelationId);
							}
							throw;
						}
					}
					using (new SPMonitoredScope(true, "ODataHybridHelper.InvokeODataService - Returning OData Response Stream", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
					{
						new SPExecutionTimeCounter(1000U)
					}))
					{
						if (httpWebResponse != null)
						{
							ODataHybridHeaderProcessor.SetODataResponseHeaders(httpWebResponse.Headers);
							stream = httpWebResponse.GetResponseStream();
						}
					}
					ULS.SendTraceTag(2119690U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper::InvokeODataService Exit. SPO CorrelationId - {0}", new object[] { spoCorrelationId.ToString() });
					stream2 = stream;
				}
			}
			catch (Exception ex2)
			{
				if (ex2 is ODataHybridException)
				{
					throw;
				}
				throw new ODataHybridException(ex2);
			}
			finally
			{
				ODataHybridHelper.RestoreCulture(cultureInfo);
			}
			return stream2;
		}

		// Token: 0x06020EEF RID: 134895 RVA: 0x00B66B18 File Offset: 0x00B64D18
		private static HttpWebResponse ExecuteThroughC2WTS(HttpWebRequest webRequest, string uniqueLobId, ODataAuthenticationMode authenticationMode, Guid correlationId)
		{
			ULS.SendTraceTag(2119691U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - ExecuteThroughC2WTS - Enter. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
			HttpWebResponse httpWebResponse = null;
			WindowsIdentity windowsIdentity = null;
			using (new SPMonitoredScope(true, "ODataHybridHelper.ExecuteThroughC2WTS - Getting the Claims to Windows Token from C2WTS Service.", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				try
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						windowsIdentity = SPSecurityContext.GetWindowsIdentity();
					});
				}
				catch (Exception ex)
				{
					string @string = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_C2WTSFailed");
					ULS.SendTraceTag(2119692U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "ODataHybridHelper - ExecuteThroughC2WTS - {0}. SPO CorrelationId - {1}", new object[]
					{
						@string,
						correlationId.ToString()
					});
					throw new ODataHybridException(@string, ex);
				}
			}
			if (windowsIdentity == null)
			{
				string string2 = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_C2WTSFailed");
				ULS.SendTraceTag(2119693U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "ODataHybridHelper - ExecuteThroughC2WTS - {0}. SPO CorrelationId - {1}", new object[]
				{
					string2,
					correlationId.ToString()
				});
				throw new ODataHybridException(string2);
			}
			try
			{
				using (windowsIdentity.Impersonate())
				{
					webRequest.Credentials = CredentialCache.DefaultNetworkCredentials;
					httpWebResponse = ODataHybridHelper.ExecuteRequest(webRequest, uniqueLobId, authenticationMode, correlationId);
				}
			}
			finally
			{
				windowsIdentity.Dispose();
			}
			ULS.SendTraceTag(2119694U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - ExecuteThroughC2WTS - Exit. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
			return httpWebResponse;
		}

		// Token: 0x06020EF0 RID: 134896 RVA: 0x00B66D08 File Offset: 0x00B64F08
		private static HttpWebResponse ExecuteRequest(HttpWebRequest webRequest, string uniqueLobId, ODataAuthenticationMode authenticationMode, Guid correlationId)
		{
			ULS.SendTraceTag(2119695U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - ExecuteRequest - Enter. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
			ODataExtensionProvider odataExtensionProvider = ODataHybridHelper.GetODataExtensionProvider();
			ODataHybridHelper.BeforeSendRequest(odataExtensionProvider, webRequest, correlationId);
			ODataConnectionHelper.SetConnectionGroup(webRequest, odataExtensionProvider != null, uniqueLobId, authenticationMode);
			HttpWebResponse httpWebResponse = null;
			using (new SPMonitoredScope(true, "ODataHybridHelper.ExecuteRequest - Executing OData Service for Uri : " + webRequest.RequestUri.OriginalString, TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				ODataConnectionHelper.AddConnectionGroup(webRequest);
				try
				{
					httpWebResponse = webRequest.GetResponse() as HttpWebResponse;
				}
				catch (ProtocolViolationException ex)
				{
					ODataHybridHelper.AfterReceiveResponse(odataExtensionProvider, httpWebResponse, correlationId);
					ULS.SendTraceTag(2119696U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Exception in invoking the OData service from On-Premise. Protocol Violation Exception : {0}. SPO CorrelationId - {1}", new object[]
					{
						ex.ToString(),
						correlationId.ToString()
					});
					throw new ODataHybridException(ex);
				}
				catch (WebException ex2)
				{
					ULS.SendTraceTag(2119697U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in invoking the OData service from On-Premise. : {0}. SPO CorrelationId - {1}", new object[]
					{
						ex2.ToString(),
						correlationId.ToString()
					});
					HttpWebResponse httpWebResponse2 = ex2.Response as HttpWebResponse;
					ODataHybridHelper.AfterReceiveResponse(odataExtensionProvider, httpWebResponse2, correlationId);
					if (httpWebResponse2 != null)
					{
						ULS.SendTraceTag(2119698U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web Exception Status : {0}. SPO CorrelationId - {1}", new object[] { httpWebResponse2.StatusCode, correlationId });
						ULS.SendTraceTag(2119699U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web Exception Description : {0}. SPO CorrelationId - {1}", new object[] { httpWebResponse2.StatusDescription, correlationId });
						string text = string.Empty;
						if (httpWebResponse2.StatusCode == HttpStatusCode.Unauthorized)
						{
							text = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_AuthenticationError");
							ULS.SendTraceTag(2119700U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in invoking the OData service from On-Premise. {0}. {1}. SPO CorrelationId - {2}", new object[]
							{
								text,
								ex2.ToString(),
								correlationId
							});
						}
						else if (httpWebResponse2.StatusCode == HttpStatusCode.NotFound)
						{
							text = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_cs2");
							ULS.SendTraceTag(2119701U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error in invoking the OData service from On-Premise. {0}. {1}. SPO CorrelationId - {2}", new object[]
							{
								text,
								ex2.ToString(),
								correlationId
							});
						}
						string text2 = ODataConnectionHelper.TryGetODataError(httpWebResponse2);
						if (!string.IsNullOrEmpty(text2))
						{
							string @string = Resources.ResourceManager.GetString("ApplicationRegistry_MessageExternalSystem");
							string text3 = string.Format(CultureInfo.CurrentCulture, @string, new object[] { text2 });
							text = string.Format(CultureInfo.CurrentCulture, "{0} {1}", new object[] { text, text3 });
						}
						text = (string.IsNullOrWhiteSpace(text) ? ex2.Message : text);
						ULS.SendTraceTag(2626716U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in invoking the OData service : {0}. SPO CorrelationId - {1}", new object[] { text, correlationId });
						throw new ODataHybridException(text, httpWebResponse2.StatusCode);
					}
					ULS.SendTraceTag(2119703U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in invoking the OData service : {0}. SPO CorrelationId - {1}", new object[]
					{
						ex2.ToString(),
						correlationId
					});
					throw new ODataHybridException(ex2);
				}
				catch (InvalidOperationException ex3)
				{
					ODataHybridHelper.AfterReceiveResponse(odataExtensionProvider, httpWebResponse, correlationId);
					ULS.SendTraceTag(2119704U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Exception in invoking the OData service from On-Premise. : {0}. SPO CorrelationId - {1}", new object[] { ex3, correlationId });
					throw new ODataHybridException(ex3);
				}
			}
			ODataHybridHelper.AfterReceiveResponse(odataExtensionProvider, httpWebResponse, correlationId);
			ULS.SendTraceTag(2119705U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - ExecuteRequest - Exit. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
			return httpWebResponse;
		}

		// Token: 0x06020EF1 RID: 134897 RVA: 0x00B6716C File Offset: 0x00B6536C
		private static void BeforeSendRequest(ODataExtensionProvider provider, HttpWebRequest webRequest, Guid correlationId)
		{
			ULS.SendTraceTag(2119706U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - BeforeSendRequest - Enter. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
			try
			{
				ODataConnectionHelper.BeforeSendRequest(provider, webRequest);
			}
			catch (CannotConnectException ex)
			{
				ULS.SendTraceTag(2119707U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in invoking the ODataExtensionHandler-BeforeSendRequest from On-Premise. SPO CorrelationId - {0}", new object[] { correlationId });
				ULS.SendTraceTag(1942606U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception Details : {0}", new object[] { ex });
				throw new ODataHybridException(ex);
			}
			ULS.SendTraceTag(2119708U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - BeforeSendRequest - Exit. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
		}

		// Token: 0x06020EF2 RID: 134898 RVA: 0x00B67244 File Offset: 0x00B65444
		private static void AfterReceiveResponse(ODataExtensionProvider provider, HttpWebResponse webResponse, Guid correlationId)
		{
			ULS.SendTraceTag(2119709U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - AfterReceiveResponse - Enter. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
			try
			{
				ODataConnectionHelper.AfterReceiveResponse(provider, webResponse);
			}
			catch (CannotConnectException ex)
			{
				ULS.SendTraceTag(2119710U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in invoking the ODataExtensionHandler-AfterReceiveResponse from On-Premise. SPO CorrelationId - {0}", new object[] { correlationId });
				ULS.SendTraceTag(1942608U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception Details : {0}", new object[] { ex });
				throw new ODataHybridException(ex);
			}
			ULS.SendTraceTag(2119711U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - AfterReceiveResponse - Exit. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
		}

		// Token: 0x06020EF3 RID: 134899 RVA: 0x00B6731C File Offset: 0x00B6551C
		private static ODataExtensionProvider GetODataExtensionProvider()
		{
			ULS.SendTraceTag(2119712U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - GetODataExtensionProvider - Enter.");
			ODataExtensionProvider odataExtensionProvider = null;
			HttpRequest request = HttpContext.Current.Request;
			NameValueCollection headers = request.Headers;
			IDictionary<string, string> odataExtensionProperties = ODataHybridHeaderProcessor.GetODataExtensionProperties(headers, "BCSExtensionLob-");
			if (odataExtensionProperties != null && odataExtensionProperties.Count > 0 && odataExtensionProperties.ContainsKey("ODataExtensionProvider"))
			{
				string text = odataExtensionProperties["ODataExtensionProvider"];
				odataExtensionProvider = ODataSystemPropertyParser.GetODataExtensionProvider(text);
				if (odataExtensionProvider != null)
				{
					IDictionary<string, string> odataExtensionProperties2 = ODataHybridHeaderProcessor.GetODataExtensionProperties(headers, "BCSExtensionLsi-");
					odataExtensionProvider.Initialize(ODataHybridHelper.GetProperties(odataExtensionProperties), ODataHybridHelper.GetProperties(odataExtensionProperties2));
				}
			}
			ULS.SendTraceTag(2119713U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - GetODataExtensionProvider - Exit.");
			return odataExtensionProvider;
		}

		// Token: 0x06020EF4 RID: 134900 RVA: 0x00B673C8 File Offset: 0x00B655C8
		internal static INamedPropertyDictionary GetProperties(IDictionary<string, string> inputProps)
		{
			NamedPropertyDictionary namedPropertyDictionary = new NamedPropertyDictionary();
			foreach (string text in inputProps.Keys)
			{
				namedPropertyDictionary.Set(text, inputProps[text]);
			}
			return namedPropertyDictionary;
		}

		// Token: 0x06020EF5 RID: 134901 RVA: 0x00B67424 File Offset: 0x00B65624
		private static void SetRequestAuthentication(HttpWebRequest webRequest, ODataAuthenticationMode authenticationMode, string ssoApplicationId, string ssoProviderImplId, Guid correlationId)
		{
			ULS.SendTraceTag(2119714U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - SetRequestAuthentication - Enter. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
			switch (authenticationMode)
			{
			case ODataAuthenticationMode.Credentials:
			case ODataAuthenticationMode.WindowsCredentials:
			case ODataAuthenticationMode.DigestCredentials:
			case ODataAuthenticationMode.ClientCertificate:
				ULS.SendTraceTag(1376928U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ODataHybridHelper::SetRequestAuthentication - Sso Provider Implementation Id is : {0}", new object[] { ssoProviderImplId });
				ULS.SendTraceTag(1376929U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ODataHybridHelper::SetRequestAuthentication - Sso Application Id is : {0}", new object[] { ssoApplicationId });
				if (string.IsNullOrEmpty(ssoApplicationId) || string.IsNullOrEmpty(ssoProviderImplId))
				{
					string @string = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_IncorrectSsoDetails");
					string text = string.Format(CultureInfo.CurrentCulture, "{0}. SPO CorrelationId - {1}", new object[] { @string, correlationId });
					ULS.SendTraceTag(2119715U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text);
					throw new ODataHybridException(@string);
				}
				using (new SPMonitoredScope(true, "ODataHybridHelper.SetRequestAuthentication - Getting the Authentication Credentials from On-Premise Secure Store with SecureStoreID = " + ssoApplicationId, TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(1000U)
				}))
				{
					ULS.SendTraceTag(1442369U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, ", Getting the Authentication Credentials from On-Premise Secure Store with SecureStoreID : {0} and Secure Store Implementation Id : {1}", new object[] { ssoApplicationId, ssoProviderImplId });
					ISecureStoreProvider ssoProvider = ODataSsoHelper.GetSsoProvider(ssoProviderImplId);
					SecureStoreCredentialCollection secureStoreCredentialCollection = null;
					try
					{
						secureStoreCredentialCollection = ODataSsoHelper.GetSecureStoreCredentials(ssoProvider, ssoApplicationId);
						string text2 = null;
						string text3 = null;
						ODataSsoHelper.GetCredentialDetails(secureStoreCredentialCollection, out text2, out text3);
						if (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(text3))
						{
							webRequest.Credentials = ODataSsoHelper.GetCredentials(authenticationMode, text2, text3);
						}
						X509Certificate2 x509Certificate = null;
						ODataSsoHelper.GetCertificateCredentialDetails(secureStoreCredentialCollection, out x509Certificate);
						if (x509Certificate != null)
						{
							webRequest.ClientCertificates.Add(x509Certificate);
						}
					}
					catch (SecureStoreCredentialsNotFoundException ex)
					{
						string string2 = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_AuthenticationError");
						string text4 = string.Format(CultureInfo.CurrentCulture, string2, new object[] { ssoApplicationId });
						ULS.SendTraceTag(2119744U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception getting the Credentials for the user in On-Premise : {0}. SPO CorrelationId - {1}", new object[]
						{
							ex.ToString(),
							correlationId
						});
						throw new ODataHybridException(text4, HttpStatusCode.Unauthorized);
					}
					catch (SecureStoreTargetApplicationNotFoundException ex2)
					{
						ULS.SendTraceTag(2101507U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Missing Secure Store Credentials : {0}", new object[] { ex2.ToString() });
						throw new ODataHybridException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Missing_SecureStoreTargetApplication"), new object[] { ex2.TargetApplicationId }), ex2);
					}
					finally
					{
						if (secureStoreCredentialCollection != null)
						{
							secureStoreCredentialCollection.Dispose();
						}
					}
				}
				break;
			case ODataAuthenticationMode.Anonymous:
				webRequest.Credentials = null;
				break;
			}
			ULS.SendTraceTag(2119745U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - SetRequestAuthentication - Exit. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
		}

		// Token: 0x06020EF6 RID: 134902 RVA: 0x00B67784 File Offset: 0x00B65984
		private static void SetRequestHeaders(HttpWebRequest webRequest, IDictionary<string, string> headers)
		{
			ULS.SendTraceTag(2119746U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - SetRequestHeaders - Enter.");
			if (headers != null && headers.Count > 0)
			{
				foreach (string text in headers.Keys)
				{
					string text2;
					if ((text2 = text) != null)
					{
						if (text2 == "Accept")
						{
							webRequest.Accept = headers[text];
							continue;
						}
						if (text2 == "Content-Type")
						{
							webRequest.ContentType = headers[text];
							continue;
						}
					}
					webRequest.Headers[text] = headers[text];
				}
			}
			ULS.SendTraceTag(2119747U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - SetRequestHeaders - Exit.");
		}

		// Token: 0x06020EF7 RID: 134903 RVA: 0x00B67858 File Offset: 0x00B65A58
		private static void SetCredentialsUriHeader(string ssoApplicationId, string ssoProviderImplId, Guid correlationId)
		{
			ULS.SendTraceTag(2119748U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - SetCredentialsUriHeader - Enter. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
			ISecureStoreProvider ssoProvider = ODataSsoHelper.GetSsoProvider(ssoProviderImplId);
			ISecureStoreProviderExtended secureStoreProviderExtended = ssoProvider as ISecureStoreProviderExtended;
			bool flag = true;
			if (secureStoreProviderExtended != null)
			{
				ITargetApplicationDefinition targetApplication = secureStoreProviderExtended.GetTargetApplication(ssoApplicationId);
				if (targetApplication == null || (targetApplication.Type & TargetApplicationType.Group) != TargetApplicationType.Individual)
				{
					flag = false;
				}
			}
			ICredentialEntry credentialEntry = ssoProvider as ICredentialEntry;
			if (flag && credentialEntry != null)
			{
				Uri uri = null;
				try
				{
					using (new SPMonitoredScope(true, "ODataHybridHelper.SetCredentialsUriHeader: ssoProviderType.GetCredentialManagementUrl: ssoProviderType : " + ssoProvider.GetType(), TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
					{
						new SPExecutionTimeCounter(1000U)
					}))
					{
						uri = credentialEntry.GetCredentialManagementUrl(ssoApplicationId);
					}
				}
				catch (SecureStoreException)
				{
				}
				if (uri != null)
				{
					AuthenticationException ex = new AuthenticationException(string.Empty, null, uri);
					string fullCredentialsUrl = BdcClientUtil.GetFullCredentialsUrl(ex);
					if (!string.IsNullOrEmpty(fullCredentialsUrl))
					{
						ULS.SendTraceTag(2119749U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ODataHybridHelper - SetCredentialsUriHeader - Credential Management Uri : {0}. SPO CorrelationId - {1}", new object[]
						{
							fullCredentialsUrl,
							correlationId.ToString()
						});
						HttpResponse response = HttpContext.Current.Response;
						ODataHybridHeaderProcessor.SetCredentialsManagementUri(response.Headers, fullCredentialsUrl);
					}
				}
			}
			ULS.SendTraceTag(2119750U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - SetCredentialsUriHeader - Exit. SPO CorrelationId - {0}.", new object[] { correlationId.ToString() });
		}

		// Token: 0x06020EF8 RID: 134904 RVA: 0x00B679F0 File Offset: 0x00B65BF0
		private static CultureInfo SwitchCulture(NameValueCollection headers)
		{
			ULS.SendTraceTag(2119751U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - SwitchCulture - Enter.");
			CultureInfo cultureInfo = null;
			try
			{
				string cultureName = ODataHybridHelper.GetCultureName(headers);
				if (!string.IsNullOrEmpty(cultureName))
				{
					CultureInfo cultureInfo2 = CultureInfo.GetCultureInfo(cultureName);
					cultureInfo = CultureInfo.CurrentCulture;
					Thread.CurrentThread.CurrentCulture = cultureInfo2;
				}
			}
			catch (CultureNotFoundException ex)
			{
				ULS.SendTraceTag(1974627U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ODataHybridHelper::InvokeODataService - GetCultureInfo for culture : {0} threw exception.");
				ULS.SendTraceTag(1974656U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ODataHybridHelper::InvokeODataService - Exception Details : {0}.", new object[] { ex.ToString() });
			}
			ULS.SendTraceTag(2119752U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - SwitchCulture - Exit.");
			return cultureInfo;
		}

		// Token: 0x06020EF9 RID: 134905 RVA: 0x00B67AA8 File Offset: 0x00B65CA8
		private static void RestoreCulture(CultureInfo oldCulture)
		{
			ULS.SendTraceTag(2119753U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - RestoreCulture - Enter.");
			if (oldCulture != null)
			{
				Thread.CurrentThread.CurrentCulture = oldCulture;
			}
			ULS.SendTraceTag(2119754U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - RestoreCulture - Exit.");
		}

		// Token: 0x06020EFA RID: 134906 RVA: 0x00B67AE4 File Offset: 0x00B65CE4
		private static string GetCultureName(NameValueCollection headers)
		{
			ULS.SendTraceTag(2119755U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - GetCultureName - Enter.");
			string text = string.Empty;
			List<string> list = new List<string>(headers.AllKeys);
			if (list.Contains("BCSOData-CultureInfo", StringComparer.OrdinalIgnoreCase))
			{
				text = headers["BCSOData-CultureInfo"];
			}
			ULS.SendTraceTag(2119756U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper - GetCultureName - Exit.");
			return text;
		}

		// Token: 0x06020EFB RID: 134907 RVA: 0x00B67B50 File Offset: 0x00B65D50
		private static Guid GetSpoCorrelationId()
		{
			HttpRequest request = HttpContext.Current.Request;
			NameValueCollection headers = request.Headers;
			string odataHeaderValue = ODataHybridHeaderProcessor.GetODataHeaderValue(headers, "SPActivityId");
			Guid empty = Guid.Empty;
			Guid.TryParse(odataHeaderValue, out empty);
			return empty;
		}

		// Token: 0x06020EFC RID: 134908 RVA: 0x00B67B8C File Offset: 0x00B65D8C
		private static string GetSpoLobId()
		{
			HttpRequest request = HttpContext.Current.Request;
			NameValueCollection headers = request.Headers;
			return ODataHybridHeaderProcessor.GetODataHeaderValue(headers, "SPLobId");
		}

		// Token: 0x06020EFD RID: 134909 RVA: 0x00B67BB8 File Offset: 0x00B65DB8
		private static bool IsUrlInExecuteRemoteLOBAllowlistHosts(string strUrl, out string msg)
		{
			msg = string.Empty;
			if (string.IsNullOrWhiteSpace(strUrl))
			{
				msg = "Service Uri is empty";
				ULS.SendTraceTag(504373771U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ODataHybridHelper::InvokeODataService. Service Uri is empty");
				return false;
			}
			Uri uri;
			try
			{
				uri = new Uri(strUrl);
			}
			catch
			{
				msg = string.Format("Failed to Parse Service Uri {0}", strUrl);
				ULS.SendTraceTag(504373770U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ODataHybridHelper::InvokeODataService. Failed to Parse Service Uri {0}", new object[] { strUrl });
				return false;
			}
			if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) && !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
			{
				msg = "Only http and https URLs are allowed";
				ULS.SendTraceTag(504366435U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ODataHybridHelper::InvokeODataService. Only http and https URLs are allowed");
				return false;
			}
			string host = uri.Host;
			if (SPFarm.Local.ContainsGenericAllowedListValue(SPFarm.ExecuteRemoteLOBAllowlistHosts, host))
			{
				ULS.SendTraceTag(504373769U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper::InvokeODataService. Host found in ExecuteRemoteLOBAllowlistHosts");
				return true;
			}
			ULS.SendTraceTag(504366289U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataHybridHelper::InvokeODataService. Host = {0} not found in ExecuteRemoteLOBAllowlistHosts, add host in ExecuteRemoteLOBAllowlistHosts via SPFarm.Local.AddGenericAllowedListValue", new object[] { host });
			msg = string.Format("Host = {0} not found in ExecuteRemoteLOBAllowlistHosts, Please contact admin", host);
			ULS.SendTraceTag(504373768U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ODataHybridHelper::InvokeODataService. Host = {0} not found in ExecuteRemoteLOBAllowlistHosts", new object[] { host });
			return false;
		}
	}
}
