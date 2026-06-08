using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;

namespace Microsoft.Office.Web.Common;

internal sealed class SecurityContext : IDisposable
{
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
		internal static extern IntPtr GetCurrentThread();

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern int GetCurrentThreadId();

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CloseHandle(IntPtr hObject);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "RevertToSelf", SetLastError = true)]
		internal static extern bool Win32RevertToSelf();

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool SetThreadToken(IntPtr Thread, IntPtr Token);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool OpenThreadToken(IntPtr ThreadHandle, TokenAccessRights DesiredAccess, bool OpenAsSelf, out IntPtr TokenHandle);
	}

	public delegate void CodeToRunElevated();

	private const int ERROR_NO_TOKEN = 1008;

	private IntPtr m_hPriorToken;

	private bool m_IsAlive;

	private int m_ThreadId;

	private const string Kernel = "kernel32.dll";

	private const string AdvApi = "advapi32.dll";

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
			Log.TraceTag(1647784554u, (LogCategory)785, Log.Level.Error, "Object not explicitly disposed.  this: {0} Stack: {2}", ToString(), new StackTrace().ToString());
			m_IsAlive = false;
		}
		else
		{
			Log.ShipAssertTag(1647784555u, (LogCategory)785, false, "Object disposed and still finalized.  this: {0}", ToString());
		}
	}

	public static bool IsImpersonating()
	{
		return WindowsIdentity.GetCurrent(ifImpersonating: true) != null;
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
				Log.ShipAssertTag(1647784556u, (LogCategory)785, false, "Unable to impersonate specified token!  error: {0}", lastWin32Error);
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

	[SuppressUnmanagedCodeSecurity]
	private static SecurityContext SaveThreadTokenAndRevertToSelf()
	{
		IntPtr TokenHandle = IntPtr.Zero;
		SecurityContext securityContext = null;
		try
		{
			if (NativeMethods.OpenThreadToken(NativeMethods.GetCurrentThread(), TokenAccessRights.TOKEN_IMPERSONATE, OpenAsSelf: true, out TokenHandle))
			{
				if (!NativeMethods.Win32RevertToSelf())
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					Log.ShipAssertTag(1647784557u, (LogCategory)785, false, "Unable to revert to process token!  error: {0}", lastWin32Error);
					throw new Win32Exception(lastWin32Error);
				}
			}
			else
			{
				TokenHandle = IntPtr.Zero;
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				if (1008 != lastWin32Error2)
				{
					Log.ShipAssertTag(1647784558u, (LogCategory)785, false, "Unable to open thread token!  error: {0}", lastWin32Error2);
					throw new Win32Exception(lastWin32Error2);
				}
			}
			try
			{
				securityContext = new SecurityContext(TokenHandle);
			}
			catch (Exception ex)
			{
				Log.TraceTag(1647784559u, (LogCategory)785, Log.Level.Error, "Exception constructing SecurityContext! {0}", ex.ToString());
				Log.ShipAssertTag(1647784560u, (LogCategory)785, ex is ThreadAbortException, "Exception constructing SecurityContext!  {0}", ex.ToString());
				throw;
			}
		}
		catch (Exception ex2)
		{
			Log.TraceTag(1647784561u, (LogCategory)785, Log.Level.Error, "Exception occurred in SaveThreadTokenAndRevertToSelf!  {0}", ex2.ToString());
			Log.ShipAssertTag(1647784562u, (LogCategory)785, ex2 is ThreadAbortException, "Exception occurred in SaveThreadTokenAndRevertToSelf!  {0}", ex2.ToString());
			if (IntPtr.Zero != TokenHandle)
			{
				NativeMethods.CloseHandle(TokenHandle);
				TokenHandle = IntPtr.Zero;
			}
			throw;
		}
		securityContext.m_IsAlive = true;
		return securityContext;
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
				Log.TraceTag(1647784563u, (LogCategory)785, Log.Level.Error, "Disposing security context on a different thread!  this: {0} ThreadId: {1} CurrentId: {2} this: {3}", ToString(), m_ThreadId, num);
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SecurityContext must be disposed on original calling thread (ID: {0} CurrentID: {1}).", new object[2] { m_ThreadId, num }));
			}
			m_IsAlive = false;
			GC.SuppressFinalize(this);
			if (IntPtr.Zero == m_hPriorToken)
			{
				if (!NativeMethods.Win32RevertToSelf())
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					Log.TraceTag(1647784564u, (LogCategory)785, Log.Level.Error, "Dispose unable to revert to process token!  this: {0} Error: {1}", ToString(), lastWin32Error);
					throw new Win32Exception(lastWin32Error);
				}
			}
			else if (!NativeMethods.SetThreadToken(IntPtr.Zero, m_hPriorToken))
			{
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				Log.TraceTag(1647784565u, (LogCategory)785, Log.Level.Error, "Unable to restore thread identity!  this: {0} Error: {1}", ToString(), lastWin32Error2);
				throw new Win32Exception(lastWin32Error2);
			}
		}
		catch (Exception ex)
		{
			Log.ShipAssertTag(1647784566u, (LogCategory)785, false, "Exception occurred in SecurityContext.Dispose!  this: {0} CurrentThreadId: {1} Exception: {2} CallerThreadId: {3}", ToString(), num, ex.ToString(), m_ThreadId);
			new SecurityPermission(SecurityPermissionFlag.ControlThread).Assert();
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
