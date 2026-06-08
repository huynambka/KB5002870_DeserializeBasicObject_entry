using System;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class UserPrincipal : IPrincipal, IDisposable
{
	private const string PrincipalTypeSerializationFieldName = "PrincipalType";

	private const string SidValueSerializationFieldName = "SidValue";

	private const string WorkOnBehalfPrincipalSerializationFieldName = "WorkOnBehalf";

	private IPrincipal m_principal;

	private bool m_disposed;

	private bool m_needsToDisposeIdentity;

	private string m_displayName;

	public static bool IsCurrentIdentitySet
	{
		get
		{
			if (GetCurrentUserPrincipal() != null)
			{
				return CurrentPrincipal.Identity != null;
			}
			return false;
		}
	}

	public static string CurrentIdentityNameForTrace
	{
		get
		{
			if (CurrentIdentity != null)
			{
				return CurrentIdentity.Name;
			}
			return string.Empty;
		}
	}

	public static IIdentity CurrentIdentity
	{
		get
		{
			if (CurrentPrincipal == null)
			{
				return null;
			}
			return CurrentPrincipal.Identity;
		}
	}

	public static UserPrincipal CurrentPrincipal => GetCurrentUserPrincipal();

	public IIdentity Identity
	{
		get
		{
			VerifyPrincipal();
			return m_principal.Identity;
		}
	}

	public string Name
	{
		get
		{
			VerifyPrincipal();
			return m_principal.Identity.Name;
		}
	}

	public string DisplayName
	{
		get
		{
			VerifyPrincipal();
			return m_displayName;
		}
	}

	internal bool RequiresRefresh
	{
		get
		{
			IIdentity identity = Identity;
			if (identity is WorkOnBehalfIdentity workOnBehalfIdentity)
			{
				return workOnBehalfIdentity.RequiresRefresh;
			}
			return false;
		}
	}

	internal IPrincipal RawPrincipal => m_principal;

	internal UserPrincipal(IPrincipal value, string displayName)
	{
		ExceptionHelper.VerifyArgumentNonNull(value, "value");
		m_principal = value;
		m_displayName = displayName;
	}

	public bool IsInRole(string value)
	{
		return false;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public override bool Equals(object obj)
	{
		VerifyPrincipal();
		if (!(obj is UserPrincipal userPrincipal))
		{
			return false;
		}
		userPrincipal.VerifyPrincipal();
		IPrincipal principal = userPrincipal.m_principal;
		if (principal.GetType() != m_principal.GetType())
		{
			return false;
		}
		if (principal is WorkOnBehalfPrincipal workOnBehalfPrincipal)
		{
			return workOnBehalfPrincipal.WorkOnBehalfIdentity.Equals((m_principal as WorkOnBehalfPrincipal).WorkOnBehalfIdentity);
		}
		if (principal is WindowsPrincipal)
		{
			return Compare(principal.Identity as WindowsIdentity, m_principal.Identity as WindowsIdentity);
		}
		IIdentity identity = principal.Identity;
		IIdentity identity2 = m_principal.Identity;
		if (ApplicationHost.SessionHost.IsClaimsIdentity(identity) && ApplicationHost.SessionHost.IsClaimsIdentity(identity2))
		{
			return ApplicationHost.SessionHost.IsClaimsIdentityEqual(identity, identity2);
		}
		return false;
	}

	public override int GetHashCode()
	{
		VerifyPrincipal();
		return m_principal.Identity.Name.ToUpperInvariant().GetHashCode();
	}

	internal static bool TryExecuteImpersonated(WindowsIdentity wi, Credentials.ExecuteImpersonatedMethod method)
	{
		if (!Credentials.TryExecuteImpersonated(wi, method, dispose: false))
		{
			ULS.SendTraceTag(79233u, UlsInformation.CalculationServer, ULSTraceLevel.High, "Failed to impersonate user '{0}'", wi.Name);
			return false;
		}
		return true;
	}

	internal static void SetCurrentPrincipalForRequest(UserPrincipal userPrincipal)
	{
		ExceptionHelper.VerifyArgumentNonNull(userPrincipal, "userPrincipal");
		Thread.CurrentPrincipal = userPrincipal;
	}

	internal UserPrincipal Clone()
	{
		return Clone(disposeIdentity: true);
	}

	internal UserPrincipal Clone(bool disposeIdentity)
	{
		VerifyPrincipal();
		UserPrincipal userPrincipal;
		if (m_principal is WorkOnBehalfPrincipal)
		{
			WorkOnBehalfIdentity value = m_principal.Identity as WorkOnBehalfIdentity;
			WorkOnBehalfIdentity value2 = new WorkOnBehalfIdentity(value);
			WorkOnBehalfPrincipal value3 = new WorkOnBehalfPrincipal(value2);
			userPrincipal = new UserPrincipal(value3, m_displayName);
		}
		else if (m_principal is WindowsPrincipal)
		{
			WindowsIdentity windowsIdentity = m_principal.Identity as WindowsIdentity;
			WindowsIdentity dispose = null;
			try
			{
				dispose = new WindowsIdentity(windowsIdentity.Token, windowsIdentity.AuthenticationType, WindowsAccountType.Normal, windowsIdentity.IsAuthenticated);
				WindowsPrincipal value4 = new WindowsPrincipal(dispose);
				userPrincipal = new UserPrincipal(value4, m_displayName);
				userPrincipal.m_needsToDisposeIdentity = disposeIdentity;
				dispose = null;
			}
			catch
			{
				if (dispose != null)
				{
					HelperMethods.SafeDispose(ref dispose);
				}
				throw;
			}
		}
		else
		{
			if (!ApplicationHost.SessionHost.IsClaimsIdentity(m_principal.Identity))
			{
				throw new NotSupportedException("Expecting a WorkOnBehalfPrincipal, WindowsPrincipal or Claims Principal");
			}
			userPrincipal = new UserPrincipal(m_principal, m_displayName);
		}
		return userPrincipal;
	}

	internal void Dispose(bool disposing)
	{
		if (!m_disposed)
		{
			if (disposing && m_needsToDisposeIdentity && m_principal != null && m_principal.Identity is WindowsIdentity windowsIdentity)
			{
				windowsIdentity.Dispose();
			}
			m_disposed = true;
		}
	}

	private static bool Compare(WindowsIdentity identityA, WindowsIdentity identityB)
	{
		ExceptionHelper.VerifyArgumentNonNull(identityA, "identityA");
		ExceptionHelper.VerifyArgumentNonNull(identityB, "identityB");
		return identityA.User.Equals(identityB.User);
	}

	private static UserPrincipal GetCurrentUserPrincipal()
	{
		return Thread.CurrentPrincipal as UserPrincipal;
	}

	private void VerifyPrincipal()
	{
		if (m_principal == null)
		{
			throw new InvalidOperationException("Expecting the principal to be set.");
		}
	}
}
