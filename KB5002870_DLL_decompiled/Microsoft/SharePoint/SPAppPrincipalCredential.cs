using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppPrincipalCredential", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ServerTypeId = "{9c0b9f8a-d87b-431d-bc10-d0f0b4afc79c}")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppPrincipalCredential
{
	private SPAppPrincipalCredentialType m_CredentialType;

	private object m_CredentialValue;

	private DateTime m_NotBefore;

	private DateTime m_NotAfter;

	internal SPAppPrincipalCredentialType CredentialType => m_CredentialType;

	internal DateTime NotBefore => m_NotBefore;

	internal DateTime NotAfter => m_NotAfter;

	[ClientCallableMethod]
	public static SPAppPrincipalCredential CreateFromKeyGroup(Guid keyGroupIdentifier)
	{
		return new SPAppPrincipalCredential(SPAppPrincipalCredentialType.KeyGroup, keyGroupIdentifier);
	}

	public static SPAppPrincipalCredential CreateFromSymmetricKey(SecureString symmetricKey, DateTime notBefore, DateTime notAfter)
	{
		if (symmetricKey == null)
		{
			throw new ArgumentNullException("symmetricKey");
		}
		if (default(DateTime) == notBefore)
		{
			throw new ArgumentOutOfRangeException("notBefore");
		}
		if (default(DateTime) == notAfter)
		{
			throw new ArgumentOutOfRangeException("notAfter");
		}
		SPAppPrincipalCredential sPAppPrincipalCredential = new SPAppPrincipalCredential(SPAppPrincipalCredentialType.Symmetric, symmetricKey);
		sPAppPrincipalCredential.m_NotBefore = notBefore;
		sPAppPrincipalCredential.m_NotAfter = notAfter;
		return sPAppPrincipalCredential;
	}

	[ClientCallableMethod]
	internal static SPAppPrincipalCredential CreateFromSymmetricKey(string symmetricKey, DateTime notBefore, DateTime notAfter)
	{
		if (symmetricKey == null)
		{
			throw new ArgumentNullException("symmetricKey");
		}
		SecureString secureString = new SecureString();
		foreach (char c in symmetricKey)
		{
			secureString.AppendChar(c);
		}
		return CreateFromSymmetricKey(secureString, notBefore, notAfter);
	}

	private SPAppPrincipalCredential(SPAppPrincipalCredentialType credentialType, object credentialValue)
	{
		m_CredentialType = credentialType;
		m_CredentialValue = credentialValue;
	}

	internal Guid AsKeyGroupIdentifier()
	{
		if (m_CredentialType != SPAppPrincipalCredentialType.KeyGroup)
		{
			throw new InvalidOperationException();
		}
		return (Guid)m_CredentialValue;
	}

	internal SecureString AsSymmetricKey()
	{
		if (SPAppPrincipalCredentialType.Symmetric != m_CredentialType)
		{
			throw new InvalidOperationException();
		}
		return (SecureString)m_CredentialValue;
	}
}
