using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B9A RID: 11162
	internal sealed class LatchDemoted : SqlExtendedEvent
	{
		// Token: 0x170088CC RID: 35020
		// (get) Token: 0x0601AEC6 RID: 110278 RVA: 0x0095016B File Offset: 0x0094E36B
		// (set) Token: 0x0601AEC7 RID: 110279 RVA: 0x00950173 File Offset: 0x0094E373
		public long Address { get; set; }

		// Token: 0x170088CD RID: 35021
		// (get) Token: 0x0601AEC8 RID: 110280 RVA: 0x0095017C File Offset: 0x0094E37C
		// (set) Token: 0x0601AEC9 RID: 110281 RVA: 0x00950184 File Offset: 0x0094E384
		public SqlserverLatchClass Class { get; set; }

		// Token: 0x170088CE RID: 35022
		// (get) Token: 0x0601AECA RID: 110282 RVA: 0x0095018D File Offset: 0x0094E38D
		// (set) Token: 0x0601AECB RID: 110283 RVA: 0x00950195 File Offset: 0x0094E395
		public uint KeepCount { get; set; }

		// Token: 0x170088CF RID: 35023
		// (get) Token: 0x0601AECC RID: 110284 RVA: 0x0095019E File Offset: 0x0094E39E
		// (set) Token: 0x0601AECD RID: 110285 RVA: 0x009501A6 File Offset: 0x0094E3A6
		public uint SharedCount { get; set; }

		// Token: 0x170088D0 RID: 35024
		// (get) Token: 0x0601AECE RID: 110286 RVA: 0x009501AF File Offset: 0x0094E3AF
		// (set) Token: 0x0601AECF RID: 110287 RVA: 0x009501B7 File Offset: 0x0094E3B7
		public uint UpdateCount { get; set; }

		// Token: 0x170088D1 RID: 35025
		// (get) Token: 0x0601AED0 RID: 110288 RVA: 0x009501C0 File Offset: 0x0094E3C0
		// (set) Token: 0x0601AED1 RID: 110289 RVA: 0x009501C8 File Offset: 0x0094E3C8
		public uint ExclusiveCount { get; set; }

		// Token: 0x170088D2 RID: 35026
		// (get) Token: 0x0601AED2 RID: 110290 RVA: 0x009501D1 File Offset: 0x0094E3D1
		// (set) Token: 0x0601AED3 RID: 110291 RVA: 0x009501D9 File Offset: 0x0094E3D9
		public uint DestroyCount { get; set; }

		// Token: 0x170088D3 RID: 35027
		// (get) Token: 0x0601AED4 RID: 110292 RVA: 0x009501E2 File Offset: 0x0094E3E2
		// (set) Token: 0x0601AED5 RID: 110293 RVA: 0x009501EA File Offset: 0x0094E3EA
		public bool HasWaiters { get; set; }

		// Token: 0x170088D4 RID: 35028
		// (get) Token: 0x0601AED6 RID: 110294 RVA: 0x009501F3 File Offset: 0x0094E3F3
		// (set) Token: 0x0601AED7 RID: 110295 RVA: 0x009501FB File Offset: 0x0094E3FB
		public bool IsSuperlatch { get; set; }

		// Token: 0x170088D5 RID: 35029
		// (get) Token: 0x0601AED8 RID: 110296 RVA: 0x00950204 File Offset: 0x0094E404
		// (set) Token: 0x0601AED9 RID: 110297 RVA: 0x0095020C File Offset: 0x0094E40C
		public bool IsPoisoned { get; set; }

		// Token: 0x170088D6 RID: 35030
		// (get) Token: 0x0601AEDA RID: 110298 RVA: 0x00950215 File Offset: 0x0094E415
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_demoted";
			}
		}

		// Token: 0x0601AEDB RID: 110299 RVA: 0x0095021C File Offset: 0x0094E41C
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
