using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002951 RID: 10577
	internal sealed class HadrDumpVlfHeader : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C7F RID: 31871
		// (get) Token: 0x06019422 RID: 103458 RVA: 0x00933980 File Offset: 0x00931B80
		// (set) Token: 0x06019423 RID: 103459 RVA: 0x00933988 File Offset: 0x00931B88
		public ulong LogBlockId { get; set; }

		// Token: 0x17007C80 RID: 31872
		// (get) Token: 0x06019424 RID: 103460 RVA: 0x00933991 File Offset: 0x00931B91
		// (set) Token: 0x06019425 RID: 103461 RVA: 0x00933999 File Offset: 0x00931B99
		public uint VlfStatus { get; set; }

		// Token: 0x17007C81 RID: 31873
		// (get) Token: 0x06019426 RID: 103462 RVA: 0x009339A2 File Offset: 0x00931BA2
		// (set) Token: 0x06019427 RID: 103463 RVA: 0x009339AA File Offset: 0x00931BAA
		public ushort VlfFileid { get; set; }

		// Token: 0x17007C82 RID: 31874
		// (get) Token: 0x06019428 RID: 103464 RVA: 0x009339B3 File Offset: 0x00931BB3
		// (set) Token: 0x06019429 RID: 103465 RVA: 0x009339BB File Offset: 0x00931BBB
		public ulong ScanGeneration { get; set; }

		// Token: 0x17007C83 RID: 31875
		// (get) Token: 0x0601942A RID: 103466 RVA: 0x009339C4 File Offset: 0x00931BC4
		// (set) Token: 0x0601942B RID: 103467 RVA: 0x009339CC File Offset: 0x00931BCC
		public string VlfPhysicalFilename { get; set; }

		// Token: 0x17007C84 RID: 31876
		// (get) Token: 0x0601942C RID: 103468 RVA: 0x009339D5 File Offset: 0x00931BD5
		// (set) Token: 0x0601942D RID: 103469 RVA: 0x009339DD File Offset: 0x00931BDD
		public string VlfLogicalFilename { get; set; }

		// Token: 0x17007C85 RID: 31877
		// (get) Token: 0x0601942E RID: 103470 RVA: 0x009339E6 File Offset: 0x00931BE6
		// (set) Token: 0x0601942F RID: 103471 RVA: 0x009339EE File Offset: 0x00931BEE
		public Guid MessageLogId { get; set; }

		// Token: 0x17007C86 RID: 31878
		// (get) Token: 0x06019430 RID: 103472 RVA: 0x009339F7 File Offset: 0x00931BF7
		// (set) Token: 0x06019431 RID: 103473 RVA: 0x009339FF File Offset: 0x00931BFF
		public byte[] LogBuffer { get; set; }

		// Token: 0x17007C87 RID: 31879
		// (get) Token: 0x06019432 RID: 103474 RVA: 0x00933A08 File Offset: 0x00931C08
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_dump_vlf_header";
			}
		}

		// Token: 0x06019433 RID: 103475 RVA: 0x00933A10 File Offset: 0x00931C10
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.VlfStatus = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.VlfFileid = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ScanGeneration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.VlfPhysicalFilename = value;
				return;
			case 5:
				this.VlfLogicalFilename = value;
				return;
			case 6:
				this.MessageLogId = Guid.Parse(value);
				return;
			case 7:
				this.LogBuffer = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
