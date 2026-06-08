using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200338B RID: 13195
	internal enum SecurityResyncReason
	{
		// Token: 0x040196EC RID: 104172
		None,
		// Token: 0x040196ED RID: 104173
		SecurityStateTokenMismatch,
		// Token: 0x040196EE RID: 104174
		RoleAssignment,
		// Token: 0x040196EF RID: 104175
		RoleAdd,
		// Token: 0x040196F0 RID: 104176
		RoleDelete,
		// Token: 0x040196F1 RID: 104177
		RoleUpdate,
		// Token: 0x040196F2 RID: 104178
		GroupLimitHit,
		// Token: 0x040196F3 RID: 104179
		GroupDelete,
		// Token: 0x040196F4 RID: 104180
		UserDelete,
		// Token: 0x040196F5 RID: 104181
		SecurityPolicy,
		// Token: 0x040196F6 RID: 104182
		GroupMemberAddDelete,
		// Token: 0x040196F7 RID: 104183
		ScopeLimitHit,
		// Token: 0x040196F8 RID: 104184
		ScopeChange,
		// Token: 0x040196F9 RID: 104185
		SiteReadOnlyMode
	}
}
