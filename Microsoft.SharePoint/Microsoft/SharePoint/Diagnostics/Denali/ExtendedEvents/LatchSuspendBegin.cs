using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002989 RID: 10633
	internal sealed class LatchSuspendBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x17007DE6 RID: 32230
		// (get) Token: 0x06019728 RID: 104232 RVA: 0x00936DA5 File Offset: 0x00934FA5
		// (set) Token: 0x06019729 RID: 104233 RVA: 0x00936DAD File Offset: 0x00934FAD
		public string Address { get; set; }

		// Token: 0x17007DE7 RID: 32231
		// (get) Token: 0x0601972A RID: 104234 RVA: 0x00936DB6 File Offset: 0x00934FB6
		// (set) Token: 0x0601972B RID: 104235 RVA: 0x00936DBE File Offset: 0x00934FBE
		public SqlserverLatchMode Mode { get; set; }

		// Token: 0x17007DE8 RID: 32232
		// (get) Token: 0x0601972C RID: 104236 RVA: 0x00936DC7 File Offset: 0x00934FC7
		// (set) Token: 0x0601972D RID: 104237 RVA: 0x00936DCF File Offset: 0x00934FCF
		public SqlserverLatchClass Class { get; set; }

		// Token: 0x17007DE9 RID: 32233
		// (get) Token: 0x0601972E RID: 104238 RVA: 0x00936DD8 File Offset: 0x00934FD8
		// (set) Token: 0x0601972F RID: 104239 RVA: 0x00936DE0 File Offset: 0x00934FE0
		public uint KeepCount { get; set; }

		// Token: 0x17007DEA RID: 32234
		// (get) Token: 0x06019730 RID: 104240 RVA: 0x00936DE9 File Offset: 0x00934FE9
		// (set) Token: 0x06019731 RID: 104241 RVA: 0x00936DF1 File Offset: 0x00934FF1
		public uint SharedCount { get; set; }

		// Token: 0x17007DEB RID: 32235
		// (get) Token: 0x06019732 RID: 104242 RVA: 0x00936DFA File Offset: 0x00934FFA
		// (set) Token: 0x06019733 RID: 104243 RVA: 0x00936E02 File Offset: 0x00935002
		public uint UpdateCount { get; set; }

		// Token: 0x17007DEC RID: 32236
		// (get) Token: 0x06019734 RID: 104244 RVA: 0x00936E0B File Offset: 0x0093500B
		// (set) Token: 0x06019735 RID: 104245 RVA: 0x00936E13 File Offset: 0x00935013
		public uint ExclusiveCount { get; set; }

		// Token: 0x17007DED RID: 32237
		// (get) Token: 0x06019736 RID: 104246 RVA: 0x00936E1C File Offset: 0x0093501C
		// (set) Token: 0x06019737 RID: 104247 RVA: 0x00936E24 File Offset: 0x00935024
		public uint DestroyCount { get; set; }

		// Token: 0x17007DEE RID: 32238
		// (get) Token: 0x06019738 RID: 104248 RVA: 0x00936E2D File Offset: 0x0093502D
		// (set) Token: 0x06019739 RID: 104249 RVA: 0x00936E35 File Offset: 0x00935035
		public bool HasWaiters { get; set; }

		// Token: 0x17007DEF RID: 32239
		// (get) Token: 0x0601973A RID: 104250 RVA: 0x00936E3E File Offset: 0x0093503E
		// (set) Token: 0x0601973B RID: 104251 RVA: 0x00936E46 File Offset: 0x00935046
		public bool IsSuperlatch { get; set; }

		// Token: 0x17007DF0 RID: 32240
		// (get) Token: 0x0601973C RID: 104252 RVA: 0x00936E4F File Offset: 0x0093504F
		// (set) Token: 0x0601973D RID: 104253 RVA: 0x00936E57 File Offset: 0x00935057
		public bool IsPoisoned { get; set; }

		// Token: 0x17007DF1 RID: 32241
		// (get) Token: 0x0601973E RID: 104254 RVA: 0x00936E60 File Offset: 0x00935060
		// (set) Token: 0x0601973F RID: 104255 RVA: 0x00936E68 File Offset: 0x00935068
		public uint Timeout { get; set; }

		// Token: 0x17007DF2 RID: 32242
		// (get) Token: 0x06019740 RID: 104256 RVA: 0x00936E71 File Offset: 0x00935071
		// (set) Token: 0x06019741 RID: 104257 RVA: 0x00936E79 File Offset: 0x00935079
		public uint DatabaseId { get; set; }

		// Token: 0x17007DF3 RID: 32243
		// (get) Token: 0x06019742 RID: 104258 RVA: 0x00936E82 File Offset: 0x00935082
		// (set) Token: 0x06019743 RID: 104259 RVA: 0x00936E8A File Offset: 0x0093508A
		public ushort FileId { get; set; }

		// Token: 0x17007DF4 RID: 32244
		// (get) Token: 0x06019744 RID: 104260 RVA: 0x00936E93 File Offset: 0x00935093
		// (set) Token: 0x06019745 RID: 104261 RVA: 0x00936E9B File Offset: 0x0093509B
		public uint PageId { get; set; }

		// Token: 0x17007DF5 RID: 32245
		// (get) Token: 0x06019746 RID: 104262 RVA: 0x00936EA4 File Offset: 0x009350A4
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_suspend_begin";
			}
		}

		// Token: 0x06019747 RID: 104263 RVA: 0x00936EAC File Offset: 0x009350AC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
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
			case 12:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
