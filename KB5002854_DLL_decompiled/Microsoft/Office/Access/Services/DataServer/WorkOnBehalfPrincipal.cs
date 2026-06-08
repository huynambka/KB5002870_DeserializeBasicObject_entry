using System;
using System.Security.Principal;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class WorkOnBehalfPrincipal : IPrincipal
{
	private WorkOnBehalfIdentity m_identity;

	public IIdentity Identity
	{
		get
		{
			if (m_identity == null)
			{
				throw new InvalidOperationException("Expecting an identity to be set by the constructor");
			}
			return m_identity;
		}
	}

	internal WorkOnBehalfIdentity WorkOnBehalfIdentity
	{
		get
		{
			if (m_identity == null)
			{
				throw new InvalidOperationException("Expecting an identity to be set by the constructor");
			}
			return m_identity;
		}
	}

	internal WorkOnBehalfPrincipal(WorkOnBehalfIdentity value)
	{
		ExceptionHelper.VerifyArgumentNonNull(value, "value");
		m_identity = value;
	}

	public bool IsInRole(string value)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is WorkOnBehalfPrincipal workOnBehalfPrincipal))
		{
			return false;
		}
		if (m_identity == null)
		{
			return false;
		}
		return m_identity.Equals(workOnBehalfPrincipal.m_identity);
	}

	public override int GetHashCode()
	{
		return m_identity.GetHashCode();
	}
}
