using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPExternalAppPrincipalCreationParameters
{
	private string m_AppIdentifier;

	private string m_DisplayName;

	private List<string> m_ApplicationEndpointAuthorities;

	private List<Uri> m_RedirectAddresses;

	private SPAppPrincipalCredential m_Credential;

	private bool m_TrustedForDelegation;

	private bool m_DelegateAppPermissions;

	private bool m_SkipExternalDirectoryRegistration;

	internal string AppIdentifier => m_AppIdentifier;

	internal string DisplayName => m_DisplayName;

	internal List<string> ApplicationEndpointAuthorities => m_ApplicationEndpointAuthorities;

	internal SPAppPrincipalCredential Credential => m_Credential;

	public List<Uri> RedirectAddresses => m_RedirectAddresses;

	public bool TrustedForDelegation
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

	internal bool DelegateAppPermissions
	{
		get
		{
			return m_DelegateAppPermissions;
		}
		set
		{
			m_DelegateAppPermissions = value;
		}
	}

	public bool SkipExternalDirectoryRegistration
	{
		get
		{
			return m_SkipExternalDirectoryRegistration;
		}
		set
		{
			m_SkipExternalDirectoryRegistration = value;
		}
	}

	public SPExternalAppPrincipalCreationParameters(string appIdentifier, string displayName, List<string> applicationEndpointAuthorities, SPAppPrincipalCredential credential)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			throw new ArgumentNullException("appIdentifier");
		}
		if (string.IsNullOrEmpty(displayName))
		{
			throw new ArgumentNullException("displayName");
		}
		if (applicationEndpointAuthorities == null)
		{
			throw new ArgumentNullException("applicationEndpointAuthorities");
		}
		if (credential == null)
		{
			throw new ArgumentNullException("credential");
		}
		m_AppIdentifier = appIdentifier;
		m_DisplayName = displayName;
		m_ApplicationEndpointAuthorities = applicationEndpointAuthorities;
		m_Credential = credential;
		m_RedirectAddresses = new List<Uri>();
	}
}
