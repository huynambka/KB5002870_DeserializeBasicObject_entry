using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002959 RID: 10585
	internal sealed class HadrFilestreamLogInterpreter : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CA7 RID: 31911
		// (get) Token: 0x0601947A RID: 103546 RVA: 0x00933F19 File Offset: 0x00932119
		// (set) Token: 0x0601947B RID: 103547 RVA: 0x00933F21 File Offset: 0x00932121
		public uint DatabaseId { get; set; }

		// Token: 0x17007CA8 RID: 31912
		// (get) Token: 0x0601947C RID: 103548 RVA: 0x00933F2A File Offset: 0x0093212A
		// (set) Token: 0x0601947D RID: 103549 RVA: 0x00933F32 File Offset: 0x00932132
		public ushort TotalRecords { get; set; }

		// Token: 0x17007CA9 RID: 31913
		// (get) Token: 0x0601947E RID: 103550 RVA: 0x00933F3B File Offset: 0x0093213B
		// (set) Token: 0x0601947F RID: 103551 RVA: 0x00933F43 File Offset: 0x00932143
		public uint FilestreamChunkRecords { get; set; }

		// Token: 0x17007CAA RID: 31914
		// (get) Token: 0x06019480 RID: 103552 RVA: 0x00933F4C File Offset: 0x0093214C
		// (set) Token: 0x06019481 RID: 103553 RVA: 0x00933F54 File Offset: 0x00932154
		public uint TransactionAbortRecords { get; set; }

		// Token: 0x17007CAB RID: 31915
		// (get) Token: 0x06019482 RID: 103554 RVA: 0x00933F5D File Offset: 0x0093215D
		// (set) Token: 0x06019483 RID: 103555 RVA: 0x00933F65 File Offset: 0x00932165
		public string LogBlockId { get; set; }

		// Token: 0x17007CAC RID: 31916
		// (get) Token: 0x06019484 RID: 103556 RVA: 0x00933F6E File Offset: 0x0093216E
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_log_interpreter";
			}
		}

		// Token: 0x06019485 RID: 103557 RVA: 0x00933F78 File Offset: 0x00932178
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TotalRecords = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FilestreamChunkRecords = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TransactionAbortRecords = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.LogBlockId = value;
				return;
			default:
				return;
			}
		}
	}
}
