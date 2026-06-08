using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTrustedAuthenticationProvider : SPAuthenticationProvider
{
	internal class SPTrustedAuthenticationProviderCheck : SPAuthenticationProviderCheck
	{
		public override bool Equals(SPAuthenticationProvider x, SPAuthenticationProvider y)
		{
			bool flag = base.Equals(x, y);
			if (!flag)
			{
				SPTrustedAuthenticationProvider sPTrustedAuthenticationProvider = x as SPTrustedAuthenticationProvider;
				SPTrustedAuthenticationProvider sPTrustedAuthenticationProvider2 = y as SPTrustedAuthenticationProvider;
				if (sPTrustedAuthenticationProvider != null && sPTrustedAuthenticationProvider2 != null && sPTrustedAuthenticationProvider.LoginProviderName != null && string.Equals(sPTrustedAuthenticationProvider.LoginProviderName, sPTrustedAuthenticationProvider2.LoginProviderName))
				{
					flag = true;
				}
			}
			return flag;
		}
	}

	[Persisted]
	private string m_ProviderName;

	internal override string Name => "Trusted" + LoginProviderName;

	internal override object MarshalForAdminService => new object[2] { "SPTrustedAuthenticationProvider", m_ProviderName };

	internal SPTrustedLoginProvider LoginProvider
	{
		get
		{
			SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
			SPTrustedLoginProviderCollection trustedLoginProviders = local.TrustedLoginProviders;
			return trustedLoginProviders.GetProviderByName(m_ProviderName);
		}
	}

	internal override IEqualityComparer<SPAuthenticationProvider> EqualityComparer => new SPTrustedAuthenticationProviderCheck();

	public override string DisplayName => LoginProviderName;

	public string LoginProviderName => m_ProviderName;

	public override string ClaimProviderName
	{
		get
		{
			return LoginProvider.ClaimProviderName;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override Uri AuthenticationRedirectionUrl => new Uri("/_trust/default.aspx?trust=" + SPHttpUtility.UrlKeyValueEncode(LoginProviderName), UriKind.Relative);

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPTrustedAuthenticationProvider()
	{
	}

	public SPTrustedAuthenticationProvider(string providerName)
	{
		if (providerName == null)
		{
			throw new ArgumentNullException("providerName");
		}
		if (string.IsNullOrEmpty(providerName))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "providerName");
		}
		if (!SPOriginalIssuers.IsValidIssuerIdentifier(providerName))
		{
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument"), "value");
		}
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		SPTrustedLoginProviderCollection trustedLoginProviders = local.TrustedLoginProviders;
		if (null == trustedLoginProviders.GetProviderByName(providerName))
		{
			throw new ArgumentException(null, "providerName");
		}
		m_ProviderName = providerName;
	}
}
