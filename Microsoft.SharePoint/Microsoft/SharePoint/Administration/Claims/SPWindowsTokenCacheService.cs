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

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B9D RID: 7069
	internal sealed class SPWindowsTokenCacheService : ISPWindowsTokenCacheServiceContract
	{
		// Token: 0x06011953 RID: 72019 RVA: 0x006D202C File Offset: 0x006D022C
		public void CacheHandle(IntPtr windowsHandle, int callerPid)
		{
			if (SPServer.LocalServerRole != SPServerRole.SingleServer)
			{
				return;
			}
			this.ExpireCachedTokenHandles();
			IntPtr zero = IntPtr.Zero;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			try
			{
				string name = Thread.CurrentPrincipal.Identity.Name;
				if (!this.IsUserHandleCached(name))
				{
					intPtr2 = SPKernel32.OpenProcess(64U, false, (uint)callerPid);
					if (intPtr2 == IntPtr.Zero)
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						ULS.SendTraceTag(1731343417U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.CacheHandle() call to OpenProcess() failed for '{0}': PID={1}, ErrorCode={2}, Exception={3}.", new object[]
						{
							name,
							callerPid,
							lastWin32Error,
							new Win32Exception(lastWin32Error)
						});
					}
					else
					{
						intPtr = SPKernel32.GetCurrentProcess();
						if (!SPKernel32.DuplicateHandle(intPtr2, windowsHandle, intPtr, out zero, 0U, false, 2U))
						{
							int lastWin32Error2 = Marshal.GetLastWin32Error();
							ULS.SendTraceTag(1731343457U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.CacheHandle() call to DuplicateHandle failed for '{0}': ErrorCode={1}, Exception={2}.", new object[]
							{
								name,
								lastWin32Error2,
								new Win32Exception(lastWin32Error2)
							});
						}
						lock (SPWindowsTokenCacheService._tokenHandleCache.SyncRoot)
						{
							SafeKernelObjectHandle safeKernelObjectHandle = (SafeKernelObjectHandle)SPWindowsTokenCacheService._tokenHandleCache[name];
							if (safeKernelObjectHandle != null)
							{
								SPWindowsTokenCacheService._tokenHandleCache.Remove(name);
							}
							safeKernelObjectHandle = new SafeKernelObjectHandle(zero);
							SecurityIdentifier securityIdentifier = (SecurityIdentifier)new NTAccount(SPConstants.WorkerProcessGroupName).Translate(typeof(SecurityIdentifier));
							this.GiveCallerAccess(safeKernelObjectHandle, securityIdentifier);
							SPWindowsTokenCacheService._tokenHandleCache.Add(name, safeKernelObjectHandle);
							ULS.SendTraceTag(1731343458U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWindowsTokenCacheServiceApplication.CacheHandle() successfully cached token for '{0}' from ProcessID '{1}'.", new object[] { name, callerPid });
						}
					}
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

		// Token: 0x06011954 RID: 72020 RVA: 0x006D224C File Offset: 0x006D044C
		public bool IsUserHandleCached(string username)
		{
			SafeKernelObjectHandle safeKernelObjectHandle = (SafeKernelObjectHandle)SPWindowsTokenCacheService._tokenHandleCache[username];
			if (safeKernelObjectHandle == null)
			{
				return false;
			}
			TimeSpan timeSpan = new TimeSpan(0, 1, 0);
			return DateTime.UtcNow.Subtract(safeKernelObjectHandle.CreationTime) < SPWindowsTokenCacheService._cacheTimeout - timeSpan;
		}

		// Token: 0x06011955 RID: 72021 RVA: 0x006D22A0 File Offset: 0x006D04A0
		public IntPtr GetUserHandle(int callerPid)
		{
			if (SPServer.LocalServerRole != SPServerRole.SingleServer)
			{
				return IntPtr.Zero;
			}
			string name = Thread.CurrentPrincipal.Identity.Name;
			SafeKernelObjectHandle safeKernelObjectHandle = (SafeKernelObjectHandle)SPWindowsTokenCacheService._tokenHandleCache[name];
			if (safeKernelObjectHandle == null)
			{
				ULS.SendTraceTag(1681207926U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.GetUserHandle() could not find token for user '{0}'.", new object[] { name });
				return IntPtr.Zero;
			}
			IntPtr zero = IntPtr.Zero;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			IntPtr intPtr3;
			try
			{
				intPtr2 = SPKernel32.OpenProcess(64U, false, (uint)callerPid);
				if (intPtr2 == IntPtr.Zero)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1731343459U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.GetUserHandle() call to OpenProcess() failed for '{0}': PID={1}, ErrorCode={2}, Exception={3}.", new object[]
					{
						name,
						callerPid,
						lastWin32Error,
						new Win32Exception(lastWin32Error)
					});
					intPtr3 = IntPtr.Zero;
				}
				else
				{
					intPtr = SPKernel32.GetCurrentProcess();
					if (!SPKernel32.DuplicateHandle(intPtr, safeKernelObjectHandle.DangerousGetHandle(), intPtr2, out zero, 0U, false, 2U))
					{
						int lastWin32Error2 = Marshal.GetLastWin32Error();
						ULS.SendTraceTag(1731343460U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.GetUserHandle() call to DuplicateHandle failed for '{0}': ErrorCode={1}, ProcessId={2}, Exception={3}.", new object[]
						{
							name,
							lastWin32Error2,
							callerPid,
							new Win32Exception(lastWin32Error2)
						});
						intPtr3 = IntPtr.Zero;
					}
					else
					{
						ULS.SendTraceTag(1731343461U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenCacheServiceApplication.GetUserHandle() successfully retrieved token for '{0}' to ProcessId '{1}'.", new object[] { name, callerPid });
						intPtr3 = zero;
					}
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
			return intPtr3;
		}

		// Token: 0x06011956 RID: 72022 RVA: 0x006D247C File Offset: 0x006D067C
		internal void ExpireCachedTokenHandles()
		{
			DateTime dateTime = DateTime.UtcNow.Subtract(SPWindowsTokenCacheService._cacheTimeout);
			List<string> list = new List<string>();
			lock (SPWindowsTokenCacheService._tokenHandleCache.SyncRoot)
			{
				foreach (object obj in SPWindowsTokenCacheService._tokenHandleCache.Keys)
				{
					string text = (string)obj;
					SafeKernelObjectHandle safeKernelObjectHandle = (SafeKernelObjectHandle)SPWindowsTokenCacheService._tokenHandleCache[text];
					if (safeKernelObjectHandle.CreationTime < dateTime)
					{
						list.Add(text);
					}
				}
				foreach (string text2 in list)
				{
					SafeKernelObjectHandle safeKernelObjectHandle2 = (SafeKernelObjectHandle)SPWindowsTokenCacheService._tokenHandleCache[text2];
					safeKernelObjectHandle2.Close();
					SPWindowsTokenCacheService._tokenHandleCache.Remove(text2);
				}
			}
		}

		// Token: 0x06011957 RID: 72023 RVA: 0x006D25A8 File Offset: 0x006D07A8
		internal void GiveCallerAccess(SafeKernelObjectHandle tokenHandle, SecurityIdentifier callerSid)
		{
			TokenSecurity tokenSecurity = new TokenSecurity(tokenHandle, AccessControlSections.Access);
			TokenAccessRule tokenAccessRule = new TokenAccessRule(callerSid, TokenAccessRights.All, AccessControlType.Allow);
			tokenSecurity.AddAccessRule(tokenAccessRule);
			tokenSecurity.Persist(tokenHandle, AccessControlSections.Access);
		}

		// Token: 0x0400B8DF RID: 47327
		private static Hashtable _tokenHandleCache = Hashtable.Synchronized(new Hashtable(StringComparer.OrdinalIgnoreCase));

		// Token: 0x0400B8E0 RID: 47328
		private static TimeSpan _cacheTimeout = SPSecurityTokenServiceManager.Local.WindowsTokenLifetime.Add(new TimeSpan(0, 15, 0));
	}
}
