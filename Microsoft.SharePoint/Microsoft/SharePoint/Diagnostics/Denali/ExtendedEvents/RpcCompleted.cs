using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A3C RID: 10812
	internal sealed class RpcCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x17008252 RID: 33362
		// (get) Token: 0x0601A0B3 RID: 106675 RVA: 0x009411B3 File Offset: 0x0093F3B3
		// (set) Token: 0x0601A0B4 RID: 106676 RVA: 0x009411BB File Offset: 0x0093F3BB
		public ulong CpuTime { get; set; }

		// Token: 0x17008253 RID: 33363
		// (get) Token: 0x0601A0B5 RID: 106677 RVA: 0x009411C4 File Offset: 0x0093F3C4
		// (set) Token: 0x0601A0B6 RID: 106678 RVA: 0x009411CC File Offset: 0x0093F3CC
		public ulong Duration { get; set; }

		// Token: 0x17008254 RID: 33364
		// (get) Token: 0x0601A0B7 RID: 106679 RVA: 0x009411D5 File Offset: 0x0093F3D5
		// (set) Token: 0x0601A0B8 RID: 106680 RVA: 0x009411DD File Offset: 0x0093F3DD
		public ulong PhysicalReads { get; set; }

		// Token: 0x17008255 RID: 33365
		// (get) Token: 0x0601A0B9 RID: 106681 RVA: 0x009411E6 File Offset: 0x0093F3E6
		// (set) Token: 0x0601A0BA RID: 106682 RVA: 0x009411EE File Offset: 0x0093F3EE
		public ulong LogicalReads { get; set; }

		// Token: 0x17008256 RID: 33366
		// (get) Token: 0x0601A0BB RID: 106683 RVA: 0x009411F7 File Offset: 0x0093F3F7
		// (set) Token: 0x0601A0BC RID: 106684 RVA: 0x009411FF File Offset: 0x0093F3FF
		public ulong Writes { get; set; }

		// Token: 0x17008257 RID: 33367
		// (get) Token: 0x0601A0BD RID: 106685 RVA: 0x00941208 File Offset: 0x0093F408
		// (set) Token: 0x0601A0BE RID: 106686 RVA: 0x00941210 File Offset: 0x0093F410
		public SqlserverRpcReturnResult Result { get; set; }

		// Token: 0x17008258 RID: 33368
		// (get) Token: 0x0601A0BF RID: 106687 RVA: 0x00941219 File Offset: 0x0093F419
		// (set) Token: 0x0601A0C0 RID: 106688 RVA: 0x00941221 File Offset: 0x0093F421
		public ulong RowCount { get; set; }

		// Token: 0x17008259 RID: 33369
		// (get) Token: 0x0601A0C1 RID: 106689 RVA: 0x0094122A File Offset: 0x0093F42A
		// (set) Token: 0x0601A0C2 RID: 106690 RVA: 0x00941232 File Offset: 0x0093F432
		public SqlserverConnectionResetOption ConnectionResetOption { get; set; }

		// Token: 0x1700825A RID: 33370
		// (get) Token: 0x0601A0C3 RID: 106691 RVA: 0x0094123B File Offset: 0x0093F43B
		// (set) Token: 0x0601A0C4 RID: 106692 RVA: 0x00941243 File Offset: 0x0093F443
		public string ObjectName { get; set; }

		// Token: 0x1700825B RID: 33371
		// (get) Token: 0x0601A0C5 RID: 106693 RVA: 0x0094124C File Offset: 0x0093F44C
		// (set) Token: 0x0601A0C6 RID: 106694 RVA: 0x00941254 File Offset: 0x0093F454
		public string Statement { get; set; }

		// Token: 0x1700825C RID: 33372
		// (get) Token: 0x0601A0C7 RID: 106695 RVA: 0x0094125D File Offset: 0x0093F45D
		// (set) Token: 0x0601A0C8 RID: 106696 RVA: 0x00941265 File Offset: 0x0093F465
		public byte[] DataStream { get; set; }

		// Token: 0x1700825D RID: 33373
		// (get) Token: 0x0601A0C9 RID: 106697 RVA: 0x0094126E File Offset: 0x0093F46E
		// (set) Token: 0x0601A0CA RID: 106698 RVA: 0x00941276 File Offset: 0x0093F476
		public string OutputParameters { get; set; }

		// Token: 0x1700825E RID: 33374
		// (get) Token: 0x0601A0CB RID: 106699 RVA: 0x0094127F File Offset: 0x0093F47F
		public override string EventName
		{
			get
			{
				return "sqlserver.rpc_completed";
			}
		}

		// Token: 0x0601A0CC RID: 106700 RVA: 0x00941288 File Offset: 0x0093F488
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Result = (SqlserverRpcReturnResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.ConnectionResetOption = (SqlserverConnectionResetOption)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.ObjectName = value;
				return;
			case 9:
				this.Statement = value;
				return;
			case 10:
				this.DataStream = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 11:
				this.OutputParameters = value;
				return;
			default:
				return;
			}
		}
	}
}
