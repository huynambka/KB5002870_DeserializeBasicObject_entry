using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeUser", ServerTypeId = "{9bcb7adb-5a47-426e-886f-3ce841554cd9}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeUser : SPChange
{
	[Flags]
	private enum SPChangeUserFlags
	{
		None = 0,
		SiteAdminChange = 1,
		RequiresSiteLevelSecurityUpdate = 2
	}

	[ClientCallable(Name = "UserId")]
	public int Id => (int)m_row[8];

	[ClientCallable]
	public bool Activate
	{
		get
		{
			if (m_row[5] is int num && num == Id)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsSiteAdminChange
	{
		get
		{
			if (m_row[14] is int num && (num & 1) != 0)
			{
				return true;
			}
			return false;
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
			if (m_row[14] is int num && (num & 2) == 0)
			{
				return false;
			}
			return true;
		}
	}

	internal SPChangeUser(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}
}
