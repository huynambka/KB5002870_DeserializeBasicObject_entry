using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B9B RID: 11163
	internal sealed class LatchPromoted : SqlExtendedEvent
	{
		// Token: 0x170088D7 RID: 35031
		// (get) Token: 0x0601AEDD RID: 110301 RVA: 0x00950315 File Offset: 0x0094E515
		// (set) Token: 0x0601AEDE RID: 110302 RVA: 0x0095031D File Offset: 0x0094E51D
		public long Address { get; set; }

		// Token: 0x170088D8 RID: 35032
		// (get) Token: 0x0601AEDF RID: 110303 RVA: 0x00950326 File Offset: 0x0094E526
		// (set) Token: 0x0601AEE0 RID: 110304 RVA: 0x0095032E File Offset: 0x0094E52E
		public SqlserverLatchClass Class { get; set; }

		// Token: 0x170088D9 RID: 35033
		// (get) Token: 0x0601AEE1 RID: 110305 RVA: 0x00950337 File Offset: 0x0094E537
		// (set) Token: 0x0601AEE2 RID: 110306 RVA: 0x0095033F File Offset: 0x0094E53F
		public uint KeepCount { get; set; }

		// Token: 0x170088DA RID: 35034
		// (get) Token: 0x0601AEE3 RID: 110307 RVA: 0x00950348 File Offset: 0x0094E548
		// (set) Token: 0x0601AEE4 RID: 110308 RVA: 0x00950350 File Offset: 0x0094E550
		public uint SharedCount { get; set; }

		// Token: 0x170088DB RID: 35035
		// (get) Token: 0x0601AEE5 RID: 110309 RVA: 0x00950359 File Offset: 0x0094E559
		// (set) Token: 0x0601AEE6 RID: 110310 RVA: 0x00950361 File Offset: 0x0094E561
		public uint UpdateCount { get; set; }

		// Token: 0x170088DC RID: 35036
		// (get) Token: 0x0601AEE7 RID: 110311 RVA: 0x0095036A File Offset: 0x0094E56A
		// (set) Token: 0x0601AEE8 RID: 110312 RVA: 0x00950372 File Offset: 0x0094E572
		public uint ExclusiveCount { get; set; }

		// Token: 0x170088DD RID: 35037
		// (get) Token: 0x0601AEE9 RID: 110313 RVA: 0x0095037B File Offset: 0x0094E57B
		// (set) Token: 0x0601AEEA RID: 110314 RVA: 0x00950383 File Offset: 0x0094E583
		public uint DestroyCount { get; set; }

		// Token: 0x170088DE RID: 35038
		// (get) Token: 0x0601AEEB RID: 110315 RVA: 0x0095038C File Offset: 0x0094E58C
		// (set) Token: 0x0601AEEC RID: 110316 RVA: 0x00950394 File Offset: 0x0094E594
		public bool HasWaiters { get; set; }

		// Token: 0x170088DF RID: 35039
		// (get) Token: 0x0601AEED RID: 110317 RVA: 0x0095039D File Offset: 0x0094E59D
		// (set) Token: 0x0601AEEE RID: 110318 RVA: 0x009503A5 File Offset: 0x0094E5A5
		public bool IsSuperlatch { get; set; }

		// Token: 0x170088E0 RID: 35040
		// (get) Token: 0x0601AEEF RID: 110319 RVA: 0x009503AE File Offset: 0x0094E5AE
		// (set) Token: 0x0601AEF0 RID: 110320 RVA: 0x009503B6 File Offset: 0x0094E5B6
		public bool IsPoisoned { get; set; }

		// Token: 0x170088E1 RID: 35041
		// (get) Token: 0x0601AEF1 RID: 110321 RVA: 0x009503BF File Offset: 0x0094E5BF
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_promoted";
			}
		}

		// Token: 0x0601AEF2 RID: 110322 RVA: 0x009503C8 File Offset: 0x0094E5C8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Class = (SqlserverLatchClass)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.KeepCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.SharedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.UpdateCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ExclusiveCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.DestroyCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.HasWaiters = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.IsSuperlatch = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.IsPoisoned = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
