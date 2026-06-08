using System;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200379C RID: 14236
	internal sealed class ODataSsoHelper
	{
		// Token: 0x06020F84 RID: 135044 RVA: 0x00B6BC9C File Offset: 0x00B69E9C
		public static ISecureStoreProvider GetSsoProvider(INamedPropertyDictionary namedProperties)
		{
			string ssoProviderTypeName = LobSystemInstancePropertyParser.GetSsoProviderTypeName(namedProperties, "SsoProviderImplementation");
			return ODataSsoHelper.GetSsoProvider(ssoProviderTypeName);
		}

		// Token: 0x06020F85 RID: 135045 RVA: 0x00B6BCBC File Offset: 0x00B69EBC
		public static ISecureStoreProvider GetSsoProvider(string ssoProviderType)
		{
			return LobSystemInstancePropertyParser.GetSsoProvider(ssoProviderType);
		}

		// Token: 0x06020F86 RID: 135046 RVA: 0x00B6BCD4 File Offset: 0x00B69ED4
		public static SecureStoreCredentialCollection GetSecureStoreCredentials(ISecureStoreProvider ssoProvider, string ssoApplicationId)
		{
			SecureStoreCredentialCollection secureStoreCredentialCollection = null;
			using (new SPMonitoredScope(true, "ODataSsoHelper.GetCredentialDetails: ssoProvider.GetRestrictedCredentials: ssoProviderType : " + ssoProvider.GetType(), TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				secureStoreCredentialCollection = ssoProvider.GetRestrictedCredentials(ssoApplicationId);
			}
			return secureStoreCredentialCollection;
		}

		// Token: 0x06020F87 RID: 135047 RVA: 0x00B6BD38 File Offset: 0x00B69F38
		public static void GetCredentialDetails(SecureStoreCredentialCollection secureStoreCredentials, out string username, out string password)
		{
			username = string.Empty;
			password = null;
			SecureString secureString = null;
			SecureString secureString2 = null;
			foreach (ISecureStoreCredential secureStoreCredential in secureStoreCredentials)
			{
				switch (secureStoreCredential.CredentialType)
				{
				case SecureStoreCredentialType.UserName:
				case SecureStoreCredentialType.WindowsUserName:
					secureString = secureStoreCredential.Credential;
					break;
				case SecureStoreCredentialType.Password:
				case SecureStoreCredentialType.WindowsPassword:
					secureString2 = secureStoreCredential.Credential;
					break;
				}
			}
			username = ODataSsoHelper.SecureStringToString(secureString);
			password = ODataSsoHelper.SecureStringToString(secureString2);
		}

		// Token: 0x06020F88 RID: 135048 RVA: 0x00B6BDD4 File Offset: 0x00B69FD4
		private static string SecureStringToString(SecureString inputString)
		{
			string text = string.Empty;
			IntPtr intPtr = IntPtr.Zero;
			if (inputString != null)
			{
				try
				{
					intPtr = Marshal.SecureStringToBSTR(inputString);
					text = Marshal.PtrToStringBSTR(intPtr);
				}
				finally
				{
					Marshal.FreeBSTR(intPtr);
				}
			}
			return text;
		}

		// Token: 0x06020F89 RID: 135049 RVA: 0x00B6BE18 File Offset: 0x00B6A018
		public static void GetCertificateCredentialDetails(SecureStoreCredentialCollection secureStoreCredentials, out X509Certificate2 certificate)
		{
			certificate = null;
			SecureString secureString = null;
			SecureString secureString2 = null;
			foreach (ISecureStoreCredential secureStoreCredential in secureStoreCredentials)
			{
				switch (secureStoreCredential.CredentialType)
				{
				case SecureStoreCredentialType.Certificate:
					secureString = secureStoreCredential.Credential;
					break;
				case SecureStoreCredentialType.CertificatePassword:
					secureString2 = secureStoreCredential.Credential;
					break;
				}
			}
			if (secureString != null)
			{
				if (secureString2 != null)
				{
					certificate = SecureStoreCertificateHelper.ToCertificate(secureString, secureString2, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable | X509KeyStorageFlags.PersistKeySet);
				}
				else
				{
					certificate = SecureStoreCertificateHelper.ToCertificate(secureString);
				}
				if (certificate != null && certificate.HasPrivateKey)
				{
					ODataSsoHelper.SetCertificateSecurity(certificate);
				}
			}
		}

		// Token: 0x06020F8A RID: 135050 RVA: 0x00B6BEBC File Offset: 0x00B6A0BC
		public static NetworkCredential GetCredentials(ODataAuthenticationMode authenticationMode, string username, string password)
		{
			NetworkCredential networkCredential = CredentialCache.DefaultNetworkCredentials;
			if (authenticationMode.Equals(ODataAuthenticationMode.Credentials) || authenticationMode.Equals(ODataAuthenticationMode.WindowsCredentials) || authenticationMode.Equals(ODataAuthenticationMode.DigestCredentials))
			{
				if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
				{
					throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_ODataConnectionManager_SsoUsernameOrPwdNull"));
				}
				if (authenticationMode == ODataAuthenticationMode.Credentials)
				{
					networkCredential = new NetworkCredential(username, password);
				}
				else
				{
					string[] array = username.Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length < 2)
					{
						throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_ODataConnectionManager_BadSsoUsernameCredential"));
					}
					string text = array[1].Trim();
					string text2 = array[0].Trim();
					if (authenticationMode == ODataAuthenticationMode.DigestCredentials)
					{
						networkCredential = new NetworkCredential(username, password, text2);
					}
					else
					{
						networkCredential = new NetworkCredential(text, password, text2);
					}
				}
			}
			return networkCredential;
		}

		// Token: 0x06020F8B RID: 135051 RVA: 0x00B6BF9C File Offset: 0x00B6A19C
		private static void SetCertificateSecurity(X509Certificate2 certificate)
		{
			CryptoKeySecurity cryptoKeySecurity = new CryptoKeySecurity();
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new NTAccount(SPConstants.WorkerProcessGroupName), CryptoKeyRights.FullControl, AccessControlType.Allow));
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
			CertificateManager.SetKeyContainerSecurity(certificate, cryptoKeySecurity);
		}
	}
}
