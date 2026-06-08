using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020012C0 RID: 4800
	[ClientCallableType(Name = "ChangeType", ServerTypeId = "{dc90936b-e6fd-45dd-b1c6-431d497ecd70}")]
	[SubsetCallableType]
	public enum SPChangeType
	{
		// Token: 0x04006FCE RID: 28622
		NoChange,
		// Token: 0x04006FCF RID: 28623
		Add,
		// Token: 0x04006FD0 RID: 28624
		Update,
		// Token: 0x04006FD1 RID: 28625
		[ClientCallable(Name = "DeleteObject")]
		Delete,
		// Token: 0x04006FD2 RID: 28626
		Rename,
		// Token: 0x04006FD3 RID: 28627
		MoveAway,
		// Token: 0x04006FD4 RID: 28628
		MoveInto,
		// Token: 0x04006FD5 RID: 28629
		Restore,
		// Token: 0x04006FD6 RID: 28630
		RoleAdd,
		// Token: 0x04006FD7 RID: 28631
		RoleDelete,
		// Token: 0x04006FD8 RID: 28632
		RoleUpdate,
		// Token: 0x04006FD9 RID: 28633
		AssignmentAdd,
		// Token: 0x04006FDA RID: 28634
		AssignmentDelete,
		// Token: 0x04006FDB RID: 28635
		MemberAdd,
		// Token: 0x04006FDC RID: 28636
		MemberDelete,
		// Token: 0x04006FDD RID: 28637
		SystemUpdate,
		// Token: 0x04006FDE RID: 28638
		Navigation,
		// Token: 0x04006FDF RID: 28639
		ScopeAdd,
		// Token: 0x04006FE0 RID: 28640
		ScopeDelete,
		// Token: 0x04006FE1 RID: 28641
		ListContentTypeAdd,
		// Token: 0x04006FE2 RID: 28642
		ListContentTypeDelete,
		// Token: 0x04006FE3 RID: 28643
		Dirty,
		// Token: 0x04006FE4 RID: 28644
		Activity
	}
}
