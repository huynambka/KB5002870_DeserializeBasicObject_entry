using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028F6 RID: 10486
	internal sealed class DeadlockMonitorMemStats : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A33 RID: 31283
		// (get) Token: 0x06018F2F RID: 102191 RVA: 0x0092E657 File Offset: 0x0092C857
		// (set) Token: 0x06018F30 RID: 102192 RVA: 0x0092E65F File Offset: 0x0092C85F
		public ulong CountCycles { get; set; }

		// Token: 0x17007A34 RID: 31284
		// (get) Token: 0x06018F31 RID: 102193 RVA: 0x0092E668 File Offset: 0x0092C868
		// (set) Token: 0x06018F32 RID: 102194 RVA: 0x0092E670 File Offset: 0x0092C870
		public uint PeakMemUtil { get; set; }

		// Token: 0x17007A35 RID: 31285
		// (get) Token: 0x06018F33 RID: 102195 RVA: 0x0092E679 File Offset: 0x0092C879
		// (set) Token: 0x06018F34 RID: 102196 RVA: 0x0092E681 File Offset: 0x0092C881
		public uint VertexPrimaryPoolCap { get; set; }

		// Token: 0x17007A36 RID: 31286
		// (get) Token: 0x06018F35 RID: 102197 RVA: 0x0092E68A File Offset: 0x0092C88A
		// (set) Token: 0x06018F36 RID: 102198 RVA: 0x0092E692 File Offset: 0x0092C892
		public uint VertexSecondaryPoolCap { get; set; }

		// Token: 0x17007A37 RID: 31287
		// (get) Token: 0x06018F37 RID: 102199 RVA: 0x0092E69B File Offset: 0x0092C89B
		// (set) Token: 0x06018F38 RID: 102200 RVA: 0x0092E6A3 File Offset: 0x0092C8A3
		public uint VertexAvgAllocCount { get; set; }

		// Token: 0x17007A38 RID: 31288
		// (get) Token: 0x06018F39 RID: 102201 RVA: 0x0092E6AC File Offset: 0x0092C8AC
		// (set) Token: 0x06018F3A RID: 102202 RVA: 0x0092E6B4 File Offset: 0x0092C8B4
		public uint VertexMaxAllocCount { get; set; }

		// Token: 0x17007A39 RID: 31289
		// (get) Token: 0x06018F3B RID: 102203 RVA: 0x0092E6BD File Offset: 0x0092C8BD
		// (set) Token: 0x06018F3C RID: 102204 RVA: 0x0092E6C5 File Offset: 0x0092C8C5
		public uint EdgePrimaryPoolCap { get; set; }

		// Token: 0x17007A3A RID: 31290
		// (get) Token: 0x06018F3D RID: 102205 RVA: 0x0092E6CE File Offset: 0x0092C8CE
		// (set) Token: 0x06018F3E RID: 102206 RVA: 0x0092E6D6 File Offset: 0x0092C8D6
		public uint EdgeSecondaryPoolCap { get; set; }

		// Token: 0x17007A3B RID: 31291
		// (get) Token: 0x06018F3F RID: 102207 RVA: 0x0092E6DF File Offset: 0x0092C8DF
		// (set) Token: 0x06018F40 RID: 102208 RVA: 0x0092E6E7 File Offset: 0x0092C8E7
		public uint EdgeAvgAllocCount { get; set; }

		// Token: 0x17007A3C RID: 31292
		// (get) Token: 0x06018F41 RID: 102209 RVA: 0x0092E6F0 File Offset: 0x0092C8F0
		// (set) Token: 0x06018F42 RID: 102210 RVA: 0x0092E6F8 File Offset: 0x0092C8F8
		public uint EdgeMaxAllocCount { get; set; }

		// Token: 0x17007A3D RID: 31293
		// (get) Token: 0x06018F43 RID: 102211 RVA: 0x0092E701 File Offset: 0x0092C901
		// (set) Token: 0x06018F44 RID: 102212 RVA: 0x0092E709 File Offset: 0x0092C909
		public uint SccPrimaryPoolCap { get; set; }

		// Token: 0x17007A3E RID: 31294
		// (get) Token: 0x06018F45 RID: 102213 RVA: 0x0092E712 File Offset: 0x0092C912
		// (set) Token: 0x06018F46 RID: 102214 RVA: 0x0092E71A File Offset: 0x0092C91A
		public uint SccSecondaryPoolCap { get; set; }

		// Token: 0x17007A3F RID: 31295
		// (get) Token: 0x06018F47 RID: 102215 RVA: 0x0092E723 File Offset: 0x0092C923
		// (set) Token: 0x06018F48 RID: 102216 RVA: 0x0092E72B File Offset: 0x0092C92B
		public uint SccAvgAllocCount { get; set; }

		// Token: 0x17007A40 RID: 31296
		// (get) Token: 0x06018F49 RID: 102217 RVA: 0x0092E734 File Offset: 0x0092C934
		// (set) Token: 0x06018F4A RID: 102218 RVA: 0x0092E73C File Offset: 0x0092C93C
		public uint SccMaxAllocCount { get; set; }

		// Token: 0x17007A41 RID: 31297
		// (get) Token: 0x06018F4B RID: 102219 RVA: 0x0092E745 File Offset: 0x0092C945
		// (set) Token: 0x06018F4C RID: 102220 RVA: 0x0092E74D File Offset: 0x0092C94D
		public uint VertexHashPrimaryPoolCap { get; set; }

		// Token: 0x17007A42 RID: 31298
		// (get) Token: 0x06018F4D RID: 102221 RVA: 0x0092E756 File Offset: 0x0092C956
		// (set) Token: 0x06018F4E RID: 102222 RVA: 0x0092E75E File Offset: 0x0092C95E
		public uint VertexHashSecondaryPoolCap { get; set; }

		// Token: 0x17007A43 RID: 31299
		// (get) Token: 0x06018F4F RID: 102223 RVA: 0x0092E767 File Offset: 0x0092C967
		// (set) Token: 0x06018F50 RID: 102224 RVA: 0x0092E76F File Offset: 0x0092C96F
		public uint VertexHashAvgAllocCount { get; set; }

		// Token: 0x17007A44 RID: 31300
		// (get) Token: 0x06018F51 RID: 102225 RVA: 0x0092E778 File Offset: 0x0092C978
		// (set) Token: 0x06018F52 RID: 102226 RVA: 0x0092E780 File Offset: 0x0092C980
		public uint VertexHashMaxAllocCount { get; set; }

		// Token: 0x17007A45 RID: 31301
		// (get) Token: 0x06018F53 RID: 102227 RVA: 0x0092E789 File Offset: 0x0092C989
		public override string EventName
		{
			get
			{
				return "sqlserver.deadlock_monitor_mem_stats";
			}
		}

		// Token: 0x06018F54 RID: 102228 RVA: 0x0092E790 File Offset: 0x0092C990
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PeakMemUtil = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.VertexPrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.VertexSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.VertexAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.VertexMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.EdgePrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.EdgeSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.EdgeAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.EdgeMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.SccPrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.SccSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.SccAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.SccMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.VertexHashPrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.VertexHashSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.VertexHashAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.VertexHashMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
