using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWindowsAuthenticationProvider : SPAuthenticationProvider
{
	internal class SPWindowsAuthenticationProviderCheck : SPAuthenticationProviderCheck
	{
		public override bool Equals(SPAuthenticationProvider x, SPAuthenticationProvider y)
		{
			bool flag = base.Equals(x, y);
			if (!flag && x != null && y != null && x.GetType() == y.GetType() && x.GetType() == typeof(SPWindowsAuthenticationProvider))
			{
				flag = true;
			}
			return flag;
		}
	}

	[Persisted]
	private bool m_AllowAnonymous;

	[Persisted]
	private bool m_DisableKerberos;

	[Persisted]
	private bool m_UseBasicAuthentication;

	[Persisted]
	private bool m_UseIntegratedAuthentication;

	[Persisted]
	private string m_ClaimProviderName;

	internal override string Name => "Windows";

	internal SPIisVirtualDirectory.AuthorizationFlags AuthorizationFlags
	{
		get
		{
			SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = (SPIisVirtualDirectory.AuthorizationFlags)0;
			if (m_AllowAnonymous)
			{
				authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Anonymous;
			}
			if (m_UseBasicAuthentication)
			{
				authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Basic;
			}
			if (m_UseIntegratedAuthentication)
			{
				authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.NTLM;
			}
			return authorizationFlags;
		}
	}

	internal override object MarshalForAdminService => new object[5] { "SPWindowsAuthenticationProvider", m_AllowAnonymous, m_DisableKerberos, m_UseBasicAuthentication, m_UseIntegratedAuthentication };

	internal override IEqualityComparer<SPAuthenticationProvider> EqualityComparer => new SPWindowsAuthenticationProviderCheck();

	public override string DisplayName => SPResource.GetString("ClaimAuthenticationModeWindows");

	public override string ClaimProviderName
	{
		get
		{
			return m_ClaimProviderName;
		}
		set
		{
			m_ClaimProviderName = value;
		}
	}

	public bool AllowAnonymous
	{
		get
		{
			return m_AllowAnonymous;
		}
		set
		{
			m_AllowAnonymous = value;
		}
	}

	public bool UseBasicAuthentication
	{
		get
		{
			return m_UseBasicAuthentication;
		}
		set
		{
			m_UseBasicAuthentication = value;
		}
	}

	public bool DisableKerberos
	{
		get
		{
			return m_DisableKerberos;
		}
		set
		{
			m_DisableKerberos = value;
		}
	}

	public bool UseWindowsIntegratedAuthentication
	{
		get
		{
			return m_UseIntegratedAuthentication;
		}
		set
		{
			m_UseIntegratedAuthentication = value;
		}
	}

	public override Uri AuthenticationRedirectionUrl => new Uri("/_windows/default.aspx", UriKind.Relative);

	public SPWindowsAuthenticationProvider()
	{
		m_UseIntegratedAuthentication = true;
		m_DisableKerberos = true;
		m_ClaimProviderName = SPClaimProviderNames.ActiveDirectory;
	}
}
