using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MemberGroupData
{
	private Guid m_SourceInternal;

	private string m_SourceReference;

	public Guid SourceInternal
	{
		get
		{
			return m_SourceInternal;
		}
		set
		{
			m_SourceInternal = value;
		}
	}

	public string SourceReference
	{
		get
		{
			return m_SourceReference;
		}
		set
		{
			m_SourceReference = value;
		}
	}
}
