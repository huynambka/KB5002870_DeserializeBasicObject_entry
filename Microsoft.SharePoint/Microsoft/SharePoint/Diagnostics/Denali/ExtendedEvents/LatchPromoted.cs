using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002988 RID: 10632
	internal sealed class LatchPromoted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007DD8 RID: 32216
		// (get) Token: 0x0601970B RID: 104203 RVA: 0x00936B8D File Offset: 0x00934D8D
		// (set) Token: 0x0601970C RID: 104204 RVA: 0x00936B95 File Offset: 0x00934D95
		public string Address { get; set; }

		// Token: 0x17007DD9 RID: 32217
		// (get) Token: 0x0601970D RID: 104205 RVA: 0x00936B9E File Offset: 0x00934D9E
		// (set) Token: 0x0601970E RID: 104206 RVA: 0x00936BA6 File Offset: 0x00934DA6
		public SqlserverLatchClass Class { get; set; }

		// Token: 0x17007DDA RID: 32218
		// (get) Token: 0x0601970F RID: 104207 RVA: 0x00936BAF File Offset: 0x00934DAF
		// (set) Token: 0x06019710 RID: 104208 RVA: 0x00936BB7 File Offset: 0x00934DB7
		public uint KeepCount { get; set; }

		// Token: 0x17007DDB RID: 32219
		// (get) Token: 0x06019711 RID: 104209 RVA: 0x00936BC0 File Offset: 0x00934DC0
		// (set) Token: 0x06019712 RID: 104210 RVA: 0x00936BC8 File Offset: 0x00934DC8
		public uint SharedCount { get; set; }

		// Token: 0x17007DDC RID: 32220
		// (get) Token: 0x06019713 RID: 104211 RVA: 0x00936BD1 File Offset: 0x00934DD1
		// (set) Token: 0x06019714 RID: 104212 RVA: 0x00936BD9 File Offset: 0x00934DD9
		public uint UpdateCount { get; set; }

		// Token: 0x17007DDD RID: 32221
		// (get) Token: 0x06019715 RID: 104213 RVA: 0x00936BE2 File Offset: 0x00934DE2
		// (set) Token: 0x06019716 RID: 104214 RVA: 0x00936BEA File Offset: 0x00934DEA
		public uint ExclusiveCount { get; set; }

		// Token: 0x17007DDE RID: 32222
		// (get) Token: 0x06019717 RID: 104215 RVA: 0x00936BF3 File Offset: 0x00934DF3
		// (set) Token: 0x06019718 RID: 104216 RVA: 0x00936BFB File Offset: 0x00934DFB
		public uint DestroyCount { get; set; }

		// Token: 0x17007DDF RID: 32223
		// (get) Token: 0x06019719 RID: 104217 RVA: 0x00936C04 File Offset: 0x00934E04
		// (set) Token: 0x0601971A RID: 104218 RVA: 0x00936C0C File Offset: 0x00934E0C
		public bool HasWaiters { get; set; }

		// Token: 0x17007DE0 RID: 32224
		// (get) Token: 0x0601971B RID: 104219 RVA: 0x00936C15 File Offset: 0x00934E15
		// (set) Token: 0x0601971C RID: 104220 RVA: 0x00936C1D File Offset: 0x00934E1D
		public bool IsSuperlatch { get; set; }

		// Token: 0x17007DE1 RID: 32225
		// (get) Token: 0x0601971D RID: 104221 RVA: 0x00936C26 File Offset: 0x00934E26
		// (set) Token: 0x0601971E RID: 104222 RVA: 0x00936C2E File Offset: 0x00934E2E
		public bool IsPoisoned { get; set; }

		// Token: 0x17007DE2 RID: 32226
		// (get) Token: 0x0601971F RID: 104223 RVA: 0x00936C37 File Offset: 0x00934E37
		// (set) Token: 0x06019720 RID: 104224 RVA: 0x00936C3F File Offset: 0x00934E3F
		public uint DatabaseId { get; set; }

		// Token: 0x17007DE3 RID: 32227
		// (get) Token: 0x06019721 RID: 104225 RVA: 0x00936C48 File Offset: 0x00934E48
		// (set) Token: 0x06019722 RID: 104226 RVA: 0x00936C50 File Offset: 0x00934E50
		public ushort FileId { get; set; }

		// Token: 0x17007DE4 RID: 32228
		// (get) Token: 0x06019723 RID: 104227 RVA: 0x00936C59 File Offset: 0x00934E59
		// (set) Token: 0x06019724 RID: 104228 RVA: 0x00936C61 File Offset: 0x00934E61
		public uint PageId { get; set; }

		// Token: 0x17007DE5 RID: 32229
		// (get) Token: 0x06019725 RID: 104229 RVA: 0x00936C6A File Offset: 0x00934E6A
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_promoted";
			}
		}

		// Token: 0x06019726 RID: 104230 RVA: 0x00936C74 File Offset: 0x00934E74
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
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
			case 10:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
