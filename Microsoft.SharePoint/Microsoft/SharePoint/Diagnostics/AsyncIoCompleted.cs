using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AC9 RID: 10953
	internal sealed class AsyncIoCompleted : SqlExtendedEvent
	{
		// Token: 0x17008440 RID: 33856
		// (get) Token: 0x0601A4DD RID: 107741 RVA: 0x00945809 File Offset: 0x00943A09
		// (set) Token: 0x0601A4DE RID: 107742 RVA: 0x00945811 File Offset: 0x00943A11
		public ulong Offset { get; set; }

		// Token: 0x17008441 RID: 33857
		// (get) Token: 0x0601A4DF RID: 107743 RVA: 0x0094581A File Offset: 0x00943A1A
		// (set) Token: 0x0601A4E0 RID: 107744 RVA: 0x00945822 File Offset: 0x00943A22
		public long FileHandle { get; set; }

		// Token: 0x17008442 RID: 33858
		// (get) Token: 0x0601A4E1 RID: 107745 RVA: 0x0094582B File Offset: 0x00943A2B
		// (set) Token: 0x0601A4E2 RID: 107746 RVA: 0x00945833 File Offset: 0x00943A33
		public long CompletionRoutinePointer { get; set; }

		// Token: 0x17008443 RID: 33859
		// (get) Token: 0x0601A4E3 RID: 107747 RVA: 0x0094583C File Offset: 0x00943A3C
		// (set) Token: 0x0601A4E4 RID: 107748 RVA: 0x00945844 File Offset: 0x00943A44
		public long UserDataPointer { get; set; }

		// Token: 0x17008444 RID: 33860
		// (get) Token: 0x0601A4E5 RID: 107749 RVA: 0x0094584D File Offset: 0x00943A4D
		public override string EventName
		{
			get
			{
				return "sqlos.async_io_completed";
			}
		}

		// Token: 0x0601A4E6 RID: 107750 RVA: 0x00945854 File Offset: 0x00943A54
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileHandle = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CompletionRoutinePointer = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UserDataPointer = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
