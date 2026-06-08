using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002832 RID: 10290
	internal sealed class AsyncIoCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x1700759F RID: 30111
		// (get) Token: 0x06018543 RID: 99651 RVA: 0x00923D59 File Offset: 0x00921F59
		// (set) Token: 0x06018544 RID: 99652 RVA: 0x00923D61 File Offset: 0x00921F61
		public ulong Offset { get; set; }

		// Token: 0x170075A0 RID: 30112
		// (get) Token: 0x06018545 RID: 99653 RVA: 0x00923D6A File Offset: 0x00921F6A
		// (set) Token: 0x06018546 RID: 99654 RVA: 0x00923D72 File Offset: 0x00921F72
		public string FileHandle { get; set; }

		// Token: 0x170075A1 RID: 30113
		// (get) Token: 0x06018547 RID: 99655 RVA: 0x00923D7B File Offset: 0x00921F7B
		// (set) Token: 0x06018548 RID: 99656 RVA: 0x00923D83 File Offset: 0x00921F83
		public string CompletionRoutinePointer { get; set; }

		// Token: 0x170075A2 RID: 30114
		// (get) Token: 0x06018549 RID: 99657 RVA: 0x00923D8C File Offset: 0x00921F8C
		// (set) Token: 0x0601854A RID: 99658 RVA: 0x00923D94 File Offset: 0x00921F94
		public string UserDataPointer { get; set; }

		// Token: 0x170075A3 RID: 30115
		// (get) Token: 0x0601854B RID: 99659 RVA: 0x00923D9D File Offset: 0x00921F9D
		public override string EventName
		{
			get
			{
				return "sqlos.async_io_completed";
			}
		}

		// Token: 0x0601854C RID: 99660 RVA: 0x00923DA4 File Offset: 0x00921FA4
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
