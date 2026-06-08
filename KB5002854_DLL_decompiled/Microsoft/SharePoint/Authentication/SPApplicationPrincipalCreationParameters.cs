using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationPrincipalCreationParameters
{
	private string m_ApplicationIdentifier;

	private string m_DisplayName;

	private SPApplicationPrincipalCredential m_ApplicationPrincipalCredential;

	private bool m_TrustedForDelegation;

	private List<string> m_ApplicationEndpointAuthorities;

	private List<Uri> m_RedirectAddresses;

	internal string ApplicationIdentifier => m_ApplicationIdentifier;

	internal string DisplayName => m_DisplayName;

	internal SPApplicationPrincipalCredential ApplicationPrincipalCredential => m_ApplicationPrincipalCredential;

	internal bool TrustedForDelegation
	{
		get
		{
			return m_TrustedForDelegation;
		}
		set
		{
			m_TrustedForDelegation = value;
		}
	}

	internal List<string> ApplicationEndpointAuthorities
	{
		get
		{
			return m_ApplicationEndpointAuthorities;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_ApplicationEndpointAuthorities = value;
		}
	}

	internal List<Uri> RedirectAddresses
	{
		get
		{
			return m_RedirectAddresses;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_RedirectAddresses = value;
		}
	}

	internal SPApplicationPrincipalCreationParameters(string applicationIdentifier, string displayName, SPApplicationPrincipalCredential applicationPrincipalCredential)
	{
		if (string.IsNullOrEmpty(applicationIdentifier))
		{
			throw new ArgumentNullException("applicationIdentifier");
		}
		if (string.IsNullOrEmpty(displayName))
		{
			throw new ArgumentNullException("displayName");
		}
		if (applicationPrincipalCredential == null)
		{
			throw new ArgumentNullException("applicationPrincipalCredential");
		}
		m_ApplicationIdentifier = applicationIdentifier;
		m_DisplayName = displayName;
		m_ApplicationPrincipalCredential = applicationPrincipalCredential;
	}
}
