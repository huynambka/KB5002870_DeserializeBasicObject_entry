using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration.Claims;

internal sealed class SPWindowsTokenCacheService : ISPWindowsTokenCacheServiceContract
{
	private static Hashtable _tokenHandleCache = Hashtable.Synchronized(new Hashtable(StringComparer.OrdinalIgnoreCase));

	private static TimeSpan _cacheTimeout = SPSecurityTokenServiceManager.Local.WindowsTokenLifetime.Add(new TimeSpan(0, 15, 0));

	public void CacheHandle(IntPtr windowsHandle, int callerPid)
	{
		if (SPServer.LocalServerRole != SPServerRole.SingleServer)
		{
			return;
		}
		ExpireCachedTokenHandles();
		IntPtr targetHandle = IntPtr.Zero;
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		try
		{
			string name = Thread.CurrentPrincipal.Identity.Name;
			if (IsUserHandleCached(name))
			{
				return;
			}
			intPtr2 = SPKernel32.OpenProcess(64u, bInheritHandle: false, (uint)callerPid);
			if (intPtr2 == IntPtr.Zero)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(1731343417u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.CacheHandle() call to OpenProcess() failed for '{0}': PID={1}, ErrorCode={2}, Exception={3}.", name, callerPid, lastWin32Error, new Win32Exception(lastWin32Error));
				return;
			}
			intPtr = SPKernel32.GetCurrentProcess();
			if (!SPKernel32.DuplicateHandle(intPtr2, windowsHandle, intPtr, out targetHandle, 0u, bInheritHandle: false, 2u))
			{
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(1731343457u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.CacheHandle() call to DuplicateHandle failed for '{0}': ErrorCode={1}, Exception={2}.", name, lastWin32Error2, new Win32Exception(lastWin32Error2));
			}
			lock (_tokenHandleCache.SyncRoot)
			{
				SafeKernelObjectHandle safeKernelObjectHandle = (SafeKernelObjectHandle)_tokenHandleCache[name];
				if (safeKernelObjectHandle != null)
				{
					_tokenHandleCache.Remove(name);
				}
				safeKernelObjectHandle = new SafeKernelObjectHandle(targetHandle);
				SecurityIdentifier callerSid = (SecurityIdentifier)new NTAccount(SPConstants.WorkerProcessGroupName).Translate(typeof(SecurityIdentifier));
				GiveCallerAccess(safeKernelObjectHandle, callerSid);
				_tokenHandleCache.Add(name, safeKernelObjectHandle);
				ULS.SendTraceTag(1731343458u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWindowsTokenCacheServiceApplication.CacheHandle() successfully cached token for '{0}' from ProcessID '{1}'.", name, callerPid);
			}
		}
		finally
		{
			if (intPtr2 != IntPtr.Zero)
			{
				SPKernel32.CloseHandle(intPtr2);
			}
			if (intPtr != IntPtr.Zero)
			{
				SPKernel32.CloseHandle(intPtr);
			}
		}
	}

	public bool IsUserHandleCached(string username)
	{
		SafeKernelObjectHandle safeKernelObjectHandle = (SafeKernelObjectHandle)_tokenHandleCache[username];
		if (safeKernelObjectHandle == null)
		{
			return false;
		}
		TimeSpan timeSpan = new TimeSpan(0, 1, 0);
		return DateTime.UtcNow.Subtract(safeKernelObjectHandle.CreationTime) < _cacheTimeout - timeSpan;
	}

	public IntPtr GetUserHandle(int callerPid)
	{
		if (SPServer.LocalServerRole != SPServerRole.SingleServer)
		{
			return IntPtr.Zero;
		}
		string name = Thread.CurrentPrincipal.Identity.Name;
		SafeKernelObjectHandle safeKernelObjectHandle = (SafeKernelObjectHandle)_tokenHandleCache[name];
		if (safeKernelObjectHandle == null)
		{
			ULS.SendTraceTag(1681207926u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.GetUserHandle() could not find token for user '{0}'.", name);
			return IntPtr.Zero;
		}
		IntPtr targetHandle = IntPtr.Zero;
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		try
		{
			intPtr2 = SPKernel32.OpenProcess(64u, bInheritHandle: false, (uint)callerPid);
			if (intPtr2 == IntPtr.Zero)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(1731343459u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.GetUserHandle() call to OpenProcess() failed for '{0}': PID={1}, ErrorCode={2}, Exception={3}.", name, callerPid, lastWin32Error, new Win32Exception(lastWin32Error));
				return IntPtr.Zero;
			}
			intPtr = SPKernel32.GetCurrentProcess();
			if (!SPKernel32.DuplicateHandle(intPtr, safeKernelObjectHandle.DangerousGetHandle(), intPtr2, out targetHandle, 0u, bInheritHandle: false, 2u))
			{
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(1731343460u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.GetUserHandle() call to DuplicateHandle failed for '{0}': ErrorCode={1}, ProcessId={2}, Exception={3}.", name, lastWin32Error2, callerPid, new Win32Exception(lastWin32Error2));
				return IntPtr.Zero;
			}
			ULS.SendTraceTag(1731343461u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.GetUserHandle() successfully retrieved token for '{0}' to ProcessId '{1}'.", name, callerPid);
			return targetHandle;
		}
		finally
		{
			if (intPtr2 != IntPtr.Zero)
			{
				SPKernel32.CloseHandle(intPtr2);
			}
			if (intPtr != IntPtr.Zero)
			{
				SPKernel32.CloseHandle(intPtr);
			}
		}
	}

	internal void ExpireCachedTokenHandles()
	{
		DateTime dateTime = DateTime.UtcNow.Subtract(_cacheTimeout);
		List<string> list = new List<string>();
		lock (_tokenHandleCache.SyncRoot)
		{
			foreach (string key in _tokenHandleCache.Keys)
			{
				SafeKernelObjectHandle safeKernelObjectHandle = (SafeKernelObjectHandle)_tokenHandleCache[key];
				if (safeKernelObjectHandle.CreationTime < dateTime)
				{
					list.Add(key);
				}
			}
			foreach (string item in list)
			{
				SafeKernelObjectHandle safeKernelObjectHandle2 = (SafeKernelObjectHandle)_tokenHandleCache[item];
				safeKernelObjectHandle2.Close();
				_tokenHandleCache.Remove(item);
			}
		}
	}

	internal void GiveCallerAccess(SafeKernelObjectHandle tokenHandle, SecurityIdentifier callerSid)
	{
		TokenSecurity tokenSecurity = new TokenSecurity(tokenHandle, AccessControlSections.Access);
		TokenAccessRule rule = new TokenAccessRule(callerSid, TokenAccessRights.All, AccessControlType.Allow);
		tokenSecurity.AddAccessRule(rule);
		tokenSecurity.Persist(tokenHandle, AccessControlSections.Access);
	}
}
