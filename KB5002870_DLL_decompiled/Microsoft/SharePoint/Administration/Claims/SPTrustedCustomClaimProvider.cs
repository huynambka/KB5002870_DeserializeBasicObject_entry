using System;

namespace Microsoft.SharePoint.Administration.Claims;

public abstract class SPTrustedCustomClaimProvider : SPClaimProvider
{
	private SPTrustedLoginProvider m_TrustedLoginProvider;

	public override string Name => m_TrustedLoginProvider.Name;

	protected SPTrustedLoginProvider TrustedLoginProvider => m_TrustedLoginProvider;

	protected SPTrustedCustomClaimProvider(string displayName, SPTrustedLoginProvider trustedLoginProvider)
		: base(displayName)
	{
		if (null == trustedLoginProvider)
		{
			throw new ArgumentNullException("trustedLoginProvider");
		}
		m_TrustedLoginProvider = trustedLoginProvider;
	}
}
