using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationDelegationApplicationPrincipal
{
	private string m_ApplicationIdentifier;

	internal static SPApplicationDelegationApplicationPrincipal Create(string applicationIdentifier)
	{
		return new SPApplicationDelegationApplicationPrincipal(applicationIdentifier);
	}

	internal static SPApplicationDelegationApplicationPrincipal CreateFromApplicationPrincipalName(string applicationPrincipalName)
	{
		if (string.IsNullOrEmpty(applicationPrincipalName))
		{
			throw new ArgumentNullException("applicationPrincipalName");
		}
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, applicationPrincipalName);
		return new SPApplicationDelegationApplicationPrincipal(sPApplicationPrincipalName.ApplicationIdentifier);
	}

	private SPApplicationDelegationApplicationPrincipal(string applicationIdentifier)
	{
		if (string.IsNullOrEmpty(applicationIdentifier))
		{
			throw new ArgumentNullException("applicationIdentifier");
		}
		m_ApplicationIdentifier = applicationIdentifier;
	}

	internal string ToApplicationPrincipalName(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		string realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(m_ApplicationIdentifier, null, realm);
		return sPApplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
	}

	public override string ToString()
	{
		return m_ApplicationIdentifier;
	}
}
