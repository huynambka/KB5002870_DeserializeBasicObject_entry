using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012D6 RID: 4822
	[SubsetCallableType]
	[ClientCallableType(Name = "ChangeGroup", ServerTypeId = "{8c377687-4e62-4ddb-b244-20a832de16dd}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPChangeGroup : SPChange
	{
		// Token: 0x0600BE6B RID: 48747 RVA: 0x004D1072 File Offset: 0x004CF272
		internal SPChangeGroup(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x17003917 RID: 14615
		// (get) Token: 0x0600BE6C RID: 48748 RVA: 0x004D107D File Offset: 0x004CF27D
		[ClientCallable(Name = "GroupId")]
		public int Id
		{
			get
			{
				return (int)this.m_row[(int)((UIntPtr)8)];
			}
		}

		// Token: 0x17003918 RID: 14616
		// (get) Token: 0x0600BE6D RID: 48749 RVA: 0x004D108D File Offset: 0x004CF28D
		public int UserId
		{
			get
			{
				if (base.ChangeType == SPChangeType.MemberAdd || base.ChangeType == SPChangeType.MemberDelete)
				{
					return (int)this.m_row[(int)((UIntPtr)5)];
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17003919 RID: 14617
		// (get) Token: 0x0600BE6E RID: 48750 RVA: 0x004D10B8 File Offset: 0x004CF2B8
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
					if ((num & 1) == 0)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x020012D7 RID: 4823
		[Flags]
		private enum SPChangeGroupFlags
		{
			// Token: 0x04007016 RID: 28694
			None = 0,
			// Token: 0x04007017 RID: 28695
			RequiresSiteLevelSecurityUpdate = 1
		}
	}
}
