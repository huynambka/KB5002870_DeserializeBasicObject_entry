using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPInternalAppPrincipalCreationParameters
{
	private string m_AppIdentifier;

	private string m_DisplayName;

	private List<string> m_ApplicationEndpointAuthorities;

	private List<Uri> m_RedirectAddresses;

	internal string AppIdentifier => m_AppIdentifier;

	internal string DisplayName => m_DisplayName;

	public List<string> ApplicationEndpointAuthorities => m_ApplicationEndpointAuthorities;

	public List<Uri> RedirectAddresses => m_RedirectAddresses;

	public SPInternalAppPrincipalCreationParameters(string appIdentifier, string displayName)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			throw new ArgumentNullException("appIdentifier");
		}
		if (string.IsNullOrEmpty(displayName))
		{
			throw new ArgumentNullException("displayName");
		}
		m_AppIdentifier = appIdentifier;
		m_DisplayName = displayName;
		m_ApplicationEndpointAuthorities = new List<string>();
		m_RedirectAddresses = new List<Uri>();
	}
}
