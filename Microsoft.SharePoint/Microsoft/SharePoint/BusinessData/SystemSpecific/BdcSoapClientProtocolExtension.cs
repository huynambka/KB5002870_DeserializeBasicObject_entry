using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Protocols;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific
{
	// Token: 0x02003756 RID: 14166
	internal class BdcSoapClientProtocolExtension : IBdcSoapHttpClientProtocolExtension
	{
		// Token: 0x06020CE2 RID: 134370 RVA: 0x00B5C0C6 File Offset: 0x00B5A2C6
		static BdcSoapClientProtocolExtension()
		{
			BdcSoapHttpClientProtocol.ExtensionType = typeof(BdcSoapClientProtocolExtension);
			BdcSoapHttpClientProtocol.ThrottledWebResponseType = typeof(ThrottledWebResponse);
		}

		// Token: 0x06020CE3 RID: 134371 RVA: 0x00B5C0FC File Offset: 0x00B5A2FC
		public BdcSoapClientProtocolExtension(BdcSoapHttpClientProtocol service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			if (BdcSoapClientProtocolExtension.InvokeMethodInfo == null || BdcSoapClientProtocolExtension.BeginInvokeMethodInfo == null || BdcSoapClientProtocolExtension.EndInvokeMethodInfo == null || BdcSoapClientProtocolExtension.InvokeAsyncWithoutUserStateMethodInfo == null || BdcSoapClientProtocolExtension.InvokeAsyncWithUserStateMethodInfo == null)
			{
				lock (BdcSoapClientProtocolExtension.syncRoot)
				{
					if (BdcSoapClientProtocolExtension.InvokeMethodInfo == null)
					{
						BdcSoapClientProtocolExtension.InvokeMethodInfo = typeof(SoapHttpClientProtocol).GetMethod("Invoke", BindingFlags.Instance | BindingFlags.NonPublic);
					}
					if (BdcSoapClientProtocolExtension.BeginInvokeMethodInfo == null)
					{
						BdcSoapClientProtocolExtension.BeginInvokeMethodInfo = typeof(SoapHttpClientProtocol).GetMethod("BeginInvoke", BindingFlags.Instance | BindingFlags.NonPublic);
					}
					if (BdcSoapClientProtocolExtension.EndInvokeMethodInfo == null)
					{
						BdcSoapClientProtocolExtension.EndInvokeMethodInfo = typeof(SoapHttpClientProtocol).GetMethod("EndInvoke", BindingFlags.Instance | BindingFlags.NonPublic);
					}
					if (BdcSoapClientProtocolExtension.InvokeAsyncWithoutUserStateMethodInfo == null)
					{
						BdcSoapClientProtocolExtension.InvokeAsyncWithoutUserStateMethodInfo = typeof(SoapHttpClientProtocol).GetMethod("InvokeAsync", BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[]
						{
							typeof(string),
							typeof(object[]),
							typeof(SendOrPostCallback)
						}, null);
					}
					if (BdcSoapClientProtocolExtension.InvokeAsyncWithUserStateMethodInfo == null)
					{
						BdcSoapClientProtocolExtension.InvokeAsyncWithUserStateMethodInfo = typeof(SoapHttpClientProtocol).GetMethod("InvokeAsync", BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[]
						{
							typeof(string),
							typeof(object[]),
							typeof(SendOrPostCallback),
							typeof(object)
						}, null);
					}
				}
			}
			this.service = service;
			if (service.LobSystemInstance != null)
			{
				this.SetConnection(service.LobSystemInstance);
			}
		}

		// Token: 0x06020CE4 RID: 134372 RVA: 0x00B5C2EC File Offset: 0x00B5A4EC
		[SecurityPermission(SecurityAction.Assert, ControlEvidence = true, ControlPolicy = true, UnmanagedCode = true)]
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true, RestrictedMemberAccess = true)]
		public object[] Invoke(string methodName, object[] parameters)
		{
			if (methodName == null)
			{
				throw new ArgumentNullException(methodName);
			}
			object[] array = new object[] { methodName, parameters };
			object[] array2;
			try
			{
				array2 = (object[])BdcSoapClientProtocolExtension.InvokeMethodInfo.Invoke(this.service, array);
			}
			catch (TargetInvocationException ex)
			{
				if (ex.InnerException is InvalidOperationException && ex.InnerException.InnerException != null && ex.InnerException.InnerException is BdcException)
				{
					throw ex.InnerException.InnerException;
				}
				throw ex.InnerException;
			}
			return array2;
		}

		// Token: 0x06020CE5 RID: 134373 RVA: 0x00B5C37C File Offset: 0x00B5A57C
		public IAsyncResult BeginInvoke(string methodName, object[] parameters, AsyncCallback callback, object asyncState)
		{
			if (methodName == null)
			{
				throw new ArgumentNullException(methodName);
			}
			object[] array = new object[] { methodName, parameters, callback, asyncState };
			return (IAsyncResult)BdcSoapClientProtocolExtension.BeginInvokeMethodInfo.Invoke(this.service, array);
		}

		// Token: 0x06020CE6 RID: 134374 RVA: 0x00B5C3C4 File Offset: 0x00B5A5C4
		public object[] EndInvoke(IAsyncResult asyncResult)
		{
			object[] array = new object[] { asyncResult };
			return (object[])BdcSoapClientProtocolExtension.EndInvokeMethodInfo.Invoke(this.service, array);
		}

		// Token: 0x06020CE7 RID: 134375 RVA: 0x00B5C3F4 File Offset: 0x00B5A5F4
		public void InvokeAsync(string methodName, object[] parameters, SendOrPostCallback callback)
		{
			if (methodName == null)
			{
				throw new ArgumentNullException(methodName);
			}
			object[] array = new object[] { methodName, parameters, callback };
			BdcSoapClientProtocolExtension.InvokeAsyncWithoutUserStateMethodInfo.Invoke(this.service, array);
		}

		// Token: 0x06020CE8 RID: 134376 RVA: 0x00B5C430 File Offset: 0x00B5A630
		public void InvokeAsync(string methodName, object[] parameters, SendOrPostCallback callback, object userState)
		{
			if (methodName == null)
			{
				throw new ArgumentNullException(methodName);
			}
			object[] array = new object[] { methodName, parameters, callback, userState };
			BdcSoapClientProtocolExtension.InvokeAsyncWithUserStateMethodInfo.Invoke(this.service, array);
		}

		// Token: 0x06020CE9 RID: 134377 RVA: 0x00B5C474 File Offset: 0x00B5A674
		private void SetConnection(ILobSystemInstance lobSystemInstance)
		{
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			HttpAuthenticationMode webServiceAuthenticationMode = this.GetWebServiceAuthenticationMode(properties);
			ULS.SendTraceTag(1651126902U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using WebService Authentication Mode : {0}", new object[] { webServiceAuthenticationMode });
			ISecureStoreProvider secureStoreProvider = null;
			string text = null;
			if (webServiceAuthenticationMode.Equals(HttpAuthenticationMode.Credentials) || webServiceAuthenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
			{
				secureStoreProvider = this.GetSsoProvider(properties);
				ULS.SendTraceTag(1651126903U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using SsoProvider : {0}", new object[] { secureStoreProvider });
				text = this.GetSsoApplicationId(properties);
				ULS.SendTraceTag(1651126904U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using SsoApplicationId : {0}", new object[] { text });
			}
			if (webServiceAuthenticationMode.Equals(HttpAuthenticationMode.Credentials) || webServiceAuthenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
			{
				ULS.SendTraceTag(1651126905U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Getting credentials from SsoProvider for the application id.");
				string text2 = "";
				string text3 = "";
				using (new SPMonitoredScope("BdcSoapClientProtocolExtension.SetConnection: ssoProvider.GetRestrictedCredentials: ssoProviderType : " + secureStoreProvider.GetType()))
				{
					using (SecureStoreCredentialCollection restrictedCredentials = secureStoreProvider.GetRestrictedCredentials(text))
					{
						SecureString secureString = null;
						SecureString secureString2 = null;
						if (restrictedCredentials != null)
						{
							using (IEnumerator<ISecureStoreCredential> enumerator = restrictedCredentials.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									ISecureStoreCredential secureStoreCredential = enumerator.Current;
									if (secureStoreCredential != null)
									{
										switch (secureStoreCredential.CredentialType)
										{
										case SecureStoreCredentialType.UserName:
										case SecureStoreCredentialType.WindowsUserName:
											if (secureString == null)
											{
												secureString = secureStoreCredential.Credential;
											}
											break;
										case SecureStoreCredentialType.Password:
										case SecureStoreCredentialType.WindowsPassword:
											if (secureString2 == null)
											{
												secureString2 = secureStoreCredential.Credential;
											}
											break;
										}
										if (secureString2 != null && secureString != null)
										{
											break;
										}
									}
								}
								goto IL_01CE;
							}
						}
						ULS.SendTraceTag(1651126906U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "No credentials found for the application id in SSO provider.");
						IL_01CE:
						if (secureString == null || secureString2 == null)
						{
							throw new FormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WebServiceConnectionManager_SsoUsernameOrPwdNull"), new object[0]));
						}
						IntPtr intPtr = (IntPtr)0;
						try
						{
							intPtr = Marshal.SecureStringToBSTR(secureString);
							text2 = Marshal.PtrToStringBSTR(intPtr);
						}
						finally
						{
							Marshal.FreeBSTR(intPtr);
						}
						try
						{
							intPtr = Marshal.SecureStringToBSTR(secureString2);
							text3 = Marshal.PtrToStringBSTR(intPtr);
						}
						finally
						{
							Marshal.FreeBSTR(intPtr);
						}
					}
				}
				if (text2 == null || text3 == null)
				{
					throw new FormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WebServiceConnectionManager_SsoUsernameOrPwdNull"), new object[0]));
				}
				if (webServiceAuthenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
				{
					string[] array = text2.Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
					string text4 = array[1].Trim();
					string text5 = array[0].Trim();
					this.service.Credentials = new NetworkCredential(text4, text3, text5);
					ULS.SendTraceTag(963076920U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting Windows credentials obtained from SSO on super proxy");
				}
				else
				{
					this.service.Credentials = new NetworkCredential(text2, text3);
					ULS.SendTraceTag(963076921U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting Non Windows credentials obtained from SSO on super Proxy");
				}
			}
			else
			{
				BdcSoapClientProtocolExtension.environmentPermission.Assert();
				try
				{
					this.service.Credentials = CredentialCache.DefaultNetworkCredentials;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				ULS.SendTraceTag(963076961U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting Default credentials on WebService Proxy");
			}
			Uri uri = null;
			if (properties.ContainsKey("WebServiceUrlOverride"))
			{
				uri = WebServiceSystemPropertyParser.GetUri(properties, "WebServiceUrlOverride");
			}
			if (uri != null)
			{
				this.service.Url = uri.ToString();
			}
			int? num = null;
			num = this.GetDynamicProxyTimeout(properties);
			if (num != null)
			{
				this.service.Timeout = num.Value;
			}
		}

		// Token: 0x06020CEA RID: 134378 RVA: 0x00B5C8D4 File Offset: 0x00B5AAD4
		protected HttpAuthenticationMode GetWebServiceAuthenticationMode(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			return WebServiceSystemPropertyParser.GetHttpAuthenticationMode(lobSystemInstanceProperties, "WebServiceAuthenticationMode");
		}

		// Token: 0x06020CEB RID: 134379 RVA: 0x00B5C8FC File Offset: 0x00B5AAFC
		protected string GetSsoApplicationId(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			return LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "WebServiceSsoApplicationId");
		}

		// Token: 0x06020CEC RID: 134380 RVA: 0x00B5C918 File Offset: 0x00B5AB18
		protected ISecureStoreProvider GetSsoProvider(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			if (!lobSystemInstanceProperties.ContainsKey("SsoProviderImplementation"))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WebServiceConnectionManager_SsoAppIdMissing"), new object[] { "SsoProviderImplementation" }));
			}
			if (!lobSystemInstanceProperties.ContainsKey("WebServiceSsoApplicationId"))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WebServiceConnectionManager_SsoAppIdMissing"), new object[] { "WebServiceSsoApplicationId" }));
			}
			return LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstanceProperties, "SsoProviderImplementation");
		}

		// Token: 0x06020CED RID: 134381 RVA: 0x00B5C9B8 File Offset: 0x00B5ABB8
		protected int? GetDynamicProxyTimeout(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			int? num = null;
			if (lobSystemInstanceProperties.ContainsKey("WebServiceProxyTimeout"))
			{
				object obj = lobSystemInstanceProperties["WebServiceProxyTimeout"];
				try
				{
					num = new int?(Convert.ToInt32(obj));
				}
				catch (OverflowException ex)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceConnectionManager_cs2"), new object[] { "WebServiceProxyTimeout" }), ex);
				}
				catch (FormatException ex2)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceConnectionManager_cs2"), new object[] { "WebServiceProxyTimeout" }), ex2);
				}
			}
			return num;
		}

		// Token: 0x06020CEE RID: 134382 RVA: 0x00B5CA8C File Offset: 0x00B5AC8C
		private static void GetSsoApplicationCredentials(ISecureStoreProvider ssoProvider, string ssoAppId, bool ouputSecure, out SecureString secureUsername, out SecureString securePassword, out string clearTextUserName, out string clearTextPassword)
		{
			secureUsername = null;
			securePassword = null;
			clearTextUserName = null;
			clearTextPassword = null;
			using (new SPMonitoredScope("BdcSoapClientProtocolExtension.GetSsoApplicationCredentials: ssoProvider.GetRestrictedCredentials: ssoProviderType : " + ssoProvider.GetType()))
			{
				using (SecureStoreCredentialCollection restrictedCredentials = ssoProvider.GetRestrictedCredentials(ssoAppId))
				{
					SecureString secureString = null;
					SecureString secureString2 = null;
					foreach (ISecureStoreCredential secureStoreCredential in restrictedCredentials)
					{
						switch (secureStoreCredential.CredentialType)
						{
						case SecureStoreCredentialType.UserName:
						case SecureStoreCredentialType.WindowsUserName:
							if (secureString == null)
							{
								secureString = secureStoreCredential.Credential;
							}
							break;
						case SecureStoreCredentialType.Password:
						case SecureStoreCredentialType.WindowsPassword:
							if (secureString2 == null)
							{
								secureString2 = secureStoreCredential.Credential;
							}
							break;
						}
						if (secureString2 != null && secureString != null)
						{
							break;
						}
					}
					if (secureString != null && secureString2 != null)
					{
						if (!ouputSecure)
						{
							IntPtr intPtr = (IntPtr)0;
							try
							{
								intPtr = Marshal.SecureStringToBSTR(secureString);
								clearTextUserName = Marshal.PtrToStringBSTR(intPtr);
							}
							finally
							{
								Marshal.FreeBSTR(intPtr);
							}
							try
							{
								intPtr = Marshal.SecureStringToBSTR(secureString2);
								clearTextPassword = Marshal.PtrToStringBSTR(intPtr);
								goto IL_00FE;
							}
							finally
							{
								Marshal.FreeBSTR(intPtr);
							}
						}
						secureUsername = secureString.Copy();
						securePassword = secureString2.Copy();
					}
					IL_00FE:;
				}
			}
		}

		// Token: 0x06020CEF RID: 134383 RVA: 0x00B5CBF4 File Offset: 0x00B5ADF4
		internal static void GetWsdlFetchSsoApplicationCredentials(INamedPropertyDictionary lobSystemProperties, out string username, out string password)
		{
			SecureString secureString = null;
			SecureString secureString2 = null;
			string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemProperties, "WsdlFetchSsoApplicationId");
			ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(lobSystemProperties, "WsdlFetchSsoProviderImplementation");
			BdcSoapClientProtocolExtension.GetSsoApplicationCredentials(ssoProvider, ssoApplicationId, false, out secureString, out secureString2, out username, out password);
			if (username == null || password == null)
			{
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
			}
		}

		// Token: 0x06020CF0 RID: 134384 RVA: 0x00B5CC48 File Offset: 0x00B5AE48
		internal static void GetSecondarySsoApplicationCredentials(INamedPropertyDictionary lobSystemInstanceProperties, out SecureString secureUserName, out SecureString securePassword)
		{
			string text = null;
			string text2 = null;
			string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
			ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstanceProperties, "SsoProviderImplementation");
			BdcSoapClientProtocolExtension.GetSsoApplicationCredentials(ssoProvider, ssoApplicationId, true, out secureUserName, out securePassword, out text, out text2);
			if (secureUserName == null || securePassword == null)
			{
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
			}
		}

		// Token: 0x06020CF1 RID: 134385 RVA: 0x00B5CC9C File Offset: 0x00B5AE9C
		internal static void GetSsoApplicationCredentials(ISecureStoreProvider ssoProvider, string ssoAppId, out string username, out string password)
		{
			SecureString secureString = null;
			SecureString secureString2 = null;
			BdcSoapClientProtocolExtension.GetSsoApplicationCredentials(ssoProvider, ssoAppId, false, out secureString, out secureString2, out username, out password);
		}

		// Token: 0x06020CF2 RID: 134386 RVA: 0x00B5CCBC File Offset: 0x00B5AEBC
		internal static void GetSsoApplicationCredentials(ISecureStoreProvider ssoProvider, string ssoAppId, out SecureString username, out SecureString password)
		{
			string text = null;
			string text2 = null;
			BdcSoapClientProtocolExtension.GetSsoApplicationCredentials(ssoProvider, ssoAppId, true, out username, out password, out text, out text2);
		}

		// Token: 0x0401AAC6 RID: 109254
		private BdcSoapHttpClientProtocol service;

		// Token: 0x0401AAC7 RID: 109255
		private static EnvironmentPermission environmentPermission = new EnvironmentPermission(PermissionState.Unrestricted);

		// Token: 0x0401AAC8 RID: 109256
		private static object syncRoot = new object();

		// Token: 0x0401AAC9 RID: 109257
		private static MethodInfo InvokeMethodInfo;

		// Token: 0x0401AACA RID: 109258
		private static MethodInfo BeginInvokeMethodInfo;

		// Token: 0x0401AACB RID: 109259
		private static MethodInfo EndInvokeMethodInfo;

		// Token: 0x0401AACC RID: 109260
		private static MethodInfo InvokeAsyncWithoutUserStateMethodInfo;

		// Token: 0x0401AACD RID: 109261
		private static MethodInfo InvokeAsyncWithUserStateMethodInfo;
	}
}
