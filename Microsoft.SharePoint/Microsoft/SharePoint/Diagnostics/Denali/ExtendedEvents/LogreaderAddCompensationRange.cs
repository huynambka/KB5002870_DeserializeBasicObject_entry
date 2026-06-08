using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029AC RID: 10668
	internal sealed class LogreaderAddCompensationRange : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F45 RID: 32581
		// (get) Token: 0x06019A09 RID: 104969 RVA: 0x0093A147 File Offset: 0x00938347
		// (set) Token: 0x06019A0A RID: 104970 RVA: 0x0093A14F File Offset: 0x0093834F
		public uint XdesidLow { get; set; }

		// Token: 0x17007F46 RID: 32582
		// (get) Token: 0x06019A0B RID: 104971 RVA: 0x0093A158 File Offset: 0x00938358
		// (set) Token: 0x06019A0C RID: 104972 RVA: 0x0093A160 File Offset: 0x00938360
		public ushort XdesidHigh { get; set; }

		// Token: 0x17007F47 RID: 32583
		// (get) Token: 0x06019A0D RID: 104973 RVA: 0x0093A169 File Offset: 0x00938369
		// (set) Token: 0x06019A0E RID: 104974 RVA: 0x0093A171 File Offset: 0x00938371
		public SqlserverLogOp LastOpCode { get; set; }

		// Token: 0x17007F48 RID: 32584
		// (get) Token: 0x06019A0F RID: 104975 RVA: 0x0093A17A File Offset: 0x0093837A
		// (set) Token: 0x06019A10 RID: 104976 RVA: 0x0093A182 File Offset: 0x00938382
		public string FirstLsn { get; set; }

		// Token: 0x17007F49 RID: 32585
		// (get) Token: 0x06019A11 RID: 104977 RVA: 0x0093A18B File Offset: 0x0093838B
		// (set) Token: 0x06019A12 RID: 104978 RVA: 0x0093A193 File Offset: 0x00938393
		public string LastLsn { get; set; }

		// Token: 0x17007F4A RID: 32586
		// (get) Token: 0x06019A13 RID: 104979 RVA: 0x0093A19C File Offset: 0x0093839C
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_add_compensation_range";
			}
		}

		// Token: 0x06019A14 RID: 104980 RVA: 0x0093A1A4 File Offset: 0x009383A4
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
