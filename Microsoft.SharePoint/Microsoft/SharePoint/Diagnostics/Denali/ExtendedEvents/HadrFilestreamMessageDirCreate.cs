using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200295B RID: 10587
	internal sealed class HadrFilestreamMessageDirCreate : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CB3 RID: 31923
		// (get) Token: 0x06019494 RID: 103572 RVA: 0x009340D9 File Offset: 0x009322D9
		// (set) Token: 0x06019495 RID: 103573 RVA: 0x009340E1 File Offset: 0x009322E1
		public ulong SequenceNumber { get; set; }

		// Token: 0x17007CB4 RID: 31924
		// (get) Token: 0x06019496 RID: 103574 RVA: 0x009340EA File Offset: 0x009322EA
		// (set) Token: 0x06019497 RID: 103575 RVA: 0x009340F2 File Offset: 0x009322F2
		public ulong ScanGeneration { get; set; }

		// Token: 0x17007CB5 RID: 31925
		// (get) Token: 0x06019498 RID: 103576 RVA: 0x009340FB File Offset: 0x009322FB
		// (set) Token: 0x06019499 RID: 103577 RVA: 0x00934103 File Offset: 0x00932303
		public uint MessageSize { get; set; }

		// Token: 0x17007CB6 RID: 31926
		// (get) Token: 0x0601949A RID: 103578 RVA: 0x0093410C File Offset: 0x0093230C
		// (set) Token: 0x0601949B RID: 103579 RVA: 0x00934114 File Offset: 0x00932314
		public int RootId { get; set; }

		// Token: 0x17007CB7 RID: 31927
		// (get) Token: 0x0601949C RID: 103580 RVA: 0x0093411D File Offset: 0x0093231D
		// (set) Token: 0x0601949D RID: 103581 RVA: 0x00934125 File Offset: 0x00932325
		public string TransactionId { get; set; }

		// Token: 0x17007CB8 RID: 31928
		// (get) Token: 0x0601949E RID: 103582 RVA: 0x0093412E File Offset: 0x0093232E
		// (set) Token: 0x0601949F RID: 103583 RVA: 0x00934136 File Offset: 0x00932336
		public string DirectoryPath { get; set; }

		// Token: 0x17007CB9 RID: 31929
		// (get) Token: 0x060194A0 RID: 103584 RVA: 0x0093413F File Offset: 0x0093233F
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_message_dir_create";
			}
		}

		// Token: 0x060194A1 RID: 103585 RVA: 0x00934148 File Offset: 0x00932348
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
				this.RootId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TransactionId = value;
				return;
			case 5:
				this.DirectoryPath = value;
				return;
			default:
				return;
			}
		}
	}
}
