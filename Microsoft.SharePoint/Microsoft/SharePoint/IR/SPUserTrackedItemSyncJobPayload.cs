using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001C00 RID: 7168
	internal class SPUserTrackedItemSyncJobPayload
	{
		// Token: 0x170056F0 RID: 22256
		// (get) Token: 0x06011D07 RID: 72967 RVA: 0x006E3FD1 File Offset: 0x006E21D1
		// (set) Token: 0x06011D08 RID: 72968 RVA: 0x006E3FD9 File Offset: 0x006E21D9
		public DateTime TimeInitiallyScheduled { get; set; }

		// Token: 0x170056F1 RID: 22257
		// (get) Token: 0x06011D09 RID: 72969 RVA: 0x006E3FE2 File Offset: 0x006E21E2
		// (set) Token: 0x06011D0A RID: 72970 RVA: 0x006E3FEA File Offset: 0x006E21EA
		public int RunCount { get; set; }

		// Token: 0x170056F2 RID: 22258
		// (get) Token: 0x06011D0B RID: 72971 RVA: 0x006E3FF3 File Offset: 0x006E21F3
		// (set) Token: 0x06011D0C RID: 72972 RVA: 0x006E3FFB File Offset: 0x006E21FB
		public int WaitTimeBeforeNextRun { get; set; }

		// Token: 0x06011D0D RID: 72973 RVA: 0x006E4004 File Offset: 0x006E2204
		public SPUserTrackedItemSyncJobPayload()
		{
			this.WaitTimeBeforeNextRun = 360;
		}

		// Token: 0x06011D0E RID: 72974 RVA: 0x006E4017 File Offset: 0x006E2217
		internal static SPUserTrackedItemSyncJobPayload Deserialize(string text)
		{
			return JsonConvert.DeserializeObject<SPUserTrackedItemSyncJobPayload>(text);
		}

		// Token: 0x06011D0F RID: 72975 RVA: 0x006E401F File Offset: 0x006E221F
		internal string Serialize()
		{
			return JsonConvert.SerializeObject(this);
		}
	}
}
