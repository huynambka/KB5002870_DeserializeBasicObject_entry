using System;
using System.Globalization;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationDelegation
{
	private string m_AuthorizationCode;

	private SPApplicationDelegationUserPrincipal m_UserPrincipal;

	private SPApplicationDelegationApplicationPrincipal m_ApplicationPrincipal;

	private Uri m_RedirectAddress;

	internal string AuthorizationCode => m_AuthorizationCode;

	internal SPApplicationDelegationUserPrincipal UserPrincipal => m_UserPrincipal;

	internal SPApplicationDelegationApplicationPrincipal ApplicationPrincipal => m_ApplicationPrincipal;

	internal Uri RedirectAddress => m_RedirectAddress;

	internal string DiagnosticString => string.Format(CultureInfo.InvariantCulture, "AuthorizationCode: '{0}', ApplicationPrincipal: '{1}', UserPrincipal: [{2}], RedirectAddress: '{3}'", m_AuthorizationCode, m_ApplicationPrincipal.ToString(), m_UserPrincipal.DiagnosticString, m_RedirectAddress.ToString());

	internal SPApplicationDelegation(string authorizationCode, SPApplicationDelegationUserPrincipal userPrincipal, SPApplicationDelegationApplicationPrincipal applicationPrincipal, Uri redirectAddress)
	{
		if (userPrincipal == null)
		{
			throw new ArgumentNullException("userPrincipal");
		}
		if (applicationPrincipal == null)
		{
			throw new ArgumentNullException("applicationPrincipal");
		}
		m_AuthorizationCode = authorizationCode;
		m_UserPrincipal = userPrincipal;
		m_ApplicationPrincipal = applicationPrincipal;
		m_RedirectAddress = redirectAddress;
	}
}
