using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFormsAuthenticationProvider : SPAuthenticationProvider
{
	internal class SPFormsAuthenticationProviderCheck : SPAuthenticationProviderCheck
	{
		public override bool Equals(SPAuthenticationProvider x, SPAuthenticationProvider y)
		{
			bool flag = base.Equals(x, y);
			if (!flag)
			{
				SPFormsAuthenticationProvider sPFormsAuthenticationProvider = x as SPFormsAuthenticationProvider;
				SPFormsAuthenticationProvider sPFormsAuthenticationProvider2 = y as SPFormsAuthenticationProvider;
				if (sPFormsAuthenticationProvider != null && sPFormsAuthenticationProvider2 != null)
				{
					flag = true;
				}
			}
			return flag;
		}
	}

	[Persisted]
	private string m_MembershipProvider;

	[Persisted]
	private string m_RoleManager;

	[Persisted]
	private string m_ClaimProviderName;

	internal override string Name => "Forms";

	internal override object MarshalForAdminService => new object[3] { "SPFormsAuthenticationProvider", m_MembershipProvider, m_RoleManager };

	internal override IEqualityComparer<SPAuthenticationProvider> EqualityComparer => new SPFormsAuthenticationProviderCheck();

	public override string DisplayName => SPResource.GetString("ClaimAuthenticationModeForms");

	public string MembershipProvider
	{
		get
		{
			return m_MembershipProvider;
		}
		set
		{
			SPIisSettings.ValidateProviderName(value);
			if (!SPOriginalIssuers.IsValidIssuerIdentifier(value))
			{
				throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument"), "value");
			}
			m_MembershipProvider = value;
		}
	}

	public string RoleProvider
	{
		get
		{
			return m_RoleManager;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				SPIisSettings.ValidateProviderName(value);
				if (!SPOriginalIssuers.IsValidIssuerIdentifier(value))
				{
					throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument"), "value");
				}
			}
			m_RoleManager = value;
		}
	}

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

	public override Uri AuthenticationRedirectionUrl => new Uri("/_forms/default.aspx", UriKind.Relative);

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPFormsAuthenticationProvider()
	{
	}

	public SPFormsAuthenticationProvider(string membershipProvider, string roleProvider)
	{
		MembershipProvider = membershipProvider;
		RoleProvider = roleProvider;
		m_ClaimProviderName = SPClaimProviderNames.Forms;
	}
}
