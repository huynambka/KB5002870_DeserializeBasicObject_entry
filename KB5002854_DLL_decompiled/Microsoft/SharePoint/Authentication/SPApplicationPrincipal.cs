using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationPrincipal
{
	private string m_NameIdentifier;

	private string m_DisplayName;

	private bool m_TrustedForDelegation;

	private List<string> m_ApplicationEndpointAuthorities;

	private List<string> m_ApplicationPrincipalNames;

	private List<Uri> m_RedirectAddresses;

	internal string NameIdentifier => m_NameIdentifier;

	internal string DisplayName => m_DisplayName;

	internal bool TrustedForDelegation => m_TrustedForDelegation;

	internal List<string> ApplicationEndpointAuthorities => m_ApplicationEndpointAuthorities;

	internal List<string> ApplicationPrincipalNames => m_ApplicationPrincipalNames;

	internal List<Uri> RedirectAddresses => m_RedirectAddresses;

	internal SPApplicationPrincipal(string nameIdentifier, string displayName, bool trustedForDelegation, List<string> applicationEndpointAuthorities, List<string> applicationPrincipalNames, List<Uri> redirectAddresses)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		if (applicationEndpointAuthorities == null)
		{
			throw new ArgumentNullException("applicationEndpointAuthorities");
		}
		if (applicationPrincipalNames == null)
		{
			throw new ArgumentNullException("applicationPrincipalNames");
		}
		if (string.IsNullOrEmpty(displayName))
		{
			displayName = nameIdentifier;
		}
		m_NameIdentifier = nameIdentifier;
		m_DisplayName = displayName;
		m_TrustedForDelegation = trustedForDelegation;
		m_ApplicationEndpointAuthorities = applicationEndpointAuthorities;
		m_ApplicationPrincipalNames = applicationPrincipalNames;
		m_RedirectAddresses = redirectAddresses;
	}
}
