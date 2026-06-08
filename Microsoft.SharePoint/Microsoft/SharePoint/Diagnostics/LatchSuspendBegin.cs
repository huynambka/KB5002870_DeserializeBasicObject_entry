using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B9C RID: 11164
	internal sealed class LatchSuspendBegin : SqlExtendedEvent
	{
		// Token: 0x170088E2 RID: 35042
		// (get) Token: 0x0601AEF4 RID: 110324 RVA: 0x009504C1 File Offset: 0x0094E6C1
		// (set) Token: 0x0601AEF5 RID: 110325 RVA: 0x009504C9 File Offset: 0x0094E6C9
		public long Address { get; set; }

		// Token: 0x170088E3 RID: 35043
		// (get) Token: 0x0601AEF6 RID: 110326 RVA: 0x009504D2 File Offset: 0x0094E6D2
		// (set) Token: 0x0601AEF7 RID: 110327 RVA: 0x009504DA File Offset: 0x0094E6DA
		public SqlserverLatchMode Mode { get; set; }

		// Token: 0x170088E4 RID: 35044
		// (get) Token: 0x0601AEF8 RID: 110328 RVA: 0x009504E3 File Offset: 0x0094E6E3
		// (set) Token: 0x0601AEF9 RID: 110329 RVA: 0x009504EB File Offset: 0x0094E6EB
		public SqlserverLatchClass Class { get; set; }

		// Token: 0x170088E5 RID: 35045
		// (get) Token: 0x0601AEFA RID: 110330 RVA: 0x009504F4 File Offset: 0x0094E6F4
		// (set) Token: 0x0601AEFB RID: 110331 RVA: 0x009504FC File Offset: 0x0094E6FC
		public uint KeepCount { get; set; }

		// Token: 0x170088E6 RID: 35046
		// (get) Token: 0x0601AEFC RID: 110332 RVA: 0x00950505 File Offset: 0x0094E705
		// (set) Token: 0x0601AEFD RID: 110333 RVA: 0x0095050D File Offset: 0x0094E70D
		public uint SharedCount { get; set; }

		// Token: 0x170088E7 RID: 35047
		// (get) Token: 0x0601AEFE RID: 110334 RVA: 0x00950516 File Offset: 0x0094E716
		// (set) Token: 0x0601AEFF RID: 110335 RVA: 0x0095051E File Offset: 0x0094E71E
		public uint UpdateCount { get; set; }

		// Token: 0x170088E8 RID: 35048
		// (get) Token: 0x0601AF00 RID: 110336 RVA: 0x00950527 File Offset: 0x0094E727
		// (set) Token: 0x0601AF01 RID: 110337 RVA: 0x0095052F File Offset: 0x0094E72F
		public uint ExclusiveCount { get; set; }

		// Token: 0x170088E9 RID: 35049
		// (get) Token: 0x0601AF02 RID: 110338 RVA: 0x00950538 File Offset: 0x0094E738
		// (set) Token: 0x0601AF03 RID: 110339 RVA: 0x00950540 File Offset: 0x0094E740
		public uint DestroyCount { get; set; }

		// Token: 0x170088EA RID: 35050
		// (get) Token: 0x0601AF04 RID: 110340 RVA: 0x00950549 File Offset: 0x0094E749
		// (set) Token: 0x0601AF05 RID: 110341 RVA: 0x00950551 File Offset: 0x0094E751
		public bool HasWaiters { get; set; }

		// Token: 0x170088EB RID: 35051
		// (get) Token: 0x0601AF06 RID: 110342 RVA: 0x0095055A File Offset: 0x0094E75A
		// (set) Token: 0x0601AF07 RID: 110343 RVA: 0x00950562 File Offset: 0x0094E762
		public bool IsSuperlatch { get; set; }

		// Token: 0x170088EC RID: 35052
		// (get) Token: 0x0601AF08 RID: 110344 RVA: 0x0095056B File Offset: 0x0094E76B
		// (set) Token: 0x0601AF09 RID: 110345 RVA: 0x00950573 File Offset: 0x0094E773
		public bool IsPoisoned { get; set; }

		// Token: 0x170088ED RID: 35053
		// (get) Token: 0x0601AF0A RID: 110346 RVA: 0x0095057C File Offset: 0x0094E77C
		// (set) Token: 0x0601AF0B RID: 110347 RVA: 0x00950584 File Offset: 0x0094E784
		public uint Timeout { get; set; }

		// Token: 0x170088EE RID: 35054
		// (get) Token: 0x0601AF0C RID: 110348 RVA: 0x0095058D File Offset: 0x0094E78D
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_suspend_begin";
			}
		}

		// Token: 0x0601AF0D RID: 110349 RVA: 0x00950594 File Offset: 0x0094E794
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Mode = (SqlserverLatchMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Class = (SqlserverLatchClass)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.KeepCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SharedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.UpdateCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ExclusiveCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.DestroyCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.HasWaiters = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.IsSuperlatch = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.IsPoisoned = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.Timeout = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
