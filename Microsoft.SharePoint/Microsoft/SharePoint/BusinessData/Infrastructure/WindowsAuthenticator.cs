using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Authentication;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Win32;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003630 RID: 13872
	internal class WindowsAuthenticator
	{
		// Token: 0x06020397 RID: 131991 RVA: 0x00B2AE18 File Offset: 0x00B29018
		public WindowsAuthenticator(IAuthenticatedWork workAfterAuthentication)
		{
			if (workAfterAuthentication == null)
			{
				throw new ArgumentNullException("workAfterAuthentication");
			}
			this.workAfterAuthentication = workAfterAuthentication;
		}

		// Token: 0x06020398 RID: 131992 RVA: 0x00B2AE98 File Offset: 0x00B29098
		public virtual object ExecuteAfterRevertToSelf(object[] args)
		{
			object result = null;
			try
			{
				Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
				{
					ULS.SendTraceTag(1664645734U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reverting Windows Impersonation:");
					result = this.workAfterAuthentication.Execute(args);
					ULS.SendTraceTag(1664645735U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Restoring Windows Impersonation:");
				});
			}
			catch
			{
				throw;
			}
			return result;
		}

		// Token: 0x06020399 RID: 131993 RVA: 0x00B2AEF4 File Offset: 0x00B290F4
		public virtual object ExecuteAfterLogonUser(object[] args, ISecureStoreProvider ssoProvider, string ssoApplicationId)
		{
			return this.ExecuteAfterLogonUser(args, ssoProvider, ssoApplicationId, true);
		}

		// Token: 0x0602039A RID: 131994 RVA: 0x00B2AF00 File Offset: 0x00B29100
		public virtual object ExecuteAfterLogonUser(object[] args, ISecureStoreProvider ssoProvider, string ssoApplicationId, bool useSensitiveSsoCreds)
		{
			object obj = null;
			SecureStoreCredentialCollection secureStoreCredentialCollection = null;
			SecureString secureString = null;
			SecureString secureString2 = null;
			string text = "";
			string text2 = "";
			try
			{
				using (new SPMonitoredScope("WindowsAuthenticator.ExecuteAfterLogonUser: ssoProvider.GetRestrictedCredentials: ssoProviderType : " + ssoProvider.GetType()))
				{
					secureStoreCredentialCollection = (useSensitiveSsoCreds ? ssoProvider.GetRestrictedCredentials(ssoApplicationId) : ssoProvider.GetCredentials(ssoApplicationId));
				}
				if (secureStoreCredentialCollection != null)
				{
					foreach (ISecureStoreCredential secureStoreCredential in secureStoreCredentialCollection)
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
						if (secureString2 != null && secureString != null)
						{
							break;
						}
					}
				}
				if (secureString == null || secureString2 == null)
				{
					throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WindowsAuthenticator_SsoUsernameOrPwdNull"));
				}
				IntPtr intPtr = IntPtr.Zero;
				intPtr = Marshal.SecureStringToBSTR(secureString);
				if (intPtr != IntPtr.Zero)
				{
					text = Marshal.PtrToStringBSTR(intPtr);
					Marshal.FreeBSTR(intPtr);
					intPtr = IntPtr.Zero;
				}
				intPtr = Marshal.SecureStringToBSTR(secureString2);
				if (intPtr != IntPtr.Zero)
				{
					text2 = Marshal.PtrToStringBSTR(intPtr);
					Marshal.FreeBSTR(intPtr);
					intPtr = IntPtr.Zero;
				}
			}
			finally
			{
				if (secureStoreCredentialCollection != null)
				{
					secureStoreCredentialCollection.Dispose();
				}
			}
			if (text == null || text2 == null)
			{
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WindowsAuthenticator_SsoUsernameOrPwdNull"));
			}
			string[] array = text.ToString().Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 2)
			{
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WindowsAuthenticator_SsoUsernameFormatNotDomainUser"));
			}
			try
			{
				WindowsImpersonationContext windowsImpersonationContext = null;
				IntPtr zero = IntPtr.Zero;
				WindowsAuthenticator.securityPermission.Assert();
				try
				{
					bool flag = false;
					try
					{
						flag = AdvApi.LogonUser(array[1].Trim(), array[0].Trim(), text2, AdvApi.LogonType.ClearText, AdvApi.LogonProvider.Default, out zero);
					}
					catch (Win32Exception ex)
					{
						ULS.SendTraceTag(1664645736U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "LogonUser failed with Win32Exception: {0}", new object[] { ex.ToString() });
						throw new AuthenticationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WindowsAuthenticator_LogonUserFailure"), new object[0]));
					}
					if (!flag)
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						ULS.SendTraceTag(1664645737U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "LogonUser failed with Win32 error code: {0}", new object[] { lastWin32Error });
						throw new AuthenticationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WindowsAuthenticator_LogonUserFailure"), new object[0]));
					}
					WindowsIdentity windowsIdentity = new WindowsIdentity(zero);
					windowsImpersonationContext = windowsIdentity.Impersonate();
					ULS.SendTraceTag(1664645738U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling Logon User for '{0}\\{1}'", new object[]
					{
						array[0],
						array[1]
					});
					obj = this.workAfterAuthentication.Execute(args);
				}
				finally
				{
					if (windowsImpersonationContext != null)
					{
						windowsImpersonationContext.Dispose();
					}
					if (zero != IntPtr.Zero)
					{
						Kernel.CloseHandle(zero);
					}
					CodeAccessPermission.RevertAssert();
					ULS.SendTraceTag(1664645739U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Logging off '{0}\\{1}'", new object[]
					{
						array[0],
						array[1]
					});
				}
			}
			catch
			{
				throw;
			}
			return obj;
		}

		// Token: 0x0602039B RID: 131995 RVA: 0x00B2B354 File Offset: 0x00B29554
		public virtual object ExecuteAfterProtocolTransition(object[] args, string mappedUserPrincipalName)
		{
			object result2;
			try
			{
				object result = null;
				Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
				{
					ULS.SendTraceTag(1664645740U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reverting Windows Impersonation:");
					result = this.ExecuteAfterProtocolTransitionInternal(args, mappedUserPrincipalName);
					ULS.SendTraceTag(1664645741U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Restoring Windows Impersonation:");
				});
				result2 = result;
			}
			catch
			{
				throw;
			}
			return result2;
		}

		// Token: 0x0602039C RID: 131996 RVA: 0x00B2B3C0 File Offset: 0x00B295C0
		protected virtual object ExecuteAfterProtocolTransitionInternal(object[] args, string mappedUserPrincipalName)
		{
			object obj = null;
			WindowsImpersonationContext windowsImpersonationContext = null;
			try
			{
				try
				{
					WindowsIdentity windowsIdentity2;
					WindowsIdentity windowsIdentity = (windowsIdentity2 = new WindowsIdentity(mappedUserPrincipalName));
					try
					{
						windowsImpersonationContext = windowsIdentity.Impersonate();
						ULS.SendTraceTag(1664645742U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Transitioning Windows Identity to '{0}'", new object[] { mappedUserPrincipalName });
						obj = this.workAfterAuthentication.Execute(args);
					}
					finally
					{
						if (windowsIdentity2 != null)
						{
							((IDisposable)windowsIdentity2).Dispose();
						}
					}
				}
				finally
				{
					if (windowsImpersonationContext != null)
					{
						windowsImpersonationContext.Undo();
						windowsImpersonationContext.Dispose();
					}
					ULS.SendTraceTag(1664645743U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reverting Windows Identity from '{0}'", new object[] { mappedUserPrincipalName });
				}
			}
			catch
			{
				throw;
			}
			return obj;
		}

		// Token: 0x0602039D RID: 131997 RVA: 0x00B2B488 File Offset: 0x00B29688
		public virtual object ExecuteAfterConstrainedDelegation(object[] args)
		{
			ULS.SendTraceTag(1664645744U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Delegating current windows identity");
			object obj = this.workAfterAuthentication.Execute(args);
			ULS.SendTraceTag(1664645745U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Finishing execution with delegated windows identity");
			return obj;
		}

		// Token: 0x0401A54E RID: 107854
		private static SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode | SecurityPermissionFlag.ControlPrincipal);

		// Token: 0x0401A54F RID: 107855
		private IAuthenticatedWork workAfterAuthentication;
	}
}
