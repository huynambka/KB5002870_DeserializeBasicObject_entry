using System;
using System.Globalization;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationDelegationCreationParameters
{
	private SPApplicationDelegationUserPrincipal m_UserPrincipal;

	private SPApplicationDelegationApplicationPrincipal m_ApplicationPrincipal;

	private Uri m_RedirectAddress;

	private SPApplicationDelegationConsentType m_Consent;

	internal SPApplicationDelegationUserPrincipal UserPrincipal => m_UserPrincipal;

	internal SPApplicationDelegationApplicationPrincipal ApplicationPrincipal => m_ApplicationPrincipal;

	internal Uri RedirectAddress => m_RedirectAddress;

	internal SPApplicationDelegationConsentType Consent
	{
		get
		{
			return m_Consent;
		}
		set
		{
			m_Consent = value;
		}
	}

	internal string DiagnosticString => string.Format(CultureInfo.InvariantCulture, "ApplicationPrincipal: '{0}', UserPrincipal: [{1}], RedirectAddress: '{2}', Consent: '{3}'", m_ApplicationPrincipal.ToString(), m_UserPrincipal.DiagnosticString, m_RedirectAddress.ToString(), m_Consent.ToString());

	internal SPApplicationDelegationCreationParameters(SPApplicationDelegationUserPrincipal userPrincipal, SPApplicationDelegationApplicationPrincipal applicationPrincipal, Uri redirectAddress)
	{
		if (userPrincipal == null)
		{
			throw new ArgumentNullException("userPrincipal");
		}
		if (applicationPrincipal == null)
		{
			throw new ArgumentNullException("applicationPrincipal");
		}
		if (null == redirectAddress)
		{
			throw new ArgumentNullException("redirectAddress");
		}
		m_UserPrincipal = userPrincipal;
		m_ApplicationPrincipal = applicationPrincipal;
		m_RedirectAddress = redirectAddress;
	}
}
