using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003427 RID: 13351
	internal class CollabVectorClockResult : SyncQueryResults
	{
		// Token: 0x0601F27C RID: 127612 RVA: 0x00AB6BF2 File Offset: 0x00AB4DF2
		public CollabVectorClockResult(string collabVectorClock, SyncRecord syncRecord)
		{
			this.CollabVectorClock = collabVectorClock;
			base.RootRecord = syncRecord;
		}

		// Token: 0x1700A096 RID: 41110
		// (get) Token: 0x0601F27D RID: 127613 RVA: 0x00AB6C08 File Offset: 0x00AB4E08
		// (set) Token: 0x0601F27E RID: 127614 RVA: 0x00AB6C10 File Offset: 0x00AB4E10
		public string CollabVectorClock { get; set; }
	}
}
