using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200294E RID: 10574
	internal sealed class HadrDumpLogProgress : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C68 RID: 31848
		// (get) Token: 0x060193F1 RID: 103409 RVA: 0x00933655 File Offset: 0x00931855
		// (set) Token: 0x060193F2 RID: 103410 RVA: 0x0093365D File Offset: 0x0093185D
		public ulong LastShippedLogBlockId { get; set; }

		// Token: 0x17007C69 RID: 31849
		// (get) Token: 0x060193F3 RID: 103411 RVA: 0x00933666 File Offset: 0x00931866
		// (set) Token: 0x060193F4 RID: 103412 RVA: 0x0093366E File Offset: 0x0093186E
		public uint LastShippedLogBlockSize { get; set; }

		// Token: 0x17007C6A RID: 31850
		// (get) Token: 0x060193F5 RID: 103413 RVA: 0x00933677 File Offset: 0x00931877
		// (set) Token: 0x060193F6 RID: 103414 RVA: 0x0093367F File Offset: 0x0093187F
		public ulong SequenceNum { get; set; }

		// Token: 0x17007C6B RID: 31851
		// (get) Token: 0x060193F7 RID: 103415 RVA: 0x00933688 File Offset: 0x00931888
		// (set) Token: 0x060193F8 RID: 103416 RVA: 0x00933690 File Offset: 0x00931890
		public ulong TargetRedo { get; set; }

		// Token: 0x17007C6C RID: 31852
		// (get) Token: 0x060193F9 RID: 103417 RVA: 0x00933699 File Offset: 0x00931899
		// (set) Token: 0x060193FA RID: 103418 RVA: 0x009336A1 File Offset: 0x009318A1
		public ulong RedoRate { get; set; }

		// Token: 0x17007C6D RID: 31853
		// (get) Token: 0x060193FB RID: 103419 RVA: 0x009336AA File Offset: 0x009318AA
		// (set) Token: 0x060193FC RID: 103420 RVA: 0x009336B2 File Offset: 0x009318B2
		public ulong RedoQueueSize { get; set; }

		// Token: 0x17007C6E RID: 31854
		// (get) Token: 0x060193FD RID: 103421 RVA: 0x009336BB File Offset: 0x009318BB
		// (set) Token: 0x060193FE RID: 103422 RVA: 0x009336C3 File Offset: 0x009318C3
		public ulong ScanGeneration { get; set; }

		// Token: 0x17007C6F RID: 31855
		// (get) Token: 0x060193FF RID: 103423 RVA: 0x009336CC File Offset: 0x009318CC
		// (set) Token: 0x06019400 RID: 103424 RVA: 0x009336D4 File Offset: 0x009318D4
		public bool IsSendWatermark { get; set; }

		// Token: 0x17007C70 RID: 31856
		// (get) Token: 0x06019401 RID: 103425 RVA: 0x009336DD File Offset: 0x009318DD
		// (set) Token: 0x06019402 RID: 103426 RVA: 0x009336E5 File Offset: 0x009318E5
		public string LastRedoneLsn { get; set; }

		// Token: 0x17007C71 RID: 31857
		// (get) Token: 0x06019403 RID: 103427 RVA: 0x009336EE File Offset: 0x009318EE
		// (set) Token: 0x06019404 RID: 103428 RVA: 0x009336F6 File Offset: 0x009318F6
		public string HardenedLsn { get; set; }

		// Token: 0x17007C72 RID: 31858
		// (get) Token: 0x06019405 RID: 103429 RVA: 0x009336FF File Offset: 0x009318FF
		// (set) Token: 0x06019406 RID: 103430 RVA: 0x00933707 File Offset: 0x00931907
		public string TruncationLsn { get; set; }

		// Token: 0x17007C73 RID: 31859
		// (get) Token: 0x06019407 RID: 103431 RVA: 0x00933710 File Offset: 0x00931910
		// (set) Token: 0x06019408 RID: 103432 RVA: 0x00933718 File Offset: 0x00931918
		public string EndOfLogLsn { get; set; }

		// Token: 0x17007C74 RID: 31860
		// (get) Token: 0x06019409 RID: 103433 RVA: 0x00933721 File Offset: 0x00931921
		// (set) Token: 0x0601940A RID: 103434 RVA: 0x00933729 File Offset: 0x00931929
		public Guid MessageLogId { get; set; }

		// Token: 0x17007C75 RID: 31861
		// (get) Token: 0x0601940B RID: 103435 RVA: 0x00933732 File Offset: 0x00931932
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_dump_log_progress";
			}
		}

		// Token: 0x0601940C RID: 103436 RVA: 0x0093373C File Offset: 0x0093193C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LastShippedLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LastShippedLogBlockSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.SequenceNum = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TargetRedo = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.RedoRate = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.RedoQueueSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ScanGeneration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.IsSendWatermark = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.LastRedoneLsn = value;
				return;
			case 9:
				this.HardenedLsn = value;
				return;
			case 10:
				this.TruncationLsn = value;
				return;
			case 11:
				this.EndOfLogLsn = value;
				return;
			case 12:
				this.MessageLogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
