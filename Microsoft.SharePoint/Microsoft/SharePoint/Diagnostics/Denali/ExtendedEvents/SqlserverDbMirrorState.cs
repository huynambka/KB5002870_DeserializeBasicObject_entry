using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002762 RID: 10082
	internal enum SqlserverDbMirrorState
	{
		// Token: 0x0400F82A RID: 63530
		AutomaticFailover = 8,
		// Token: 0x0400F82B RID: 63531
		Disabled,
		// Token: 0x0400F82C RID: 63532
		ManualFailover = 7,
		// Token: 0x0400F82D RID: 63533
		NoQuorum = 10,
		// Token: 0x0400F82E RID: 63534
		NotificationCount = 14,
		// Token: 0x0400F82F RID: 63535
		NullNotification = 0,
		// Token: 0x0400F830 RID: 63536
		PrimaryCatchingUp = 13,
		// Token: 0x0400F831 RID: 63537
		PrimaryDied = 5,
		// Token: 0x0400F832 RID: 63538
		PrimaryRunningExposed = 12,
		// Token: 0x0400F833 RID: 63539
		SecondaryCatchingUp = 11,
		// Token: 0x0400F834 RID: 63540
		SecondaryDied = 6,
		// Token: 0x0400F835 RID: 63541
		ShippingAsPrimary = 1,
		// Token: 0x0400F836 RID: 63542
		ShippingAsPrimaryNoWitness,
		// Token: 0x0400F837 RID: 63543
		ShippingAsSecondary,
		// Token: 0x0400F838 RID: 63544
		ShippingAsSecondaryNoWitness
	}
}
