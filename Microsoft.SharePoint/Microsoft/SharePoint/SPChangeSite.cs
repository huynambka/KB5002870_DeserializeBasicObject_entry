using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012CB RID: 4811
	[ClientCallableType(Name = "ChangeSite", ServerTypeId = "{81aff0de-302e-4d01-91d5-96192f77bc29}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPChangeSite : SPChange
	{
		// Token: 0x0600BE3E RID: 48702 RVA: 0x004D099D File Offset: 0x004CEB9D
		internal SPChangeSite(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x170038F2 RID: 14578
		// (get) Token: 0x0600BE3F RID: 48703 RVA: 0x004D09A8 File Offset: 0x004CEBA8
		public Guid? SiteSubscriptionId
		{
			get
			{
				if (base.ChangeType != SPChangeType.Delete)
				{
					return null;
				}
				if (this.m_row[(int)((UIntPtr)7)] == null || this.m_row[(int)((UIntPtr)7)] is DBNull)
				{
					return null;
				}
				return new Guid?((Guid)this.m_row[(int)((UIntPtr)7)]);
			}
		}

		// Token: 0x170038F3 RID: 14579
		// (get) Token: 0x0600BE40 RID: 48704 RVA: 0x004D0A00 File Offset: 0x004CEC00
		public bool IsRemovedReadLockChange
		{
			get
			{
				if (base.ChangeType != SPChangeType.Update)
				{
					return false;
				}
				if (this.m_row[(int)((UIntPtr)8)] == null || this.m_row[(int)((UIntPtr)8)] is DBNull || this.m_row[(int)((UIntPtr)14)] == null || this.m_row[(int)((UIntPtr)14)] is DBNull)
				{
					return false;
				}
				SPSite.BitField bitField = (SPSite.BitField)((int)this.m_row[(int)((UIntPtr)8)]);
				SPSite.BitField bitField2 = (SPSite.BitField)((int)this.m_row[(int)((UIntPtr)14)]);
				return (bitField & SPSite.BitField.readLock) == SPSite.BitField.readLock && (bitField2 & SPSite.BitField.readLock) != SPSite.BitField.readLock;
			}
		}

		// Token: 0x170038F4 RID: 14580
		// (get) Token: 0x0600BE41 RID: 48705 RVA: 0x004D0A84 File Offset: 0x004CEC84
		public bool? IsDeletedForMigration
		{
			get
			{
				if (base.ChangeType != SPChangeType.Delete)
				{
					return null;
				}
				object obj = this.m_row[(int)((UIntPtr)17)];
				if (obj is DBNull)
				{
					return new bool?(false);
				}
				return new bool?((byte)obj == 1);
			}
		}

		// Token: 0x170038F5 RID: 14581
		// (get) Token: 0x0600BE42 RID: 48706 RVA: 0x004D0ACC File Offset: 0x004CECCC
		public bool IsRemovedWriteLockChange
		{
			get
			{
				if (base.ChangeType != SPChangeType.Update)
				{
					return false;
				}
				if (this.m_row[(int)((UIntPtr)8)] == null || this.m_row[(int)((UIntPtr)8)] is DBNull || this.m_row[(int)((UIntPtr)14)] == null || this.m_row[(int)((UIntPtr)14)] is DBNull)
				{
					return false;
				}
				SPSite.BitField bitField = (SPSite.BitField)((int)this.m_row[(int)((UIntPtr)8)]);
				SPSite.BitField bitField2 = (SPSite.BitField)((int)this.m_row[(int)((UIntPtr)14)]);
				return (bitField & SPSite.BitField.writeLock) == SPSite.BitField.writeLock && (bitField2 & SPSite.BitField.writeLock) != SPSite.BitField.writeLock;
			}
		}

		// Token: 0x170038F6 RID: 14582
		// (get) Token: 0x0600BE43 RID: 48707 RVA: 0x004D0B50 File Offset: 0x004CED50
		public bool IsGradualDelete
		{
			get
			{
				if (base.ChangeType != SPChangeType.Delete)
				{
					return false;
				}
				object obj = this.m_row[(int)((UIntPtr)8)];
				if (obj == null || obj is DBNull)
				{
					return false;
				}
				if (obj is int)
				{
					int num = (int)obj;
					if ((num & 1) != 0)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x020012CC RID: 4812
		[Flags]
		private enum SPChangeSiteFlags
		{
			// Token: 0x0400700B RID: 28683
			None = 0,
			// Token: 0x0400700C RID: 28684
			GradualDelete = 1
		}
	}
}
