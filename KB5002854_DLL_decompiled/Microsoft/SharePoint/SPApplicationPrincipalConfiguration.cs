using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal sealed class SPApplicationPrincipalConfiguration
{
	private string m_NameIdentifier;

	private List<string> m_ApplicationEndpointAuthorities;

	private List<string> m_ApplicationPrincipalNames;

	private List<Uri> m_RedirectAddresses;

	public string NameIdentifier => m_NameIdentifier;

	public List<string> ApplicationEndpointAuthorities => m_ApplicationEndpointAuthorities;

	internal List<string> ApplicationPrincipalNames => m_ApplicationPrincipalNames;

	public List<Uri> RedirectAddresses => m_RedirectAddresses;

	internal SPApplicationPrincipalConfiguration(string nameIdentifier, List<string> applicationEndpointAuthorities, List<string> applicationPrincipalNames, List<Uri> redirectAddresses)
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
		if (redirectAddresses == null)
		{
			throw new ArgumentNullException("redirectAddresses");
		}
		m_NameIdentifier = nameIdentifier;
		m_ApplicationEndpointAuthorities = applicationEndpointAuthorities;
		m_ApplicationPrincipalNames = applicationPrincipalNames;
		m_RedirectAddresses = redirectAddresses;
	}
}
