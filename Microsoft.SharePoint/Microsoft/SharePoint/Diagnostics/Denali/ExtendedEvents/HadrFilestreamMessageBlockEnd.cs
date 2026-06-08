using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200295A RID: 10586
	internal sealed class HadrFilestreamMessageBlockEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CAD RID: 31917
		// (get) Token: 0x06019487 RID: 103559 RVA: 0x00933FF9 File Offset: 0x009321F9
		// (set) Token: 0x06019488 RID: 103560 RVA: 0x00934001 File Offset: 0x00932201
		public ulong SequenceNumber { get; set; }

		// Token: 0x17007CAE RID: 31918
		// (get) Token: 0x06019489 RID: 103561 RVA: 0x0093400A File Offset: 0x0093220A
		// (set) Token: 0x0601948A RID: 103562 RVA: 0x00934012 File Offset: 0x00932212
		public ulong ScanGeneration { get; set; }

		// Token: 0x17007CAF RID: 31919
		// (get) Token: 0x0601948B RID: 103563 RVA: 0x0093401B File Offset: 0x0093221B
		// (set) Token: 0x0601948C RID: 103564 RVA: 0x00934023 File Offset: 0x00932223
		public uint MessageSize { get; set; }

		// Token: 0x17007CB0 RID: 31920
		// (get) Token: 0x0601948D RID: 103565 RVA: 0x0093402C File Offset: 0x0093222C
		// (set) Token: 0x0601948E RID: 103566 RVA: 0x00934034 File Offset: 0x00932234
		public SqlserverHadrFilestreamXmitType TransferType { get; set; }

		// Token: 0x17007CB1 RID: 31921
		// (get) Token: 0x0601948F RID: 103567 RVA: 0x0093403D File Offset: 0x0093223D
		// (set) Token: 0x06019490 RID: 103568 RVA: 0x00934045 File Offset: 0x00932245
		public string LogBlockId { get; set; }

		// Token: 0x17007CB2 RID: 31922
		// (get) Token: 0x06019491 RID: 103569 RVA: 0x0093404E File Offset: 0x0093224E
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_message_block_end";
			}
		}

		// Token: 0x06019492 RID: 103570 RVA: 0x00934058 File Offset: 0x00932258
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ScanGeneration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MessageSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TransferType = (SqlserverHadrFilestreamXmitType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
