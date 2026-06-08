using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ACA RID: 10954
	internal sealed class AsyncIoRequested : SqlExtendedEvent
	{
		// Token: 0x17008445 RID: 33861
		// (get) Token: 0x0601A4E8 RID: 107752 RVA: 0x009458C9 File Offset: 0x00943AC9
		// (set) Token: 0x0601A4E9 RID: 107753 RVA: 0x009458D1 File Offset: 0x00943AD1
		public ulong Offset { get; set; }

		// Token: 0x17008446 RID: 33862
		// (get) Token: 0x0601A4EA RID: 107754 RVA: 0x009458DA File Offset: 0x00943ADA
		// (set) Token: 0x0601A4EB RID: 107755 RVA: 0x009458E2 File Offset: 0x00943AE2
		public long FileHandle { get; set; }

		// Token: 0x17008447 RID: 33863
		// (get) Token: 0x0601A4EC RID: 107756 RVA: 0x009458EB File Offset: 0x00943AEB
		// (set) Token: 0x0601A4ED RID: 107757 RVA: 0x009458F3 File Offset: 0x00943AF3
		public long CompletionRoutinePointer { get; set; }

		// Token: 0x17008448 RID: 33864
		// (get) Token: 0x0601A4EE RID: 107758 RVA: 0x009458FC File Offset: 0x00943AFC
		// (set) Token: 0x0601A4EF RID: 107759 RVA: 0x00945904 File Offset: 0x00943B04
		public long UserDataPointer { get; set; }

		// Token: 0x17008449 RID: 33865
		// (get) Token: 0x0601A4F0 RID: 107760 RVA: 0x0094590D File Offset: 0x00943B0D
		public override string EventName
		{
			get
			{
				return "sqlos.async_io_requested";
			}
		}

		// Token: 0x0601A4F1 RID: 107761 RVA: 0x00945914 File Offset: 0x00943B14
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
