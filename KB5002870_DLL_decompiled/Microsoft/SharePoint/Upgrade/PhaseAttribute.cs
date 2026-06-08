using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[AttributeUsage(AttributeTargets.Class)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PhaseAttribute : Attribute
{
	private int m_nPhase;

	public int Phase => m_nPhase;

	public PhaseAttribute(int phase)
	{
		m_nPhase = phase;
	}
}
