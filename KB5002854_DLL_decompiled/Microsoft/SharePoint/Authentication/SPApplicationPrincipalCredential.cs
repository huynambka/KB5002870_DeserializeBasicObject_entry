using System;
using System.Security;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationPrincipalCredential
{
	private SPApplicationPrincipalCredentialType m_CredentialType;

	private object m_CredentialValue;

	private DateTime m_NotBefore;

	private DateTime m_NotAfter;

	internal SPApplicationPrincipalCredentialType CredentialType => m_CredentialType;

	internal DateTime NotBefore => m_NotBefore;

	internal DateTime NotAfter => m_NotAfter;

	private SPApplicationPrincipalCredential(SPApplicationPrincipalCredentialType credentialType, object credentialValue, DateTime notBefore, DateTime notAfter)
	{
		m_CredentialType = credentialType;
		m_CredentialValue = credentialValue;
		m_NotBefore = notBefore;
		m_NotAfter = notAfter;
	}

	internal static SPApplicationPrincipalCredential CreateFromSymmetricKey(SecureString symmetricKey, DateTime notBefore, DateTime notAfter)
	{
		if (symmetricKey == null)
		{
			throw new ArgumentNullException("symmetricKey");
		}
		return new SPApplicationPrincipalCredential(SPApplicationPrincipalCredentialType.Symmetric, symmetricKey, notBefore, notAfter);
	}

	internal static SPApplicationPrincipalCredential CreateFromKeyGroup(Guid keyGroupIdentifier)
	{
		return new SPApplicationPrincipalCredential(SPApplicationPrincipalCredentialType.KeyGroupIdentifier, keyGroupIdentifier, default(DateTime), default(DateTime));
	}

	internal SecureString AsSymmetricKey()
	{
		if (m_CredentialType != SPApplicationPrincipalCredentialType.Symmetric)
		{
			throw new InvalidOperationException();
		}
		return (SecureString)m_CredentialValue;
	}

	internal Guid AsKeyGroupIdentifier()
	{
		if (m_CredentialType != SPApplicationPrincipalCredentialType.KeyGroupIdentifier)
		{
			throw new InvalidOperationException();
		}
		return (Guid)m_CredentialValue;
	}
}
