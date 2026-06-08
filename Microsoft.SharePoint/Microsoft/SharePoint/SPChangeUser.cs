using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012D4 RID: 4820
	[SubsetCallableType]
	[ClientCallableType(Name = "ChangeUser", ServerTypeId = "{9bcb7adb-5a47-426e-886f-3ce841554cd9}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPChangeUser : SPChange
	{
		// Token: 0x0600BE66 RID: 48742 RVA: 0x004D0FB4 File Offset: 0x004CF1B4
		internal SPChangeUser(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x17003913 RID: 14611
		// (get) Token: 0x0600BE67 RID: 48743 RVA: 0x004D0FBF File Offset: 0x004CF1BF
		[ClientCallable(Name = "UserId")]
		public int Id
		{
			get
			{
				return (int)this.m_row[(int)((UIntPtr)8)];
			}
		}

		// Token: 0x17003914 RID: 14612
		// (get) Token: 0x0600BE68 RID: 48744 RVA: 0x004D0FD0 File Offset: 0x004CF1D0
		[ClientCallable]
		public bool Activate
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)5)];
				if (obj is int)
				{
					int num = (int)obj;
					if (num == this.Id)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17003915 RID: 14613
		// (get) Token: 0x0600BE69 RID: 48745 RVA: 0x004D1004 File Offset: 0x004CF204
		public bool IsSiteAdminChange
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)14)];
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

		// Token: 0x17003916 RID: 14614
		// (get) Token: 0x0600BE6A RID: 48746 RVA: 0x004D1034 File Offset: 0x004CF234
		internal bool RequiresSiteLevelSecurityUpdate
		{
			get
			{
				if (base.ChangeType != SPChangeType.Delete)
				{
					throw new NotSupportedException();
				}
				object obj = this.m_row[(int)((UIntPtr)14)];
				if (obj is int)
				{
					int num = (int)obj;
					if ((num & 2) == 0)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x020012D5 RID: 4821
		[Flags]
		private enum SPChangeUserFlags
		{
			// Token: 0x04007012 RID: 28690
			None = 0,
			// Token: 0x04007013 RID: 28691
			SiteAdminChange = 1,
			// Token: 0x04007014 RID: 28692
			RequiresSiteLevelSecurityUpdate = 2
		}
	}
}
