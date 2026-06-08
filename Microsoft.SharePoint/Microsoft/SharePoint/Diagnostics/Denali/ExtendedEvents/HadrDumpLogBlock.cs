using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200294D RID: 10573
	internal sealed class HadrDumpLogBlock : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C60 RID: 31840
		// (get) Token: 0x060193E0 RID: 103392 RVA: 0x00933527 File Offset: 0x00931727
		// (set) Token: 0x060193E1 RID: 103393 RVA: 0x0093352F File Offset: 0x0093172F
		public ulong LogBlockId { get; set; }

		// Token: 0x17007C61 RID: 31841
		// (get) Token: 0x060193E2 RID: 103394 RVA: 0x00933538 File Offset: 0x00931738
		// (set) Token: 0x060193E3 RID: 103395 RVA: 0x00933540 File Offset: 0x00931740
		public uint LogBlockSize { get; set; }

		// Token: 0x17007C62 RID: 31842
		// (get) Token: 0x060193E4 RID: 103396 RVA: 0x00933549 File Offset: 0x00931749
		// (set) Token: 0x060193E5 RID: 103397 RVA: 0x00933551 File Offset: 0x00931751
		public uint LogBufferSize { get; set; }

		// Token: 0x17007C63 RID: 31843
		// (get) Token: 0x060193E6 RID: 103398 RVA: 0x0093355A File Offset: 0x0093175A
		// (set) Token: 0x060193E7 RID: 103399 RVA: 0x00933562 File Offset: 0x00931762
		public ulong FcSequence { get; set; }

		// Token: 0x17007C64 RID: 31844
		// (get) Token: 0x060193E8 RID: 103400 RVA: 0x0093356B File Offset: 0x0093176B
		// (set) Token: 0x060193E9 RID: 103401 RVA: 0x00933573 File Offset: 0x00931773
		public ulong ScanGeneration { get; set; }

		// Token: 0x17007C65 RID: 31845
		// (get) Token: 0x060193EA RID: 103402 RVA: 0x0093357C File Offset: 0x0093177C
		// (set) Token: 0x060193EB RID: 103403 RVA: 0x00933584 File Offset: 0x00931784
		public Guid MessageLogId { get; set; }

		// Token: 0x17007C66 RID: 31846
		// (get) Token: 0x060193EC RID: 103404 RVA: 0x0093358D File Offset: 0x0093178D
		// (set) Token: 0x060193ED RID: 103405 RVA: 0x00933595 File Offset: 0x00931795
		public byte[] LogBuffer { get; set; }

		// Token: 0x17007C67 RID: 31847
		// (get) Token: 0x060193EE RID: 103406 RVA: 0x0093359E File Offset: 0x0093179E
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_dump_log_block";
			}
		}

		// Token: 0x060193EF RID: 103407 RVA: 0x009335A8 File Offset: 0x009317A8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogBlockSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LogBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FcSequence = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ScanGeneration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.MessageLogId = Guid.Parse(value);
				return;
			case 6:
				this.LogBuffer = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
