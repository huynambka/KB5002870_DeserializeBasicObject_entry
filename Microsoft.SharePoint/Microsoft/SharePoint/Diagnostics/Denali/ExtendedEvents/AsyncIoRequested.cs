using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002833 RID: 10291
	internal sealed class AsyncIoRequested : SqlDenaliExtendedEvent
	{
		// Token: 0x170075A4 RID: 30116
		// (get) Token: 0x0601854E RID: 99662 RVA: 0x00923DFB File Offset: 0x00921FFB
		// (set) Token: 0x0601854F RID: 99663 RVA: 0x00923E03 File Offset: 0x00922003
		public ulong Offset { get; set; }

		// Token: 0x170075A5 RID: 30117
		// (get) Token: 0x06018550 RID: 99664 RVA: 0x00923E0C File Offset: 0x0092200C
		// (set) Token: 0x06018551 RID: 99665 RVA: 0x00923E14 File Offset: 0x00922014
		public string FileHandle { get; set; }

		// Token: 0x170075A6 RID: 30118
		// (get) Token: 0x06018552 RID: 99666 RVA: 0x00923E1D File Offset: 0x0092201D
		// (set) Token: 0x06018553 RID: 99667 RVA: 0x00923E25 File Offset: 0x00922025
		public string CompletionRoutinePointer { get; set; }

		// Token: 0x170075A7 RID: 30119
		// (get) Token: 0x06018554 RID: 99668 RVA: 0x00923E2E File Offset: 0x0092202E
		// (set) Token: 0x06018555 RID: 99669 RVA: 0x00923E36 File Offset: 0x00922036
		public string UserDataPointer { get; set; }

		// Token: 0x170075A8 RID: 30120
		// (get) Token: 0x06018556 RID: 99670 RVA: 0x00923E3F File Offset: 0x0092203F
		public override string EventName
		{
			get
			{
				return "sqlos.async_io_requested";
			}
		}

		// Token: 0x06018557 RID: 99671 RVA: 0x00923E48 File Offset: 0x00922048
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileHandle = value;
				return;
			case 2:
				this.CompletionRoutinePointer = value;
				return;
			case 3:
				this.UserDataPointer = value;
				return;
			default:
				return;
			}
		}
	}
}
