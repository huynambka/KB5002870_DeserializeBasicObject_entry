using System;

namespace Microsoft.Office.Audit.Schema.Sway
{
	// Token: 0x02000314 RID: 788
	public enum SwayAuditOperation
	{
		// Token: 0x04001ABB RID: 6843
		SwayLogin,
		// Token: 0x04001ABC RID: 6844
		SwayCreate,
		// Token: 0x04001ABD RID: 6845
		SwayDelete,
		// Token: 0x04001ABE RID: 6846
		SwayView,
		// Token: 0x04001ABF RID: 6847
		SwayEdit,
		// Token: 0x04001AC0 RID: 6848
		SwayDuplicate,
		// Token: 0x04001AC1 RID: 6849
		SwayChangeOwner,
		// Token: 0x04001AC2 RID: 6850
		SwayShare,
		// Token: 0x04001AC3 RID: 6851
		SwayChangeShareLevel,
		// Token: 0x04001AC4 RID: 6852
		SwayRevokeShare,
		// Token: 0x04001AC5 RID: 6853
		SwayEnableDuplication,
		// Token: 0x04001AC6 RID: 6854
		SwayDisableDuplication,
		// Token: 0x04001AC7 RID: 6855
		SwayServiceOn,
		// Token: 0x04001AC8 RID: 6856
		SwayServiceOff,
		// Token: 0x04001AC9 RID: 6857
		SwayExternalSharingOn,
		// Token: 0x04001ACA RID: 6858
		SwayExternalSharingOff
	}
}
