using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BA8 RID: 11176
	internal sealed class LogreaderAddCompensationRange : SqlExtendedEvent
	{
		// Token: 0x1700893B RID: 35131
		// (get) Token: 0x0601AFB2 RID: 110514 RVA: 0x0095123B File Offset: 0x0094F43B
		// (set) Token: 0x0601AFB3 RID: 110515 RVA: 0x00951243 File Offset: 0x0094F443
		public uint XdesidLow { get; set; }

		// Token: 0x1700893C RID: 35132
		// (get) Token: 0x0601AFB4 RID: 110516 RVA: 0x0095124C File Offset: 0x0094F44C
		// (set) Token: 0x0601AFB5 RID: 110517 RVA: 0x00951254 File Offset: 0x0094F454
		public ushort XdesidHigh { get; set; }

		// Token: 0x1700893D RID: 35133
		// (get) Token: 0x0601AFB6 RID: 110518 RVA: 0x0095125D File Offset: 0x0094F45D
		// (set) Token: 0x0601AFB7 RID: 110519 RVA: 0x00951265 File Offset: 0x0094F465
		public SqlserverLogOp LastOpCode { get; set; }

		// Token: 0x1700893E RID: 35134
		// (get) Token: 0x0601AFB8 RID: 110520 RVA: 0x0095126E File Offset: 0x0094F46E
		// (set) Token: 0x0601AFB9 RID: 110521 RVA: 0x00951276 File Offset: 0x0094F476
		public string FirstLsn { get; set; }

		// Token: 0x1700893F RID: 35135
		// (get) Token: 0x0601AFBA RID: 110522 RVA: 0x0095127F File Offset: 0x0094F47F
		// (set) Token: 0x0601AFBB RID: 110523 RVA: 0x00951287 File Offset: 0x0094F487
		public string LastLsn { get; set; }

		// Token: 0x17008940 RID: 35136
		// (get) Token: 0x0601AFBC RID: 110524 RVA: 0x00951290 File Offset: 0x0094F490
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_add_compensation_range";
			}
		}

		// Token: 0x0601AFBD RID: 110525 RVA: 0x00951298 File Offset: 0x0094F498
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
				this.LastOpCode = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FirstLsn = value;
				return;
			case 4:
				this.LastLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
