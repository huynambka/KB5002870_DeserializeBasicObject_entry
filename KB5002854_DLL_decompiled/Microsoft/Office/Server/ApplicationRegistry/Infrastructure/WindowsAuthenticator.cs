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
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class WindowsAuthenticator
{
	private static SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode | SecurityPermissionFlag.ControlPrincipal);

	private IAuthenticatedWork workAfterAuthentication;

	public WindowsAuthenticator(IAuthenticatedWork workAfterAuthentication)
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
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986663u, ULSCat.msoulscat_SPS_BusinessData, "Reverting Windows Impersonation:");
				}
				result = workAfterAuthentication.Execute(args);
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986664u, ULSCat.msoulscat_SPS_BusinessData, "Restoring Windows Impersonation:");
				}
			}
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
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected I4, but got Unknown
		object obj = null;
		string text = null;
		string text2 = null;
		SecureStoreCredentialCollection val = (useSensitiveSsoCreds ? ssoProvider.GetRestrictedCredentials(ssoApplicationId) : ssoProvider.GetCredentials(ssoApplicationId));
		try
		{
			SecureString secureString = null;
			SecureString secureString2 = null;
			if (val != null)
			{
				foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)val)
				{
					if (item == null)
					{
						continue;
					}
					SecureStoreCredentialType credentialType = item.CredentialType;
					switch ((int)credentialType)
					{
					case 0:
					case 5:
						if (secureString == null)
						{
							secureString = item.Credential;
						}
						break;
					case 1:
					case 6:
						if (secureString2 == null)
						{
							secureString2 = item.Credential;
						}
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
			IntPtr ptr = IntPtr.Zero;
			try
			{
				ptr = Marshal.SecureStringToBSTR(secureString);
				text = Marshal.PtrToStringBSTR(ptr);
			}
			finally
			{
				Marshal.FreeBSTR(ptr);
			}
			try
			{
				ptr = Marshal.SecureStringToBSTR(secureString2);
				text2 = Marshal.PtrToStringBSTR(ptr);
			}
			finally
			{
				Marshal.FreeBSTR(ptr);
			}
			if (text == null || text2 == null)
			{
				throw new FormatException(StringResourceManager.GetString((LocStringId)8771));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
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
					if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(946433138u, ULSCat.msoulscat_SPS_BusinessData, "LogonUser failed with Win32Exception: " + ex.ToString());
					}
					throw new AuthenticationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8769)));
				}
				if (!flag)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(946433139u, ULSCat.msoulscat_SPS_BusinessData, "LogonUser failed with Win32 error code " + lastWin32Error);
					}
					throw new AuthenticationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8769)));
				}
				windowsIdentity = new WindowsIdentity(phToken);
				windowsImpersonationContext = windowsIdentity.Impersonate();
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(946433140u, ULSCat.msoulscat_SPS_BusinessData, "Calling Logon User for '" + array[0] + "\\" + array[1] + "'");
				}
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
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986667u, ULSCat.msoulscat_SPS_BusinessData, "Logging off '" + array[1] + "\\" + array[0] + "'");
				}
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
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986668u, ULSCat.msoulscat_SPS_BusinessData, "Reverting Windows Impersonation:");
				}
				object result = ExecuteAfterProtocolTransitionInternal(args, mappedUserPrincipalName);
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986669u, ULSCat.msoulscat_SPS_BusinessData, "Restoring Windows Impersonation:");
				}
				return result;
			}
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
				windowsIdentity = new WindowsIdentity(mappedUserPrincipalName);
				windowsImpersonationContext = windowsIdentity.Impersonate();
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986670u, ULSCat.msoulscat_SPS_BusinessData, "Transitioning Windows Identity to '" + mappedUserPrincipalName + "'");
				}
				return workAfterAuthentication.Execute(args);
			}
			finally
			{
				if (windowsImpersonationContext != null)
				{
					windowsImpersonationContext.Undo();
					windowsImpersonationContext.Dispose();
				}
				windowsIdentity?.Dispose();
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986671u, ULSCat.msoulscat_SPS_BusinessData, "Reverting Windows Identity from '" + mappedUserPrincipalName + "'");
				}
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
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925986672u, ULSCat.msoulscat_SPS_BusinessData, "Delegating current windows identity");
		}
		obj = workAfterAuthentication.Execute(args);
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925986673u, ULSCat.msoulscat_SPS_BusinessData, "Finishing execution with delegated windows identity");
		}
		return obj;
	}
}
