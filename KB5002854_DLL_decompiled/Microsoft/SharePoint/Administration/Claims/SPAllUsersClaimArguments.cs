using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPAllUsersClaimArguments : SPClaimArguments
{
	private bool m_AuthenticatedUsers;

	private Uri m_Context;

	private string m_IdentityProviderType;

	private string m_IdentityProviderName;

	private bool m_IncludeShareByEmailGuestUsers;

	public bool AuthenticatedUsers => m_AuthenticatedUsers;

	public Uri Context => m_Context;

	public string IdentityProviderType => m_IdentityProviderType;

	public string IdentityProviderName => m_IdentityProviderName;

	public bool IncludeShareByEmailGuestUsers => m_IncludeShareByEmailGuestUsers;

	protected SPAllUsersClaimArguments(Uri context)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (!context.IsAbsoluteUri)
		{
			throw new ArgumentException(null, "context");
		}
		m_Context = context;
	}

	public SPAllUsersClaimArguments(Uri context, bool authenticatedUsers)
		: this(context, authenticatedUsers, includeShareByEmailGuestUsers: true)
	{
	}

	public SPAllUsersClaimArguments(Uri context, bool authenticatedUsers, bool includeShareByEmailGuestUsers)
		: this(context)
	{
		m_AuthenticatedUsers = authenticatedUsers;
		m_IncludeShareByEmailGuestUsers = includeShareByEmailGuestUsers;
	}

	public SPAllUsersClaimArguments(Uri context, string identityProviderType)
		: this(context)
	{
		if (identityProviderType == null)
		{
			throw new ArgumentNullException("identityProviderType");
		}
		if (string.IsNullOrEmpty(identityProviderType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "identityProviderType");
		}
		if (SPIdentityProviders.DoesIdentityProviderTypeRequireIdentifierstring(identityProviderType))
		{
			throw new ArgumentException(null, "identityProviderType");
		}
		m_IdentityProviderType = identityProviderType;
		m_AuthenticatedUsers = true;
		m_IncludeShareByEmailGuestUsers = true;
	}

	public SPAllUsersClaimArguments(Uri context, string identityProviderType, string identifierProviderName)
		: this(context)
	{
		if (identityProviderType == null)
		{
			throw new ArgumentNullException("identityProviderType");
		}
		if (string.IsNullOrEmpty(identityProviderType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "identityProviderType");
		}
		if (SPIdentityProviders.DoesIdentityProviderTypeRequireIdentifierstring(identityProviderType))
		{
			if (identifierProviderName == null)
			{
				throw new ArgumentNullException("identifierProviderName");
			}
			if (string.IsNullOrEmpty(identityProviderType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "identifierProviderName");
			}
		}
		else
		{
			identifierProviderName = null;
		}
		m_IdentityProviderType = identityProviderType;
		m_IdentityProviderName = identifierProviderName;
		m_AuthenticatedUsers = true;
		m_IncludeShareByEmailGuestUsers = true;
	}
}
