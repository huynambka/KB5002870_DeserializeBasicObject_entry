using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BAA RID: 11178
	internal sealed class LogreaderAddTranInfo : SqlExtendedEvent
	{
		// Token: 0x1700894B RID: 35147
		// (get) Token: 0x0601AFD4 RID: 110548 RVA: 0x00951470 File Offset: 0x0094F670
		// (set) Token: 0x0601AFD5 RID: 110549 RVA: 0x00951478 File Offset: 0x0094F678
		public uint XdesidLow { get; set; }

		// Token: 0x1700894C RID: 35148
		// (get) Token: 0x0601AFD6 RID: 110550 RVA: 0x00951481 File Offset: 0x0094F681
		// (set) Token: 0x0601AFD7 RID: 110551 RVA: 0x00951489 File Offset: 0x0094F689
		public ushort XdesidHigh { get; set; }

		// Token: 0x1700894D RID: 35149
		// (get) Token: 0x0601AFD8 RID: 110552 RVA: 0x00951492 File Offset: 0x0094F692
		// (set) Token: 0x0601AFD9 RID: 110553 RVA: 0x0095149A File Offset: 0x0094F69A
		public uint NumHashedTrans { get; set; }

		// Token: 0x1700894E RID: 35150
		// (get) Token: 0x0601AFDA RID: 110554 RVA: 0x009514A3 File Offset: 0x0094F6A3
		// (set) Token: 0x0601AFDB RID: 110555 RVA: 0x009514AB File Offset: 0x0094F6AB
		public uint NumCompensatedTrans { get; set; }

		// Token: 0x1700894F RID: 35151
		// (get) Token: 0x0601AFDC RID: 110556 RVA: 0x009514B4 File Offset: 0x0094F6B4
		// (set) Token: 0x0601AFDD RID: 110557 RVA: 0x009514BC File Offset: 0x0094F6BC
		public ushort DbId { get; set; }

		// Token: 0x17008950 RID: 35152
		// (get) Token: 0x0601AFDE RID: 110558 RVA: 0x009514C5 File Offset: 0x0094F6C5
		// (set) Token: 0x0601AFDF RID: 110559 RVA: 0x009514CD File Offset: 0x0094F6CD
		public string BeginXactLsn { get; set; }

		// Token: 0x17008951 RID: 35153
		// (get) Token: 0x0601AFE0 RID: 110560 RVA: 0x009514D6 File Offset: 0x0094F6D6
		// (set) Token: 0x0601AFE1 RID: 110561 RVA: 0x009514DE File Offset: 0x0094F6DE
		public string LastXactLsn { get; set; }

		// Token: 0x17008952 RID: 35154
		// (get) Token: 0x0601AFE2 RID: 110562 RVA: 0x009514E7 File Offset: 0x0094F6E7
		// (set) Token: 0x0601AFE3 RID: 110563 RVA: 0x009514EF File Offset: 0x0094F6EF
		public string HardenedLsn { get; set; }

		// Token: 0x17008953 RID: 35155
		// (get) Token: 0x0601AFE4 RID: 110564 RVA: 0x009514F8 File Offset: 0x0094F6F8
		// (set) Token: 0x0601AFE5 RID: 110565 RVA: 0x00951500 File Offset: 0x0094F700
		public string FirstBeginXactLsn { get; set; }

		// Token: 0x17008954 RID: 35156
		// (get) Token: 0x0601AFE6 RID: 110566 RVA: 0x00951509 File Offset: 0x0094F709
		// (set) Token: 0x0601AFE7 RID: 110567 RVA: 0x00951511 File Offset: 0x0094F711
		public string LastEndXactLsn { get; set; }

		// Token: 0x17008955 RID: 35157
		// (get) Token: 0x0601AFE8 RID: 110568 RVA: 0x0095151A File Offset: 0x0094F71A
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_add_tran_info";
			}
		}

		// Token: 0x0601AFE9 RID: 110569 RVA: 0x00951524 File Offset: 0x0094F724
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
				this.NumHashedTrans = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.NumCompensatedTrans = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DbId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.BeginXactLsn = value;
				return;
			case 6:
				this.LastXactLsn = value;
				return;
			case 7:
				this.HardenedLsn = value;
				return;
			case 8:
				this.FirstBeginXactLsn = value;
				return;
			case 9:
				this.LastEndXactLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
