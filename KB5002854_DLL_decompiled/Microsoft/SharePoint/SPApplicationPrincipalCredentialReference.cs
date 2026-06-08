using System;

namespace Microsoft.SharePoint;

internal sealed class SPApplicationPrincipalCredentialReference
{
	private string m_NameIdentifier;

	private Guid m_ID;

	private DateTime m_NotBefore;

	private DateTime m_NotAfter;

	internal string NameIdentifier => m_NameIdentifier;

	internal Guid ID => m_ID;

	internal DateTime NotBefore => m_NotBefore;

	internal DateTime NotAfter => m_NotAfter;

	internal SPApplicationPrincipalCredentialReference(string nameIdentifier, Guid id, DateTime notBefore, DateTime notAfter)
	{
		m_NameIdentifier = nameIdentifier;
		m_ID = id;
		m_NotBefore = notBefore;
		m_NotAfter = notAfter;
	}
}
