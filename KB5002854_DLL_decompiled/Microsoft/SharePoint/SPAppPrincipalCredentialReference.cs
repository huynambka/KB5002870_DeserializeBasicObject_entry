using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppPrincipalCredentialReference
{
	private string m_NameIdentifier;

	private Guid m_ID;

	private DateTime m_NotBefore;

	private DateTime m_NotAfter;

	internal string NameIdentifier => m_NameIdentifier;

	public Guid ID => m_ID;

	public DateTime NotBefore => m_NotBefore;

	public DateTime NotAfter => m_NotAfter;

	internal SPAppPrincipalCredentialReference(string nameIdentifier, Guid id, DateTime notBefore, DateTime notAfter)
	{
		m_NameIdentifier = nameIdentifier;
		m_ID = id;
		m_NotBefore = notBefore;
		m_NotAfter = notAfter;
	}
}
