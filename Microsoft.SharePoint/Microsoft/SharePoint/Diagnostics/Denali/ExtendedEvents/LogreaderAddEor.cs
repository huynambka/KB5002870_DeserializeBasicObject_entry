using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029AD RID: 10669
	internal sealed class LogreaderAddEor : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F4B RID: 32587
		// (get) Token: 0x06019A16 RID: 104982 RVA: 0x0093A21B File Offset: 0x0093841B
		// (set) Token: 0x06019A17 RID: 104983 RVA: 0x0093A223 File Offset: 0x00938423
		public uint XdesidLow { get; set; }

		// Token: 0x17007F4C RID: 32588
		// (get) Token: 0x06019A18 RID: 104984 RVA: 0x0093A22C File Offset: 0x0093842C
		// (set) Token: 0x06019A19 RID: 104985 RVA: 0x0093A234 File Offset: 0x00938434
		public ushort XdesidHigh { get; set; }

		// Token: 0x17007F4D RID: 32589
		// (get) Token: 0x06019A1A RID: 104986 RVA: 0x0093A23D File Offset: 0x0093843D
		// (set) Token: 0x06019A1B RID: 104987 RVA: 0x0093A245 File Offset: 0x00938445
		public uint DatabaseId { get; set; }

		// Token: 0x17007F4E RID: 32590
		// (get) Token: 0x06019A1C RID: 104988 RVA: 0x0093A24E File Offset: 0x0093844E
		// (set) Token: 0x06019A1D RID: 104989 RVA: 0x0093A256 File Offset: 0x00938456
		public uint OriginatorDbVersion { get; set; }

		// Token: 0x17007F4F RID: 32591
		// (get) Token: 0x06019A1E RID: 104990 RVA: 0x0093A25F File Offset: 0x0093845F
		// (set) Token: 0x06019A1F RID: 104991 RVA: 0x0093A267 File Offset: 0x00938467
		public uint OriginatorPubid { get; set; }

		// Token: 0x17007F50 RID: 32592
		// (get) Token: 0x06019A20 RID: 104992 RVA: 0x0093A270 File Offset: 0x00938470
		// (set) Token: 0x06019A21 RID: 104993 RVA: 0x0093A278 File Offset: 0x00938478
		public string Originator { get; set; }

		// Token: 0x17007F51 RID: 32593
		// (get) Token: 0x06019A22 RID: 104994 RVA: 0x0093A281 File Offset: 0x00938481
		// (set) Token: 0x06019A23 RID: 104995 RVA: 0x0093A289 File Offset: 0x00938489
		public string OriginatorDb { get; set; }

		// Token: 0x17007F52 RID: 32594
		// (get) Token: 0x06019A24 RID: 104996 RVA: 0x0093A292 File Offset: 0x00938492
		// (set) Token: 0x06019A25 RID: 104997 RVA: 0x0093A29A File Offset: 0x0093849A
		public byte[] OriginatorLsn { get; set; }

		// Token: 0x17007F53 RID: 32595
		// (get) Token: 0x06019A26 RID: 104998 RVA: 0x0093A2A3 File Offset: 0x009384A3
		// (set) Token: 0x06019A27 RID: 104999 RVA: 0x0093A2AB File Offset: 0x009384AB
		public string CurrentLsn { get; set; }

		// Token: 0x17007F54 RID: 32596
		// (get) Token: 0x06019A28 RID: 105000 RVA: 0x0093A2B4 File Offset: 0x009384B4
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_add_eor";
			}
		}

		// Token: 0x06019A29 RID: 105001 RVA: 0x0093A2BC File Offset: 0x009384BC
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
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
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
