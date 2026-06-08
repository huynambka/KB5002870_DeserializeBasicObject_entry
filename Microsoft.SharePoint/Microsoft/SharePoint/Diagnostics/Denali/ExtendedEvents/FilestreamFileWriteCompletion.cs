using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002916 RID: 10518
	internal sealed class FilestreamFileWriteCompletion : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B12 RID: 31506
		// (get) Token: 0x0601910D RID: 102669 RVA: 0x00930597 File Offset: 0x0092E797
		// (set) Token: 0x0601910E RID: 102670 RVA: 0x0093059F File Offset: 0x0092E79F
		public ushort CompletionCount { get; set; }

		// Token: 0x17007B13 RID: 31507
		// (get) Token: 0x0601910F RID: 102671 RVA: 0x009305A8 File Offset: 0x0092E7A8
		// (set) Token: 0x06019110 RID: 102672 RVA: 0x009305B0 File Offset: 0x0092E7B0
		public byte[] Offsets { get; set; }

		// Token: 0x17007B14 RID: 31508
		// (get) Token: 0x06019111 RID: 102673 RVA: 0x009305B9 File Offset: 0x0092E7B9
		// (set) Token: 0x06019112 RID: 102674 RVA: 0x009305C1 File Offset: 0x0092E7C1
		public byte[] Sizes { get; set; }

		// Token: 0x17007B15 RID: 31509
		// (get) Token: 0x06019113 RID: 102675 RVA: 0x009305CA File Offset: 0x0092E7CA
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_write_completion";
			}
		}

		// Token: 0x06019114 RID: 102676 RVA: 0x009305D4 File Offset: 0x0092E7D4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CompletionCount = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Offsets = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 2:
				this.Sizes = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
