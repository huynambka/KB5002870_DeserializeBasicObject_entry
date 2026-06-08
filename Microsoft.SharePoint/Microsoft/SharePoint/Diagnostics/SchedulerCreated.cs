using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AE6 RID: 10982
	internal sealed class SchedulerCreated : SqlExtendedEvent
	{
		// Token: 0x170084EA RID: 34026
		// (get) Token: 0x0601A64E RID: 108110 RVA: 0x00947152 File Offset: 0x00945352
		// (set) Token: 0x0601A64F RID: 108111 RVA: 0x0094715A File Offset: 0x0094535A
		public uint Id { get; set; }

		// Token: 0x170084EB RID: 34027
		// (get) Token: 0x0601A650 RID: 108112 RVA: 0x00947163 File Offset: 0x00945363
		// (set) Token: 0x0601A651 RID: 108113 RVA: 0x0094716B File Offset: 0x0094536B
		public ushort NodeId { get; set; }

		// Token: 0x170084EC RID: 34028
		// (get) Token: 0x0601A652 RID: 108114 RVA: 0x00947174 File Offset: 0x00945374
		// (set) Token: 0x0601A653 RID: 108115 RVA: 0x0094717C File Offset: 0x0094537C
		public SqlosWorkerType WorkerType { get; set; }

		// Token: 0x170084ED RID: 34029
		// (get) Token: 0x0601A654 RID: 108116 RVA: 0x00947185 File Offset: 0x00945385
		// (set) Token: 0x0601A655 RID: 108117 RVA: 0x0094718D File Offset: 0x0094538D
		public uint Priority { get; set; }

		// Token: 0x170084EE RID: 34030
		// (get) Token: 0x0601A656 RID: 108118 RVA: 0x00947196 File Offset: 0x00945396
		// (set) Token: 0x0601A657 RID: 108119 RVA: 0x0094719E File Offset: 0x0094539E
		public ulong AffinityMask { get; set; }

		// Token: 0x170084EF RID: 34031
		// (get) Token: 0x0601A658 RID: 108120 RVA: 0x009471A7 File Offset: 0x009453A7
		// (set) Token: 0x0601A659 RID: 108121 RVA: 0x009471AF File Offset: 0x009453AF
		public uint IdealWorkerLimit { get; set; }

		// Token: 0x170084F0 RID: 34032
		// (get) Token: 0x0601A65A RID: 108122 RVA: 0x009471B8 File Offset: 0x009453B8
		// (set) Token: 0x0601A65B RID: 108123 RVA: 0x009471C0 File Offset: 0x009453C0
		public bool IsHidden { get; set; }

		// Token: 0x170084F1 RID: 34033
		// (get) Token: 0x0601A65C RID: 108124 RVA: 0x009471C9 File Offset: 0x009453C9
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_created";
			}
		}

		// Token: 0x0601A65D RID: 108125 RVA: 0x009471D0 File Offset: 0x009453D0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NodeId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.WorkerType = (SqlosWorkerType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Priority = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.AffinityMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.IdealWorkerLimit = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.IsHidden = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
