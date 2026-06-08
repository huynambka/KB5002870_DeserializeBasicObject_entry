using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BA9 RID: 11177
	internal sealed class LogreaderAddEor : SqlExtendedEvent
	{
		// Token: 0x17008941 RID: 35137
		// (get) Token: 0x0601AFBF RID: 110527 RVA: 0x0095130F File Offset: 0x0094F50F
		// (set) Token: 0x0601AFC0 RID: 110528 RVA: 0x00951317 File Offset: 0x0094F517
		public uint XdesidLow { get; set; }

		// Token: 0x17008942 RID: 35138
		// (get) Token: 0x0601AFC1 RID: 110529 RVA: 0x00951320 File Offset: 0x0094F520
		// (set) Token: 0x0601AFC2 RID: 110530 RVA: 0x00951328 File Offset: 0x0094F528
		public ushort XdesidHigh { get; set; }

		// Token: 0x17008943 RID: 35139
		// (get) Token: 0x0601AFC3 RID: 110531 RVA: 0x00951331 File Offset: 0x0094F531
		// (set) Token: 0x0601AFC4 RID: 110532 RVA: 0x00951339 File Offset: 0x0094F539
		public ushort DbId { get; set; }

		// Token: 0x17008944 RID: 35140
		// (get) Token: 0x0601AFC5 RID: 110533 RVA: 0x00951342 File Offset: 0x0094F542
		// (set) Token: 0x0601AFC6 RID: 110534 RVA: 0x0095134A File Offset: 0x0094F54A
		public uint OriginatorDbVersion { get; set; }

		// Token: 0x17008945 RID: 35141
		// (get) Token: 0x0601AFC7 RID: 110535 RVA: 0x00951353 File Offset: 0x0094F553
		// (set) Token: 0x0601AFC8 RID: 110536 RVA: 0x0095135B File Offset: 0x0094F55B
		public uint OriginatorPubid { get; set; }

		// Token: 0x17008946 RID: 35142
		// (get) Token: 0x0601AFC9 RID: 110537 RVA: 0x00951364 File Offset: 0x0094F564
		// (set) Token: 0x0601AFCA RID: 110538 RVA: 0x0095136C File Offset: 0x0094F56C
		public string Originator { get; set; }

		// Token: 0x17008947 RID: 35143
		// (get) Token: 0x0601AFCB RID: 110539 RVA: 0x00951375 File Offset: 0x0094F575
		// (set) Token: 0x0601AFCC RID: 110540 RVA: 0x0095137D File Offset: 0x0094F57D
		public string OriginatorDb { get; set; }

		// Token: 0x17008948 RID: 35144
		// (get) Token: 0x0601AFCD RID: 110541 RVA: 0x00951386 File Offset: 0x0094F586
		// (set) Token: 0x0601AFCE RID: 110542 RVA: 0x0095138E File Offset: 0x0094F58E
		public byte[] OriginatorLsn { get; set; }

		// Token: 0x17008949 RID: 35145
		// (get) Token: 0x0601AFCF RID: 110543 RVA: 0x00951397 File Offset: 0x0094F597
		// (set) Token: 0x0601AFD0 RID: 110544 RVA: 0x0095139F File Offset: 0x0094F59F
		public string CurrentLsn { get; set; }

		// Token: 0x1700894A RID: 35146
		// (get) Token: 0x0601AFD1 RID: 110545 RVA: 0x009513A8 File Offset: 0x0094F5A8
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_add_eor";
			}
		}

		// Token: 0x0601AFD2 RID: 110546 RVA: 0x009513B0 File Offset: 0x0094F5B0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.XdesidLow = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.XdesidHigh = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DbId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.OriginatorDbVersion = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.OriginatorPubid = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Originator = value;
				return;
			case 6:
				this.OriginatorDb = value;
				return;
			case 7:
				this.OriginatorLsn = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 8:
				this.CurrentLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
