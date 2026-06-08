using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BD6 RID: 7126
	internal class SyncStatusHandler : BaseHandler
	{
		// Token: 0x06011B4B RID: 72523 RVA: 0x006D89E8 File Offset: 0x006D6BE8
		internal SyncStatusHandler()
			: this(DateTime.UtcNow, false, null)
		{
		}

		// Token: 0x06011B4C RID: 72524 RVA: 0x006D8A0C File Offset: 0x006D6C0C
		internal SyncStatusHandler(DateTime syncDateTime, bool inaccessible, DateTime? inaccessibleDateTime = null)
		{
			if (!SPKillSwitch.IsActivated(SyncStatusHandler.InaccessibleDateTimeKillSwitch, "1/10/2018", "Pass inaccessible date explicitly."))
			{
				if (inaccessible && inaccessibleDateTime == null)
				{
					throw new ArgumentException("Must specify inaccessibleDateTime for inaccessible item.");
				}
				this.inaccessibleDateTime = inaccessibleDateTime;
			}
			this.syncDateTime = syncDateTime;
			this.inaccessible = inaccessible;
		}

		// Token: 0x06011B4D RID: 72525 RVA: 0x006D8A61 File Offset: 0x006D6C61
		internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
		{
			this.UpdateIRReference(aIRReference);
		}

		// Token: 0x06011B4E RID: 72526 RVA: 0x006D8A6C File Offset: 0x006D6C6C
		internal void UpdateIRReference(IRReference aIRReference)
		{
			if (!SPKillSwitch.IsActivated(SyncStatusHandler.InaccessibleDateTimeKillSwitch, "1/10/2018", "Pass inaccessible date explicitly."))
			{
				if (this.inaccessible && this.inaccessibleDateTime != null)
				{
					aIRReference.InaccessibleDateTime = this.inaccessibleDateTime.Value;
				}
			}
			else if (this.inaccessible)
			{
				aIRReference.InaccessibleDateTime = this.syncDateTime;
			}
			aIRReference.Inaccessible = this.inaccessible;
			aIRReference.LastSyncDateTime = this.syncDateTime;
		}

		// Token: 0x0400B9DF RID: 47583
		private readonly DateTime syncDateTime;

		// Token: 0x0400B9E0 RID: 47584
		private readonly bool inaccessible;

		// Token: 0x0400B9E1 RID: 47585
		private DateTime? inaccessibleDateTime;

		// Token: 0x0400B9E2 RID: 47586
		private static readonly Guid InaccessibleDateTimeKillSwitch = new Guid("{D0D5135A-B7C6-4BC0-988D-159260CCBB91}");
	}
}
