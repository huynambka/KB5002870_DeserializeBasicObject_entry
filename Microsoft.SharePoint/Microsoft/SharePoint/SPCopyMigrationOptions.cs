using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200165C RID: 5724
	[ClientCallableType(ServerTypeId = "{E9C85D2D-0451-4B77-AE22-76365A2E9F0C}", ValueObject = true, Name = "CopyMigrationOptions")]
	[SubsetCallableType]
	public class SPCopyMigrationOptions
	{
		// Token: 0x170046F7 RID: 18167
		// (get) Token: 0x0600E87E RID: 59518 RVA: 0x005B1B9A File Offset: 0x005AFD9A
		// (set) Token: 0x0600E87F RID: 59519 RVA: 0x005B1BA2 File Offset: 0x005AFDA2
		[ClientCallable]
		public bool IgnoreVersionHistory { get; set; }

		// Token: 0x170046F8 RID: 18168
		// (get) Token: 0x0600E880 RID: 59520 RVA: 0x005B1BAB File Offset: 0x005AFDAB
		// (set) Token: 0x0600E881 RID: 59521 RVA: 0x005B1BB3 File Offset: 0x005AFDB3
		[ClientCallable]
		public bool IsMoveMode { get; set; }

		// Token: 0x170046F9 RID: 18169
		// (get) Token: 0x0600E882 RID: 59522 RVA: 0x005B1BBC File Offset: 0x005AFDBC
		// (set) Token: 0x0600E883 RID: 59523 RVA: 0x005B1BC4 File Offset: 0x005AFDC4
		[ClientCallable]
		public bool AllowSchemaMismatch { get; set; }

		// Token: 0x170046FA RID: 18170
		// (get) Token: 0x0600E884 RID: 59524 RVA: 0x005B1BCD File Offset: 0x005AFDCD
		// (set) Token: 0x0600E885 RID: 59525 RVA: 0x005B1BD5 File Offset: 0x005AFDD5
		[ClientCallable]
		public bool AllowSmallerVersionLimitOnDestination { get; set; }

		// Token: 0x170046FB RID: 18171
		// (get) Token: 0x0600E886 RID: 59526 RVA: 0x005B1BDE File Offset: 0x005AFDDE
		// (set) Token: 0x0600E887 RID: 59527 RVA: 0x005B1BE6 File Offset: 0x005AFDE6
		[ClientCallable]
		public SPMigrationNameConflictBehavior NameConflictBehavior { get; set; }
	}
}
