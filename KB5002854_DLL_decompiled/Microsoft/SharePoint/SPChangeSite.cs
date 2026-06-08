using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeSite", ServerTypeId = "{81aff0de-302e-4d01-91d5-96192f77bc29}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeSite : SPChange
{
	[Flags]
	private enum SPChangeSiteFlags
	{
		None = 0,
		GradualDelete = 1
	}

	public Guid? SiteSubscriptionId
	{
		get
		{
			if (base.ChangeType != SPChangeType.Delete)
			{
				return null;
			}
			if (m_row[7] == null || m_row[7] is DBNull)
			{
				return null;
			}
			return (Guid)m_row[7];
		}
	}

	public bool IsRemovedReadLockChange
	{
		get
		{
			if (base.ChangeType != SPChangeType.Update)
			{
				return false;
			}
			if (m_row[8] == null || m_row[8] is DBNull || m_row[14] == null || m_row[14] is DBNull)
			{
				return false;
			}
			SPSite.BitField bitField = (SPSite.BitField)(int)m_row[8];
			SPSite.BitField bitField2 = (SPSite.BitField)(int)m_row[14];
			if ((bitField & SPSite.BitField.readLock) == SPSite.BitField.readLock)
			{
				return (bitField2 & SPSite.BitField.readLock) != SPSite.BitField.readLock;
			}
			return false;
		}
	}

	public bool? IsDeletedForMigration
	{
		get
		{
			if (base.ChangeType != SPChangeType.Delete)
			{
				return null;
			}
			object obj = m_row[17];
			if (obj is DBNull)
			{
				return false;
			}
			return (byte)obj == 1;
		}
	}

	public bool IsRemovedWriteLockChange
	{
		get
		{
			if (base.ChangeType != SPChangeType.Update)
			{
				return false;
			}
			if (m_row[8] == null || m_row[8] is DBNull || m_row[14] == null || m_row[14] is DBNull)
			{
				return false;
			}
			SPSite.BitField bitField = (SPSite.BitField)(int)m_row[8];
			SPSite.BitField bitField2 = (SPSite.BitField)(int)m_row[14];
			if ((bitField & SPSite.BitField.writeLock) == SPSite.BitField.writeLock)
			{
				return (bitField2 & SPSite.BitField.writeLock) != SPSite.BitField.writeLock;
			}
			return false;
		}
	}

	public bool IsGradualDelete
	{
		get
		{
			if (base.ChangeType != SPChangeType.Delete)
			{
				return false;
			}
			object obj = m_row[8];
			if (obj == null || obj is DBNull)
			{
				return false;
			}
			if (obj is int num && (num & 1) != 0)
			{
				return true;
			}
			return false;
		}
	}

	internal SPChangeSite(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}
}
