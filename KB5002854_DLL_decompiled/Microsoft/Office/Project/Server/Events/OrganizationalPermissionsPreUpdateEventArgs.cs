using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Obsolete("Organizational permissions support has been removed")]
[Serializable]
public class OrganizationalPermissionsPreUpdateEventArgs : PreEventArgs
{
	private SecurityOrganizationalPermissionsDataSet _dsDelta;

	public SecurityOrganizationalPermissionsDataSet DsDelta
	{
		get
		{
			return _dsDelta;
		}
		set
		{
			_dsDelta = value;
		}
	}

	protected OrganizationalPermissionsPreUpdateEventArgs()
	{
	}

	public OrganizationalPermissionsPreUpdateEventArgs(SecurityOrganizationalPermissionsDataSet dsDelta)
	{
		DsDelta = dsDelta;
	}
}
