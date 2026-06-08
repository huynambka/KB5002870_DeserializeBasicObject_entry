using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B9D RID: 11165
	internal sealed class LatchSuspendEnd : SqlExtendedEvent
	{
		// Token: 0x170088EF RID: 35055
		// (get) Token: 0x0601AF0F RID: 110351 RVA: 0x009506B9 File Offset: 0x0094E8B9
		// (set) Token: 0x0601AF10 RID: 110352 RVA: 0x009506C1 File Offset: 0x0094E8C1
		public long Address { get; set; }

		// Token: 0x170088F0 RID: 35056
		// (get) Token: 0x0601AF11 RID: 110353 RVA: 0x009506CA File Offset: 0x0094E8CA
		// (set) Token: 0x0601AF12 RID: 110354 RVA: 0x009506D2 File Offset: 0x0094E8D2
		public SqlserverLatchMode Mode { get; set; }

		// Token: 0x170088F1 RID: 35057
		// (get) Token: 0x0601AF13 RID: 110355 RVA: 0x009506DB File Offset: 0x0094E8DB
		// (set) Token: 0x0601AF14 RID: 110356 RVA: 0x009506E3 File Offset: 0x0094E8E3
		public SqlserverLatchClass Class { get; set; }

		// Token: 0x170088F2 RID: 35058
		// (get) Token: 0x0601AF15 RID: 110357 RVA: 0x009506EC File Offset: 0x0094E8EC
		// (set) Token: 0x0601AF16 RID: 110358 RVA: 0x009506F4 File Offset: 0x0094E8F4
		public uint KeepCount { get; set; }

		// Token: 0x170088F3 RID: 35059
		// (get) Token: 0x0601AF17 RID: 110359 RVA: 0x009506FD File Offset: 0x0094E8FD
		// (set) Token: 0x0601AF18 RID: 110360 RVA: 0x00950705 File Offset: 0x0094E905
		public uint SharedCount { get; set; }

		// Token: 0x170088F4 RID: 35060
		// (get) Token: 0x0601AF19 RID: 110361 RVA: 0x0095070E File Offset: 0x0094E90E
		// (set) Token: 0x0601AF1A RID: 110362 RVA: 0x00950716 File Offset: 0x0094E916
		public uint UpdateCount { get; set; }

		// Token: 0x170088F5 RID: 35061
		// (get) Token: 0x0601AF1B RID: 110363 RVA: 0x0095071F File Offset: 0x0094E91F
		// (set) Token: 0x0601AF1C RID: 110364 RVA: 0x00950727 File Offset: 0x0094E927
		public uint ExclusiveCount { get; set; }

		// Token: 0x170088F6 RID: 35062
		// (get) Token: 0x0601AF1D RID: 110365 RVA: 0x00950730 File Offset: 0x0094E930
		// (set) Token: 0x0601AF1E RID: 110366 RVA: 0x00950738 File Offset: 0x0094E938
		public uint DestroyCount { get; set; }

		// Token: 0x170088F7 RID: 35063
		// (get) Token: 0x0601AF1F RID: 110367 RVA: 0x00950741 File Offset: 0x0094E941
		// (set) Token: 0x0601AF20 RID: 110368 RVA: 0x00950749 File Offset: 0x0094E949
		public bool HasWaiters { get; set; }

		// Token: 0x170088F8 RID: 35064
		// (get) Token: 0x0601AF21 RID: 110369 RVA: 0x00950752 File Offset: 0x0094E952
		// (set) Token: 0x0601AF22 RID: 110370 RVA: 0x0095075A File Offset: 0x0094E95A
		public bool IsSuperlatch { get; set; }

		// Token: 0x170088F9 RID: 35065
		// (get) Token: 0x0601AF23 RID: 110371 RVA: 0x00950763 File Offset: 0x0094E963
		// (set) Token: 0x0601AF24 RID: 110372 RVA: 0x0095076B File Offset: 0x0094E96B
		public bool IsPoisoned { get; set; }

		// Token: 0x170088FA RID: 35066
		// (get) Token: 0x0601AF25 RID: 110373 RVA: 0x00950774 File Offset: 0x0094E974
		// (set) Token: 0x0601AF26 RID: 110374 RVA: 0x0095077C File Offset: 0x0094E97C
		public bool Success { get; set; }

		// Token: 0x170088FB RID: 35067
		// (get) Token: 0x0601AF27 RID: 110375 RVA: 0x00950785 File Offset: 0x0094E985
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_suspend_end";
			}
		}

		// Token: 0x0601AF28 RID: 110376 RVA: 0x0095078C File Offset: 0x0094E98C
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
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
