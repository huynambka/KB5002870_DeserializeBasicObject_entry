using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A69 RID: 10857
	internal sealed class TransactionLog : SqlDenaliExtendedEvent
	{
		// Token: 0x17008362 RID: 33634
		// (get) Token: 0x0601A300 RID: 107264 RVA: 0x0094390B File Offset: 0x00941B0B
		// (set) Token: 0x0601A301 RID: 107265 RVA: 0x00943913 File Offset: 0x00941B13
		public uint DatabaseId { get; set; }

		// Token: 0x17008363 RID: 33635
		// (get) Token: 0x0601A302 RID: 107266 RVA: 0x0094391C File Offset: 0x00941B1C
		// (set) Token: 0x0601A303 RID: 107267 RVA: 0x00943924 File Offset: 0x00941B24
		public long TransactionId { get; set; }

		// Token: 0x17008364 RID: 33636
		// (get) Token: 0x0601A304 RID: 107268 RVA: 0x0094392D File Offset: 0x00941B2D
		// (set) Token: 0x0601A305 RID: 107269 RVA: 0x00943935 File Offset: 0x00941B35
		public uint LogRecordSize { get; set; }

		// Token: 0x17008365 RID: 33637
		// (get) Token: 0x0601A306 RID: 107270 RVA: 0x0094393E File Offset: 0x00941B3E
		// (set) Token: 0x0601A307 RID: 107271 RVA: 0x00943946 File Offset: 0x00941B46
		public SqlserverLogOp Operation { get; set; }

		// Token: 0x17008366 RID: 33638
		// (get) Token: 0x0601A308 RID: 107272 RVA: 0x0094394F File Offset: 0x00941B4F
		// (set) Token: 0x0601A309 RID: 107273 RVA: 0x00943957 File Offset: 0x00941B57
		public SqlserverLogContext Context { get; set; }

		// Token: 0x17008367 RID: 33639
		// (get) Token: 0x0601A30A RID: 107274 RVA: 0x00943960 File Offset: 0x00941B60
		// (set) Token: 0x0601A30B RID: 107275 RVA: 0x00943968 File Offset: 0x00941B68
		public uint ReplicationCommand { get; set; }

		// Token: 0x17008368 RID: 33640
		// (get) Token: 0x0601A30C RID: 107276 RVA: 0x00943971 File Offset: 0x00941B71
		// (set) Token: 0x0601A30D RID: 107277 RVA: 0x00943979 File Offset: 0x00941B79
		public DateTime TransactionStartTime { get; set; }

		// Token: 0x17008369 RID: 33641
		// (get) Token: 0x0601A30E RID: 107278 RVA: 0x00943982 File Offset: 0x00941B82
		// (set) Token: 0x0601A30F RID: 107279 RVA: 0x0094398A File Offset: 0x00941B8A
		public ulong AllocUnitId { get; set; }

		// Token: 0x1700836A RID: 33642
		// (get) Token: 0x0601A310 RID: 107280 RVA: 0x00943993 File Offset: 0x00941B93
		// (set) Token: 0x0601A311 RID: 107281 RVA: 0x0094399B File Offset: 0x00941B9B
		public string DatabaseName { get; set; }

		// Token: 0x1700836B RID: 33643
		// (get) Token: 0x0601A312 RID: 107282 RVA: 0x009439A4 File Offset: 0x00941BA4
		public override string EventName
		{
			get
			{
				return "sqlserver.transaction_log";
			}
		}

		// Token: 0x0601A313 RID: 107283 RVA: 0x009439AC File Offset: 0x00941BAC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LogRecordSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Operation = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Context = (SqlserverLogContext)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ReplicationCommand = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.TransactionStartTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.AllocUnitId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
