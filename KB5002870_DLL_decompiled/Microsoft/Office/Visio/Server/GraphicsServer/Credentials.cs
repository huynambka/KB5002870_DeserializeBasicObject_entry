using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class Credentials
{
	private static readonly char[] UserNameDomainSeparator = new char[1] { '\\' };

	private string userName = string.Empty;

	private SecureString password;

	private bool useCurrentUser;

	internal string UserName
	{
		get
		{
			if (useCurrentUser)
			{
				return WindowsIdentity.GetCurrent().Name;
			}
			return userName;
		}
	}

	internal SecureString Password => password;

	internal Credentials(string userName, SecureString password)
	{
		this.userName = userName;
		this.password = password;
	}

	private Credentials()
	{
		useCurrentUser = true;
	}

	internal static WindowsIdentity LogonUser(string userName, string domain, SecureString encryptedPassword)
	{
		IntPtr zero = IntPtr.Zero;
		IntPtr phToken = IntPtr.Zero;
		WindowsIdentity windowsIdentity = null;
		WindowsIdentity windowsIdentity2 = null;
		ULS.SendTraceTag(1647601517u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering Credentials.LogonUser");
		try
		{
			try
			{
				zero = Marshal.SecureStringToGlobalAllocUnicode(encryptedPassword);
				try
				{
					if (!UnsafeNativeMethods.LogonUser(userName, domain, zero, 8, 0, ref phToken))
					{
						throw new Win32Exception(Marshal.GetLastWin32Error());
					}
				}
				finally
				{
					if (zero != IntPtr.Zero)
					{
						Marshal.ZeroFreeGlobalAllocUnicode(zero);
					}
				}
				windowsIdentity = new WindowsIdentity(phToken);
			}
			finally
			{
				if (phToken != IntPtr.Zero && SafeNativeMethods.CloseHandle(phToken) == 0)
				{
					ULS.SendTraceTag(930642538u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Failed to close a security token. Win32 Error Code = {0}", Marshal.GetLastWin32Error());
				}
			}
			windowsIdentity2 = windowsIdentity;
			windowsIdentity = null;
			return windowsIdentity2;
		}
		finally
		{
			windowsIdentity?.Dispose();
		}
	}

	internal static void ParseUserName(string name, out string user, out string domain)
	{
		user = string.Empty;
		domain = string.Empty;
		string[] array = name.Split(UserNameDomainSeparator, 2, StringSplitOptions.None);
		if (array.Length == 1)
		{
			user = array[0];
			return;
		}
		if (array.Length == 2)
		{
			domain = array[0];
			user = array[1];
			return;
		}
		ULS.SendTraceTag(909206634u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Failed to parse user name.");
		throw new InvalidOperationException();
	}

	internal static Credentials GetCurrent()
	{
		return new Credentials();
	}

	internal static void Execute(WindowsIdentity identity, CodeToBeExecuted code)
	{
		try
		{
			WindowsImpersonationContext windowsImpersonationContext = null;
			try
			{
				windowsImpersonationContext = identity.Impersonate();
				code();
			}
			finally
			{
				windowsImpersonationContext?.Undo();
			}
		}
		catch
		{
			throw;
		}
	}

	internal void Execute(CodeToBeExecuted code, bool allowServiceAccount)
	{
		WindowsIdentity windowsIdentity = null;
		try
		{
			if (useCurrentUser)
			{
				try
				{
					if (SPSecurityContext.IsWindowsIdentityAvailable)
					{
						windowsIdentity = SPSecurityContext.GetWindowsIdentity();
					}
				}
				catch (InvalidOperationException)
				{
				}
			}
			else
			{
				ParseUserName(userName, out var user, out var domain);
				windowsIdentity = LogonUser(user, domain, password);
			}
			if (windowsIdentity == null)
			{
				if (!allowServiceAccount)
				{
					ULS.SendTraceTag(1702047841u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Failed to get an identity that could be used for connecting toexternal data");
					throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)0));
				}
				windowsIdentity = WindowsIdentity.GetCurrent();
			}
			Execute(windowsIdentity, code);
		}
		finally
		{
			windowsIdentity?.Dispose();
		}
	}
}
