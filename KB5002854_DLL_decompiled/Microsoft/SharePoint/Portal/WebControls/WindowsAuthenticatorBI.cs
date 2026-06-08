using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Authentication;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities.Win32;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class WindowsAuthenticatorBI
{
	private static SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode | SecurityPermissionFlag.ControlPrincipal);

	private IAuthenticatedWorkBI workAfterAuthentication;

	public WindowsAuthenticatorBI(IAuthenticatedWorkBI workAfterAuthentication)
	{
		if (workAfterAuthentication == null)
		{
			throw new ArgumentNullException("workAfterAuthentication");
		}
		this.workAfterAuthentication = workAfterAuthentication;
	}

	public virtual object ExecuteAfterRevertToSelf(object[] args)
	{
		object result = null;
		try
		{
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
			{
				ULS.SendTraceTag(1681483376u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reverting Windows Impersonation:");
				result = workAfterAuthentication.Execute(args);
				ULS.SendTraceTag(1681483377u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Restoring Windows Impersonation:");
			});
		}
		catch
		{
			throw;
		}
		return result;
	}

	public virtual object ExecuteAfterLogonUser(object[] args, ISecureStoreProvider ssoProvider, string ssoApplicationId)
	{
		return ExecuteAfterLogonUser(args, ssoProvider, ssoApplicationId, useSensitiveSsoCreds: true);
	}

	public virtual object ExecuteAfterLogonUser(object[] args, ISecureStoreProvider ssoProvider, string ssoApplicationId, bool useSensitiveSsoCreds)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected I4, but got Unknown
		object obj = null;
		SecureStoreCredentialCollection val = null;
		SecureString secureString = null;
		SecureString secureString2 = null;
		string text = "";
		string text2 = "";
		try
		{
			val = (useSensitiveSsoCreds ? ssoProvider.GetRestrictedCredentials(ssoApplicationId) : ssoProvider.GetCredentials(ssoApplicationId));
			if (val != null)
			{
				foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)val)
				{
					SecureStoreCredentialType credentialType = item.CredentialType;
					switch ((int)credentialType)
					{
					case 0:
					case 5:
						secureString = item.Credential;
						break;
					case 1:
					case 6:
						secureString2 = item.Credential;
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
				throw new FormatException(StringResourceManager.GetString((LocStringId)8771));
			}
			IntPtr zero = IntPtr.Zero;
			zero = Marshal.SecureStringToBSTR(secureString);
			if (zero != IntPtr.Zero)
			{
				text = Marshal.PtrToStringBSTR(zero);
				Marshal.FreeBSTR(zero);
				zero = IntPtr.Zero;
			}
			zero = Marshal.SecureStringToBSTR(secureString2);
			if (zero != IntPtr.Zero)
			{
				text2 = Marshal.PtrToStringBSTR(zero);
				Marshal.FreeBSTR(zero);
				zero = IntPtr.Zero;
			}
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
		if (text == null || text2 == null)
		{
			throw new FormatException(StringResourceManager.GetString((LocStringId)8771));
		}
		string[] array = text.ToString().Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2)
		{
			throw new FormatException(StringResourceManager.GetString((LocStringId)8770));
		}
		try
		{
			WindowsIdentity windowsIdentity = null;
			WindowsImpersonationContext windowsImpersonationContext = null;
			IntPtr phToken = IntPtr.Zero;
			securityPermission.Assert();
			try
			{
				bool flag = false;
				try
				{
					flag = AdvApi.LogonUser(array[1].Trim(), array[0].Trim(), text2, AdvApi.LogonType.ClearText, AdvApi.LogonProvider.Default, out phToken);
				}
				catch (Win32Exception ex)
				{
					ULS.SendTraceTag(1681483378u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "LogonUser failed with Win32Exception: {0}", ex.ToString());
					throw new AuthenticationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8769)));
				}
				if (!flag)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1681483380u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "LogonUser failed with Win32 error code: {0}", lastWin32Error);
					throw new AuthenticationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8769)));
				}
				windowsIdentity = new WindowsIdentity(phToken);
				windowsImpersonationContext = windowsIdentity.Impersonate();
				ULS.SendTraceTag(1681483381u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling Logon User for '{0}\\{1}'", array[0], array[1]);
				return workAfterAuthentication.Execute(args);
			}
			finally
			{
				windowsImpersonationContext?.Dispose();
				if (phToken != IntPtr.Zero)
				{
					Kernel.CloseHandle(phToken);
				}
				CodeAccessPermission.RevertAssert();
				ULS.SendTraceTag(1681483382u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Logging off '{0}\\{1}'", array[0], array[1]);
			}
		}
		catch
		{
			throw;
		}
	}

	public virtual object ExecuteAfterProtocolTransition(object[] args, string mappedUserPrincipalName)
	{
		try
		{
			object result = null;
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
			{
				ULS.SendTraceTag(1681483383u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reverting Windows Impersonation:");
				result = ExecuteAfterProtocolTransitionInternal(args, mappedUserPrincipalName);
				ULS.SendTraceTag(1681483384u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Restoring Windows Impersonation:");
			});
			return result;
		}
		catch
		{
			throw;
		}
	}

	protected virtual object ExecuteAfterProtocolTransitionInternal(object[] args, string mappedUserPrincipalName)
	{
		object obj = null;
		WindowsIdentity windowsIdentity = null;
		WindowsImpersonationContext windowsImpersonationContext = null;
		try
		{
			try
			{
				using (windowsIdentity = new WindowsIdentity(mappedUserPrincipalName))
				{
					windowsImpersonationContext = windowsIdentity.Impersonate();
					ULS.SendTraceTag(1681483385u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Transitioning Windows Identity to '{0}'", mappedUserPrincipalName);
					return workAfterAuthentication.Execute(args);
				}
			}
			finally
			{
				if (windowsImpersonationContext != null)
				{
					windowsImpersonationContext.Undo();
					windowsImpersonationContext.Dispose();
				}
				ULS.SendTraceTag(1681483386u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reverting Windows Identity from '{0}'", mappedUserPrincipalName);
			}
		}
		catch
		{
			throw;
		}
	}

	public virtual object ExecuteAfterConstrainedDelegation(object[] args)
	{
		object obj = null;
		ULS.SendTraceTag(1681483568u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Delegating current windows identity");
		obj = workAfterAuthentication.Execute(args);
		ULS.SendTraceTag(1681483569u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Finishing execution with delegated windows identity");
		return obj;
	}
}
