using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029AE RID: 10670
	internal sealed class LogreaderAddTranInfo : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F55 RID: 32597
		// (get) Token: 0x06019A2B RID: 105003 RVA: 0x0093A37C File Offset: 0x0093857C
		// (set) Token: 0x06019A2C RID: 105004 RVA: 0x0093A384 File Offset: 0x00938584
		public uint XdesidLow { get; set; }

		// Token: 0x17007F56 RID: 32598
		// (get) Token: 0x06019A2D RID: 105005 RVA: 0x0093A38D File Offset: 0x0093858D
		// (set) Token: 0x06019A2E RID: 105006 RVA: 0x0093A395 File Offset: 0x00938595
		public ushort XdesidHigh { get; set; }

		// Token: 0x17007F57 RID: 32599
		// (get) Token: 0x06019A2F RID: 105007 RVA: 0x0093A39E File Offset: 0x0093859E
		// (set) Token: 0x06019A30 RID: 105008 RVA: 0x0093A3A6 File Offset: 0x009385A6
		public uint NumHashedTrans { get; set; }

		// Token: 0x17007F58 RID: 32600
		// (get) Token: 0x06019A31 RID: 105009 RVA: 0x0093A3AF File Offset: 0x009385AF
		// (set) Token: 0x06019A32 RID: 105010 RVA: 0x0093A3B7 File Offset: 0x009385B7
		public uint NumCompensatedTrans { get; set; }

		// Token: 0x17007F59 RID: 32601
		// (get) Token: 0x06019A33 RID: 105011 RVA: 0x0093A3C0 File Offset: 0x009385C0
		// (set) Token: 0x06019A34 RID: 105012 RVA: 0x0093A3C8 File Offset: 0x009385C8
		public uint DatabaseId { get; set; }

		// Token: 0x17007F5A RID: 32602
		// (get) Token: 0x06019A35 RID: 105013 RVA: 0x0093A3D1 File Offset: 0x009385D1
		// (set) Token: 0x06019A36 RID: 105014 RVA: 0x0093A3D9 File Offset: 0x009385D9
		public string BeginXactLsn { get; set; }

		// Token: 0x17007F5B RID: 32603
		// (get) Token: 0x06019A37 RID: 105015 RVA: 0x0093A3E2 File Offset: 0x009385E2
		// (set) Token: 0x06019A38 RID: 105016 RVA: 0x0093A3EA File Offset: 0x009385EA
		public string LastXactLsn { get; set; }

		// Token: 0x17007F5C RID: 32604
		// (get) Token: 0x06019A39 RID: 105017 RVA: 0x0093A3F3 File Offset: 0x009385F3
		// (set) Token: 0x06019A3A RID: 105018 RVA: 0x0093A3FB File Offset: 0x009385FB
		public string HardenedLsn { get; set; }

		// Token: 0x17007F5D RID: 32605
		// (get) Token: 0x06019A3B RID: 105019 RVA: 0x0093A404 File Offset: 0x00938604
		// (set) Token: 0x06019A3C RID: 105020 RVA: 0x0093A40C File Offset: 0x0093860C
		public string FirstBeginXactLsn { get; set; }

		// Token: 0x17007F5E RID: 32606
		// (get) Token: 0x06019A3D RID: 105021 RVA: 0x0093A415 File Offset: 0x00938615
		// (set) Token: 0x06019A3E RID: 105022 RVA: 0x0093A41D File Offset: 0x0093861D
		public string LastEndXactLsn { get; set; }

		// Token: 0x17007F5F RID: 32607
		// (get) Token: 0x06019A3F RID: 105023 RVA: 0x0093A426 File Offset: 0x00938626
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_add_tran_info";
			}
		}

		// Token: 0x06019A40 RID: 105024 RVA: 0x0093A430 File Offset: 0x00938630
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
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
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
