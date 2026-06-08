using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200160D RID: 5645
	[ClientCallableType(Name = "RoleDefinitionCreationInformation", ServerTypeId = "{59eddf82-1018-4677-8067-69e16efd3495}", ValueObject = true)]
	internal class SPRoleDefinitionCreationInformation
	{
		// Token: 0x1700464C RID: 17996
		// (get) Token: 0x0600E61F RID: 58911 RVA: 0x005A6763 File Offset: 0x005A4963
		// (set) Token: 0x0600E620 RID: 58912 RVA: 0x005A676B File Offset: 0x005A496B
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallableConstraint(FixedId = "regex", Type = ClientCallableConstraintType.RegularExpression, Value = "^[^\\[\\]/\\\\:\\|<>\\+=;,\\?\\*'@]*$")]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x1700464D RID: 17997
		// (get) Token: 0x0600E621 RID: 58913 RVA: 0x005A6774 File Offset: 0x005A4974
		// (set) Token: 0x0600E622 RID: 58914 RVA: 0x005A677C File Offset: 0x005A497C
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 512)]
		public string Description
		{
			get
			{
				return this.m_description;
			}
			set
			{
				this.m_description = value;
			}
		}

		// Token: 0x1700464E RID: 17998
		// (get) Token: 0x0600E623 RID: 58915 RVA: 0x005A6785 File Offset: 0x005A4985
		// (set) Token: 0x0600E624 RID: 58916 RVA: 0x005A678D File Offset: 0x005A498D
		[ClientCallable]
		public int Order
		{
			get
			{
				return this.m_order;
			}
			set
			{
				this.m_order = value;
			}
		}

		// Token: 0x1700464F RID: 17999
		// (get) Token: 0x0600E625 RID: 58917 RVA: 0x005A6796 File Offset: 0x005A4996
		// (set) Token: 0x0600E626 RID: 58918 RVA: 0x005A679E File Offset: 0x005A499E
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(Name = "BasePermissions")]
		public SPBasePermissions_Client BasePermissions
		{
			get
			{
				return this.m_permissionMask;
			}
			set
			{
				this.m_permissionMask = value;
			}
		}

		// Token: 0x040090BA RID: 37050
		private string m_name;

		// Token: 0x040090BB RID: 37051
		private string m_description;

		// Token: 0x040090BC RID: 37052
		private int m_order;

		// Token: 0x040090BD RID: 37053
		private SPBasePermissions_Client m_permissionMask;
	}
}
