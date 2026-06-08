using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Obsolete("This class is no longer supported.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class OrganizationProfileData
{
	private string m_strDisplayName;

	private long m_recordID;

	public string DisplayName
	{
		get
		{
			return m_strDisplayName;
		}
		set
		{
			m_strDisplayName = value;
		}
	}

	public long RecordID
	{
		get
		{
			return m_recordID;
		}
		set
		{
			m_recordID = value;
		}
	}
}
