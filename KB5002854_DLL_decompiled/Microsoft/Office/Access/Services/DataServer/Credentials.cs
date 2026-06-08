using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal abstract class Credentials
{
	internal delegate void ExecuteImpersonatedMethod();

	internal static class NativeMethods
	{
		[DllImport("advapi32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern int LogonUser(string userName, string domain, IntPtr password, int dwLogonType, int dwLogonProvider, ref IntPtr phToken);
	}

	internal sealed class Salt
	{
		private const int SaltSize = 16;

		private byte[] m_salt;

		internal byte[] Value => m_salt;

		internal Salt()
		{
			m_salt = new byte[16];
			RandomNumberGenerator randomNumberGenerator = new RNGCryptoServiceProvider();
			randomNumberGenerator.GetBytes(m_salt);
		}
	}

	private static Salt s_salt = new Salt();

	private bool m_usingUserRoles;

	internal abstract CredentialsType CredentialsType { get; }

	internal virtual string UserName
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	internal virtual SecureString Password
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	[ExcelServerUniqueIdSupport]
	internal int UniqueId => base.GetHashCode();

	internal bool UsingUserRoles
	{
		get
		{
			return m_usingUserRoles;
		}
		set
		{
			m_usingUserRoles = value;
		}
	}

	protected static Salt HashSalt => s_salt;

	public override bool Equals(object obj)
	{
		if (!(obj is Credentials credentials))
		{
			return false;
		}
		return Equals(credentials);
	}

	public abstract override int GetHashCode();

	internal static void Init()
	{
	}

	internal static bool TryLogonUser(string userName, string domain, SecureString securePassword, out WindowsIdentity windowsIdentity)
	{
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.SecureStringToGlobalAllocUnicode(securePassword);
			return TryLogonUser(userName, domain, intPtr, out windowsIdentity);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
			}
		}
	}

	internal static bool TryLogonUser(string userName, string domain, string password, out WindowsIdentity windowsIdentity)
	{
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.StringToHGlobalUni(password);
			return TryLogonUser(userName, domain, intPtr, out windowsIdentity);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
			}
		}
	}

	internal static bool TryExecuteImpersonated(WindowsIdentity wi, ExecuteImpersonatedMethod method)
	{
		return TryExecuteImpersonated(wi, method, dispose: false);
	}

	internal static bool TryExecuteImpersonated(WindowsIdentity wi, ExecuteImpersonatedMethod method, bool dispose)
	{
		try
		{
			WindowsImpersonationContext windowsImpersonationContext = null;
			try
			{
				try
				{
					windowsImpersonationContext = wi.Impersonate();
				}
				catch (SecurityException ex)
				{
					ULS.SendTraceTag(78275u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Credentials.TryExecuteImpersonated: WindowsIdentity.Impersonate() failed. A SecurityException was caught: {0}", ex);
					return false;
				}
				method();
			}
			finally
			{
				try
				{
					if (windowsImpersonationContext != null)
					{
						windowsImpersonationContext.Undo();
						windowsImpersonationContext.Dispose();
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(78276u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "Credentials.TryExecuteImpersonated: windowsImpersonationContext.Undo() failed. This is unexpected! An Exception was caught: {0}", ex2);
					throw new CriticalException("Could not undo user impersonation.", ex2);
				}
			}
			return true;
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (dispose)
			{
				wi.Dispose();
			}
		}
	}

	internal virtual bool TryExecuteImpersonated(ExecuteImpersonatedMethod method)
	{
		return TryExecuteImpersonated(method, dispose: false);
	}

	internal bool Equals(Credentials credentials)
	{
		if (credentials == this)
		{
			return true;
		}
		if (credentials == null)
		{
			return false;
		}
		return InternalEquals(credentials);
	}

	protected virtual bool TryGetWindowsIdentity(out WindowsIdentity windowsIdentity)
	{
		throw new InvalidOperationException();
	}

	protected abstract bool InternalEquals(Credentials credentials);

	protected bool TryExecuteImpersonated(ExecuteImpersonatedMethod method, bool dispose)
	{
		if (!TryGetWindowsIdentity(out var windowsIdentity))
		{
			return false;
		}
		return TryExecuteImpersonated(windowsIdentity, method, dispose);
	}

	private static bool TryLogonUser(string userName, string domain, IntPtr passwordNative, out WindowsIdentity windowsIdentity)
	{
		ULS.SendTraceTag(78278u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Credentials.TryLogonUser: called for connection username: {0}, domain: {1}", userName, domain);
		windowsIdentity = null;
		IntPtr phToken = IntPtr.Zero;
		try
		{
			if (NativeMethods.LogonUser(userName, domain, passwordNative, 8, 0, ref phToken) == 0)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(78279u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Credentials.TryLogonUser: Failed to Logon windows account; Win32 Error code 0x{0:x}", lastWin32Error);
				return false;
			}
			windowsIdentity = new WindowsIdentity(phToken);
			return true;
		}
		catch (Exception)
		{
			if (windowsIdentity != null)
			{
				windowsIdentity.Dispose();
			}
			throw;
		}
		finally
		{
			if (phToken != IntPtr.Zero && SafeNativeMethods.CloseHandle(phToken) == 0)
			{
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(78280u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "CloseHandle failed with the following Win32 error code: 0x{0:x}", lastWin32Error2);
			}
		}
	}
}
