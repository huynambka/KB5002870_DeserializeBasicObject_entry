using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200295D RID: 10589
	internal sealed class HadrFilestreamMessageFileWrite : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CC1 RID: 31937
		// (get) Token: 0x060194B2 RID: 103602 RVA: 0x009342DB File Offset: 0x009324DB
		// (set) Token: 0x060194B3 RID: 103603 RVA: 0x009342E3 File Offset: 0x009324E3
		public ulong SequenceNumber { get; set; }

		// Token: 0x17007CC2 RID: 31938
		// (get) Token: 0x060194B4 RID: 103604 RVA: 0x009342EC File Offset: 0x009324EC
		// (set) Token: 0x060194B5 RID: 103605 RVA: 0x009342F4 File Offset: 0x009324F4
		public ulong ScanGeneration { get; set; }

		// Token: 0x17007CC3 RID: 31939
		// (get) Token: 0x060194B6 RID: 103606 RVA: 0x009342FD File Offset: 0x009324FD
		// (set) Token: 0x060194B7 RID: 103607 RVA: 0x00934305 File Offset: 0x00932505
		public uint MessageSize { get; set; }

		// Token: 0x17007CC4 RID: 31940
		// (get) Token: 0x060194B8 RID: 103608 RVA: 0x0093430E File Offset: 0x0093250E
		// (set) Token: 0x060194B9 RID: 103609 RVA: 0x00934316 File Offset: 0x00932516
		public int RootId { get; set; }

		// Token: 0x17007CC5 RID: 31941
		// (get) Token: 0x060194BA RID: 103610 RVA: 0x0093431F File Offset: 0x0093251F
		// (set) Token: 0x060194BB RID: 103611 RVA: 0x00934327 File Offset: 0x00932527
		public ulong DataOffset { get; set; }

		// Token: 0x17007CC6 RID: 31942
		// (get) Token: 0x060194BC RID: 103612 RVA: 0x00934330 File Offset: 0x00932530
		// (set) Token: 0x060194BD RID: 103613 RVA: 0x00934338 File Offset: 0x00932538
		public ulong DataSize { get; set; }

		// Token: 0x17007CC7 RID: 31943
		// (get) Token: 0x060194BE RID: 103614 RVA: 0x00934341 File Offset: 0x00932541
		// (set) Token: 0x060194BF RID: 103615 RVA: 0x00934349 File Offset: 0x00932549
		public ushort DataFlags { get; set; }

		// Token: 0x17007CC8 RID: 31944
		// (get) Token: 0x060194C0 RID: 103616 RVA: 0x00934352 File Offset: 0x00932552
		// (set) Token: 0x060194C1 RID: 103617 RVA: 0x0093435A File Offset: 0x0093255A
		public string TransactionId { get; set; }

		// Token: 0x17007CC9 RID: 31945
		// (get) Token: 0x060194C2 RID: 103618 RVA: 0x00934363 File Offset: 0x00932563
		// (set) Token: 0x060194C3 RID: 103619 RVA: 0x0093436B File Offset: 0x0093256B
		public string FilePath { get; set; }

		// Token: 0x17007CCA RID: 31946
		// (get) Token: 0x060194C4 RID: 103620 RVA: 0x00934374 File Offset: 0x00932574
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_message_file_write";
			}
		}

		// Token: 0x060194C5 RID: 103621 RVA: 0x0093437C File Offset: 0x0093257C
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
				this.DataOffset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DataSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.DataFlags = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.TransactionId = value;
				return;
			case 8:
				this.FilePath = value;
				return;
			default:
				return;
			}
		}
	}
}
