using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Server.Utilities;

[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
internal static class WindowsSecurity
{
	internal static string TranslateUserName(string name, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		string text = null;
		IntPtr ppResult = IntPtr.Zero;
		try
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				try
				{
					using SafeDirectoryServiceHandle hDS = SafeDirectoryServiceHandle.Bind();
					int num = NativeMethods.DsCrackNames(hDS, DS_NAME_FLAGS.DS_NAME_NO_FLAGS, formatOffered, formatDesired, 1, new string[1] { name }, out ppResult);
					if (num != 0)
					{
						throw new Win32Exception(num);
					}
					if (IntPtr.Zero == ppResult)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("TranslateToWindowsNameUnexpectedErorrText"), new object[1] { name }));
					}
					DS_NAME_RESULT dS_NAME_RESULT = (DS_NAME_RESULT)Marshal.PtrToStructure(ppResult, typeof(DS_NAME_RESULT));
					if (dS_NAME_RESULT.cItems != 1)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("CouldNotTranslateToWindowsNameErorrText"), new object[1] { name }));
					}
					IntPtr prItem = dS_NAME_RESULT.prItem;
					DS_NAME_RESULT_ITEM dS_NAME_RESULT_ITEM = (DS_NAME_RESULT_ITEM)Marshal.PtrToStructure(prItem, typeof(DS_NAME_RESULT_ITEM));
					if (dS_NAME_RESULT_ITEM.Status != DS_NAME_ERROR.DS_NAME_NO_ERROR)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("TranslateToWindowsNameErorrText"), new object[2] { name, dS_NAME_RESULT_ITEM.Status }));
					}
					return dS_NAME_RESULT_ITEM.Name;
				}
				finally
				{
					if (ppResult != IntPtr.Zero)
					{
						NativeMethods.DsFreeNameResult(ppResult);
						ppResult = IntPtr.Zero;
					}
				}
			}
		}
		catch
		{
			throw;
		}
	}

	internal static byte[] LookupAccountName(string accountName, out string domainName, out SID_NAME_USE use)
	{
		if (accountName == null || accountName.Length == 0)
		{
			throw new ArgumentNullException("accountName");
		}
		int cbSid = 64;
		int cchReferencedDomainName = 64;
		StringBuilder stringBuilder = new StringBuilder(cchReferencedDomainName);
		IntPtr intPtr = Marshal.AllocHGlobal(cbSid);
		try
		{
			if (!NativeMethods.LookupAccountName(null, accountName, intPtr, ref cbSid, stringBuilder, ref cchReferencedDomainName, out use))
			{
				if (122 != Marshal.GetLastWin32Error())
				{
					throw new Win32Exception();
				}
				if (64 < cbSid)
				{
					intPtr = Marshal.ReAllocHGlobal(intPtr, new IntPtr(cbSid));
				}
				if (64 < cchReferencedDomainName)
				{
					stringBuilder.EnsureCapacity(cchReferencedDomainName);
				}
				if (!NativeMethods.LookupAccountName(null, accountName, intPtr, ref cbSid, stringBuilder, ref cchReferencedDomainName, out use))
				{
					throw new Win32Exception();
				}
			}
			byte[] array = new byte[cbSid];
			Marshal.Copy(intPtr, array, 0, cbSid);
			domainName = stringBuilder.ToString();
			return array;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
	}

	internal static string GetNT4AccountName(string name)
	{
		string text = null;
		if (name == null)
		{
			return null;
		}
		if (0 > name.IndexOf('\\'))
		{
			if (0 > name.IndexOf('@'))
			{
				string domainName = null;
				LookupAccountName(name, out domainName, out var _);
				return domainName + "\\" + name;
			}
			return TranslateUserName(name, DS_NAME_FORMAT.DS_USER_PRINCIPAL_NAME, DS_NAME_FORMAT.DS_NT4_ACCOUNT_NAME);
		}
		return name;
	}

	internal static void LocalGroupAddMember(string groupName, string userName)
	{
		LOCALGROUP_MEMBERS_INFO_3[] array = new LOCALGROUP_MEMBERS_INFO_3[1];
		array[0].lgrmi3_domainandname = userName;
		NET_API_STATUS nET_API_STATUS = NativeMethods.NetLocalGroupAddMembers(null, groupName, 3, array, array.Length);
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success && NET_API_STATUS.ERROR_MEMBER_IN_ALIAS != nET_API_STATUS)
		{
			throw new Win32Exception((int)nET_API_STATUS);
		}
	}

	[SuppressUnmanagedCodeSecurity]
	internal static IntPtr GetUserTokenFromCredentials(string userDomainName, string password)
	{
		return GetUserTokenFromCredentials(userDomainName, password, LogonType.LOGON32_LOGON_BATCH);
	}

	[SuppressUnmanagedCodeSecurity]
	internal static IntPtr GetUserTokenFromCredentials(string userDomainName, string password, LogonType logonType)
	{
		string nT4AccountName = GetNT4AccountName(userDomainName);
		string[] array = nT4AccountName.Split('\\');
		string domain = array[0];
		string userName = array[1];
		IntPtr phToken = IntPtr.Zero;
		if (!NativeMethods.LogonUser(userName, domain, password, logonType, LogonProvider.LOGON32_PROVIDER_DEFAULT, out phToken))
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			Win32Exception ex = new Win32Exception(lastWin32Error);
			ULS.SendExceptionTag(1701929776u, ULSCat.msoulscat_OSRV_General, ex, "LogonUser failed for user '{0}' ({1})", userDomainName, lastWin32Error);
			throw ex;
		}
		return phToken;
	}

	[SuppressUnmanagedCodeSecurity]
	internal static bool ValidateCredentials(string account, string password, bool throwIfInvalid)
	{
		if (account == null)
		{
			throw new ArgumentNullException("account");
		}
		bool flag = false;
		SecurityIdentifier securityIdentifier = null;
		try
		{
			securityIdentifier = (SecurityIdentifier)new NTAccount(account).Translate(typeof(SecurityIdentifier));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701929777u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "AccountIsValid: Translate(typeof(SecurityIdentifier)) failed for account '{0}': {1}", account, ex.ToString());
			if (throwIfInvalid)
			{
				throw new ArgumentException(StringResourceManager.GetString("InvalidCredentialsError"), "account", ex);
			}
		}
		if (null != securityIdentifier && !securityIdentifier.IsWellKnown(WellKnownSidType.NetworkServiceSid) && !securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid) && !securityIdentifier.IsWellKnown(WellKnownSidType.LocalServiceSid))
		{
			GetNT4AccountName(account);
			string text = account;
			string text2 = null;
			int num = account.IndexOf('\\');
			if (0 <= num)
			{
				text2 = account.Substring(0, num);
				text = account.Substring(checked(num + 1));
			}
			IntPtr phToken = IntPtr.Zero;
			try
			{
				flag = NativeMethods.LogonUser(text, text2, password, LogonType.LOGON32_LOGON_NETWORK, LogonProvider.LOGON32_PROVIDER_DEFAULT, out phToken);
				if (!flag)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1701929778u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "AccountIsValid: LogonUser for account '{0}' ('{1}\\{2}') failed with error {3}.", account, text2, text, lastWin32Error);
					if (throwIfInvalid)
					{
						throw new ArgumentException(StringResourceManager.GetString("InvalidCredentialsError"), "account", new Win32Exception(lastWin32Error));
					}
				}
			}
			finally
			{
				if (phToken != IntPtr.Zero && !NativeMethods.CloseHandle(phToken))
				{
					int lastWin32Error2 = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1701929779u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "AccountIsValid: CloseHandle for account '{0}' failed with error {1}", account, lastWin32Error2);
				}
			}
		}
		return flag;
	}

	internal static bool ValidateAccount(NTAccount account, bool throwIfInvalid)
	{
		if (null == account)
		{
			throw new ArgumentNullException("account");
		}
		bool result = false;
		try
		{
			account.Translate(typeof(SecurityIdentifier));
			result = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701929780u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "NTAccount '{0}' could not be translated to a SID. Exception: {1}", account.Value, ex.ToString());
			if (throwIfInvalid)
			{
				throw new ArgumentException(StringResourceManager.GetString("InvalidAccountError"), "account", ex);
			}
		}
		return result;
	}

	internal static void EnsureNTAuthentication(HttpContext context)
	{
		if (!(context.User.Identity is WindowsIdentity))
		{
			context.Response.Clear();
			context.Response.StatusCode = 403;
			context.Response.Flush();
			context.Response.End();
		}
		WindowsIdentity windowsIdentity = (WindowsIdentity)context.User.Identity;
		if (windowsIdentity.IsAnonymous || !windowsIdentity.IsAuthenticated)
		{
			context.Response.Clear();
			context.Response.StatusCode = 401;
			context.Response.Flush();
			context.Response.End();
		}
	}
}
