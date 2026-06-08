using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.Security;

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
					throw new Win32Exception(lastWin32Error);
				}
			}
			else
			{
				TokenHandle = IntPtr.Zero;
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				if (1008 != lastWin32Error2)
				{
					throw new Win32Exception(lastWin32Error2);
				}
			}
			securityContext = new SecurityContext(TokenHandle);
		}
		catch
		{
			if (IntPtr.Zero != TokenHandle)
			{
				NativeMethods.CloseHandle(TokenHandle);
				TokenHandle = IntPtr.Zero;
			}
			throw;
		}
		securityContext.m_IsAlive = true;
		if (DiagnosticSettings.Disabled != s_DiagnosticSettings && s_DiagnosticSettings == DiagnosticSettings.Uninitialized)
		{
			InitializeDiagnosticSettings();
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
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SecurityContext must be disposed on original calling thread (ID: {0} CurrentID: {1}).", new object[2] { m_ThreadId, num }));
			}
			m_IsAlive = false;
			GC.SuppressFinalize(this);
			if (IntPtr.Zero == m_hPriorToken)
			{
				if (!NativeMethods.Win32RevertToSelf())
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					throw new Win32Exception(lastWin32Error);
				}
			}
			else if (!NativeMethods.SetThreadToken(IntPtr.Zero, m_hPriorToken))
			{
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				throw new Win32Exception(lastWin32Error2);
			}
		}
		catch (Exception stateInfo)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlThread);
			securityPermission.Assert();
			Thread.CurrentThread.Abort(stateInfo);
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
