using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeGroup", ServerTypeId = "{8c377687-4e62-4ddb-b244-20a832de16dd}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeGroup : SPChange
{
	[Flags]
	private enum SPChangeGroupFlags
	{
		None = 0,
		RequiresSiteLevelSecurityUpdate = 1
	}

	[ClientCallable(Name = "GroupId")]
	public int Id => (int)m_row[8];

	public int UserId
	{
		get
		{
			if (base.ChangeType == SPChangeType.MemberAdd || base.ChangeType == SPChangeType.MemberDelete)
			{
				return (int)m_row[5];
			}
			throw new NotSupportedException();
		}
	}

	internal bool RequiresSiteLevelSecurityUpdate
	{
		get
		{
			if (base.ChangeType != SPChangeType.Delete)
			{
				throw new NotSupportedException();
			}
			if (m_row[14] is int num && (num & 1) == 0)
			{
				return false;
			}
			return true;
		}
	}

	internal SPChangeGroup(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}
}
