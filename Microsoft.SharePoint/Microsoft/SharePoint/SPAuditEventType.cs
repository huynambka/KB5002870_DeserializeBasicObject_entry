using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001291 RID: 4753
	public enum SPAuditEventType
	{
		// Token: 0x04006EF9 RID: 28409
		CheckOut = 1,
		// Token: 0x04006EFA RID: 28410
		CheckIn,
		// Token: 0x04006EFB RID: 28411
		View,
		// Token: 0x04006EFC RID: 28412
		Delete,
		// Token: 0x04006EFD RID: 28413
		Update,
		// Token: 0x04006EFE RID: 28414
		ProfileChange,
		// Token: 0x04006EFF RID: 28415
		ChildDelete,
		// Token: 0x04006F00 RID: 28416
		SchemaChange,
		// Token: 0x04006F01 RID: 28417
		Undelete = 10,
		// Token: 0x04006F02 RID: 28418
		Workflow,
		// Token: 0x04006F03 RID: 28419
		Copy,
		// Token: 0x04006F04 RID: 28420
		Move,
		// Token: 0x04006F05 RID: 28421
		AuditMaskChange,
		// Token: 0x04006F06 RID: 28422
		Search,
		// Token: 0x04006F07 RID: 28423
		ChildMove,
		// Token: 0x04006F08 RID: 28424
		FileFragmentWrite,
		// Token: 0x04006F09 RID: 28425
		SecGroupCreate = 30,
		// Token: 0x04006F0A RID: 28426
		SecGroupDelete,
		// Token: 0x04006F0B RID: 28427
		SecGroupMemberAdd,
		// Token: 0x04006F0C RID: 28428
		SecGroupMemberDel,
		// Token: 0x04006F0D RID: 28429
		SecRoleDefCreate,
		// Token: 0x04006F0E RID: 28430
		SecRoleDefDelete,
		// Token: 0x04006F0F RID: 28431
		SecRoleDefModify,
		// Token: 0x04006F10 RID: 28432
		SecRoleDefBreakInherit,
		// Token: 0x04006F11 RID: 28433
		SecRoleBindUpdate,
		// Token: 0x04006F12 RID: 28434
		SecRoleBindInherit,
		// Token: 0x04006F13 RID: 28435
		SecRoleBindBreakInherit,
		// Token: 0x04006F14 RID: 28436
		EventsDeleted = 50,
		// Token: 0x04006F15 RID: 28437
		AppPermissionGrant,
		// Token: 0x04006F16 RID: 28438
		AppPermissionDelete,
		// Token: 0x04006F17 RID: 28439
		Custom = 100
	}
}
