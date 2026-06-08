using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SecurityContext : IDisposable
{
	[Flags]
	private enum DiagnosticSettings
	{
		Disabled = 0x8000,
		Uninitialized = 0,
		CaptureStackTrace = 1
	}

	[Flags]
	private enum TokenAccessRights
	{
		TOKEN_ASSIGN_PRIMARY = 1,
		TOKEN_DUPLICATE = 2,
		TOKEN_IMPERSONATE = 4,
		TOKEN_QUERY = 8,
		TOKEN_QUERY_SOURCE = 0x10,
		TOKEN_ADJUST_PRIVILEGES = 0x20,
		TOKEN_ADJUST_GROUPS = 0x40,
		TOKEN_ADJUST_DEFAULT = 0x80,
		TOKEN_ADJUST_SESSIONID = 0x100
	}

	private enum SECURITY_IMPERSONATION_LEVEL
	{
		SecurityAnonymous,
		SecurityIdentification,
		SecurityImpersonation,
		SecurityDelegation
	}

	[SuppressUnmanagedCodeSecurity]
	private static class NativeMethods
	{
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[SuppressUnmanagedCodeSecurity]
		internal static extern IntPtr GetCurrentThread();

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[SuppressUnmanagedCodeSecurity]
		internal static extern int GetCurrentThreadId();

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[SuppressUnmanagedCodeSecurity]
		internal static extern bool CloseHandle(IntPtr hObject);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "RevertToSelf", SetLastError = true)]
		[SuppressUnmanagedCodeSecurity]
		internal static extern bool Win32RevertToSelf();

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool DuplicateToken(IntPtr ExistingTokenHandle, SECURITY_IMPERSONATION_LEVEL ImpersonationLevel, out IntPtr DuplicateTokenHandle);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool SetThreadToken(IntPtr Thread, IntPtr Token);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[SuppressUnmanagedCodeSecurity]
		internal static extern bool OpenThreadToken(IntPtr ThreadHandle, TokenAccessRights DesiredAccess, bool OpenAsSelf, out IntPtr TokenHandle);
	}

	public delegate void CodeToRunElevated();

	private const int ERROR_NO_TOKEN = 1008;

	private const string Kernel = "kernel32.dll";

	private const string AdvApi = "advapi32.dll";

	private static object s_DiagnosticsInitializationLock = new object();

	private static DiagnosticSettings s_DiagnosticSettings = DiagnosticSettings.Uninitialized;

	private IntPtr m_hPriorToken;

	private bool m_IsAlive;

	private int m_ThreadId;

	private StackTrace m_StackTrace;

	[ThreadStatic]
	private static bool checkingKillswitchEntered;

	private SecurityContext(IntPtr priorToken)
	{
		m_hPriorToken = priorToken;
		m_ThreadId = NativeMethods.GetCurrentThreadId();
	}

	~SecurityContext()
	{
		if (IntPtr.Zero != m_hPriorToken)
		{
			IntPtr hPriorToken = m_hPriorToken;
			m_hPriorToken = IntPtr.Zero;
			NativeMethods.CloseHandle(hPriorToken);
		}
		if (m_IsAlive)
		{
			m_IsAlive = false;
		}
	}

	public static SecurityContext RevertToSelf()
	{
		return SaveThreadTokenAndRevertToSelf();
	}

	public static void RunAsProcess(CodeToRunElevated secureCode)
	{
		if (secureCode == null)
		{
			throw new ArgumentNullException("secureCode");
		}
		try
		{
			using (SaveThreadTokenAndRevertToSelf())
			{
				secureCode();
			}
		}
		catch
		{
			throw;
		}
	}

	[SuppressUnmanagedCodeSecurity]
	public static SecurityContext Impersonate(IntPtr userToken)
	{
		SecurityContext securityContext = null;
		try
		{
			securityContext = SaveThreadTokenAndRevertToSelf();
			if (IntPtr.Zero != userToken && !NativeMethods.ImpersonateLoggedOnUser(userToken))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				throw new Win32Exception(lastWin32Error);
			}
		}
		catch
		{
			if (securityContext != null)
			{
				securityContext.Dispose();
				securityContext = null;
			}
			throw;
		}
		return securityContext;
	}

	public static SecurityContext Impersonate(IntPtr userToken, bool duplicateToken)
	{
		IntPtr DuplicateTokenHandle = userToken;
		if (duplicateToken)
		{
			NativeMethods.DuplicateToken(userToken, SECURITY_IMPERSONATION_LEVEL.SecurityImpersonation, out DuplicateTokenHandle);
		}
		return Impersonate(DuplicateTokenHandle);
	}

	[SuppressUnmanagedCodeSecurity]
	private static SecurityContext SaveThreadTokenAndRevertToSelf()
	{
		IntPtr TokenHandle = IntPtr.Zero;
		SecurityContext securityContext = null;
		try
		{
			IntPtr currentThread = NativeMethods.GetCurrentThread();
			if (NativeMethods.OpenThreadToken(currentThread, TokenAccessRights.TOKEN_IMPERSONATE, OpenAsSelf: true, out TokenHandle))
			{
				if (!NativeMethods.Win32RevertToSelf())
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(19226783u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to revert to process token!  error: {0}", lastWin32Error);
					throw new Win32Exception(lastWin32Error);
				}
			}
			else
			{
				TokenHandle = IntPtr.Zero;
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				if (1008 != lastWin32Error2)
				{
					if (!checkingKillswitchEntered)
					{
						checkingKillswitchEntered = true;
						bool flag = SPKillSwitch.IsActivated(new Guid("06309063-84A1-4EF5-AAEF-ED1F2D2EA286"), "08/22/2017", "Do Not RevertToSelf if Current Process is Timer Service");
						checkingKillswitchEntered = false;
						if (!flag && SPSecurity.CurrentProcessIsTimerService())
						{
							ULS.SendTraceTag(23422914u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Current Process is Timer Service so will not revert");
							return null;
						}
					}
					ULS.SendTraceTag(19226784u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to open thread token!  error: {0}", lastWin32Error2);
					throw new Win32Exception(lastWin32Error2);
				}
			}
			try
			{
				securityContext = new SecurityContext(TokenHandle);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1634761082u, ULSCat.msoulscat_WSS_Topology, ex, "Exception constructing SecurityContext!");
				throw;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1634761315u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception occurred in SaveThreadTokenAndRevertToSelf!  {0}", ex2.ToString());
			if (IntPtr.Zero != TokenHandle)
			{
				NativeMethods.CloseHandle(TokenHandle);
				TokenHandle = IntPtr.Zero;
			}
			throw;
		}
		securityContext.m_IsAlive = true;
		if (DiagnosticSettings.Disabled != s_DiagnosticSettings)
		{
			if (s_DiagnosticSettings == DiagnosticSettings.Uninitialized)
			{
				InitializeDiagnosticSettings();
			}
			if (DiagnosticSettings.CaptureStackTrace == s_DiagnosticSettings)
			{
				try
				{
					securityContext.m_StackTrace = new StackTrace();
				}
				catch
				{
				}
			}
		}
		return securityContext;
	}

	private static void InitializeDiagnosticSettings()
	{
		lock (s_DiagnosticsInitializationLock)
		{
			if (s_DiagnosticSettings != DiagnosticSettings.Uninitialized)
			{
				return;
			}
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\Diagnostics"))
				{
					if (registryKey != null && 0 != (int)registryKey.GetValue("SecurityContextStackTrace", 0))
					{
						s_DiagnosticSettings |= DiagnosticSettings.CaptureStackTrace;
					}
				}
				if (s_DiagnosticSettings == DiagnosticSettings.Uninitialized)
				{
					s_DiagnosticSettings = DiagnosticSettings.Disabled;
				}
			}
			catch
			{
				s_DiagnosticSettings = DiagnosticSettings.Disabled;
			}
			ULS.SendTraceTag(1634761326u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Diagnostics settings: {0}", (int)s_DiagnosticSettings);
		}
	}

	[SuppressUnmanagedCodeSecurity]
	public void Dispose()
	{
		if (!m_IsAlive)
		{
			return;
		}
		int num = -1;
		try
		{
			num = NativeMethods.GetCurrentThreadId();
			if (num != m_ThreadId)
			{
				ULS.SendTraceTag(1634761328u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Disposing security context on a different thread!  this: {0} ThreadId: {1} CurrentId: {2} this: {3} Caller: {4}", ToString(), m_ThreadId, num, (m_StackTrace == null) ? "(null)" : m_StackTrace.ToString());
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SecurityContext must be disposed on original calling thread (ID: {0} CurrentID: {1}).", new object[2] { m_ThreadId, num }));
			}
			m_IsAlive = false;
			GC.SuppressFinalize(this);
			if (IntPtr.Zero == m_hPriorToken)
			{
				if (!NativeMethods.Win32RevertToSelf())
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1634761329u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Dispose unable to revert to process token!  this: {0} Error: {1} Caller: {2}", ToString(), lastWin32Error, (m_StackTrace == null) ? "(null)" : m_StackTrace.ToString());
					throw new Win32Exception(lastWin32Error);
				}
			}
			else if (!NativeMethods.SetThreadToken(IntPtr.Zero, m_hPriorToken))
			{
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(1634761334u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to restore thread identity!  this: {0} Error: {1} Caller: {2})", ToString(), lastWin32Error2, (m_StackTrace == null) ? "(null)" : m_StackTrace.ToString());
				throw new Win32Exception(lastWin32Error2);
			}
		}
		catch (Exception ex)
		{
			ULS.ShipAssertTag(1634761338u, ULSCat.msoulscat_WSS_Topology, false, "Exception occurred in SecurityContext.Dispose!  this: {0} CurrentThreadId: {1} Exception: {2} CallerThreadId: {3} Caller: {4}", ToString(), num, ex.ToString(), m_ThreadId, (m_StackTrace == null) ? "(null)" : m_StackTrace.ToString());
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlThread);
			securityPermission.Assert();
			Thread.CurrentThread.Abort(ex);
		}
		finally
		{
			if (IntPtr.Zero != m_hPriorToken)
			{
				IntPtr hPriorToken = m_hPriorToken;
				m_hPriorToken = IntPtr.Zero;
				NativeMethods.CloseHandle(hPriorToken);
			}
		}
		GC.KeepAlive(this);
	}
}
