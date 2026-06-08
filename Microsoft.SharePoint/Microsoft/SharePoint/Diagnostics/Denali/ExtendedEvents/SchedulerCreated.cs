using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002857 RID: 10327
	internal sealed class SchedulerCreated : SqlDenaliExtendedEvent
	{
		// Token: 0x170076AA RID: 30378
		// (get) Token: 0x0601877E RID: 100222 RVA: 0x009263CE File Offset: 0x009245CE
		// (set) Token: 0x0601877F RID: 100223 RVA: 0x009263D6 File Offset: 0x009245D6
		public uint Id { get; set; }

		// Token: 0x170076AB RID: 30379
		// (get) Token: 0x06018780 RID: 100224 RVA: 0x009263DF File Offset: 0x009245DF
		// (set) Token: 0x06018781 RID: 100225 RVA: 0x009263E7 File Offset: 0x009245E7
		public ushort NodeId { get; set; }

		// Token: 0x170076AC RID: 30380
		// (get) Token: 0x06018782 RID: 100226 RVA: 0x009263F0 File Offset: 0x009245F0
		// (set) Token: 0x06018783 RID: 100227 RVA: 0x009263F8 File Offset: 0x009245F8
		public SqlosWorkerType WorkerType { get; set; }

		// Token: 0x170076AD RID: 30381
		// (get) Token: 0x06018784 RID: 100228 RVA: 0x00926401 File Offset: 0x00924601
		// (set) Token: 0x06018785 RID: 100229 RVA: 0x00926409 File Offset: 0x00924609
		public uint Priority { get; set; }

		// Token: 0x170076AE RID: 30382
		// (get) Token: 0x06018786 RID: 100230 RVA: 0x00926412 File Offset: 0x00924612
		// (set) Token: 0x06018787 RID: 100231 RVA: 0x0092641A File Offset: 0x0092461A
		public ulong AffinityMask { get; set; }

		// Token: 0x170076AF RID: 30383
		// (get) Token: 0x06018788 RID: 100232 RVA: 0x00926423 File Offset: 0x00924623
		// (set) Token: 0x06018789 RID: 100233 RVA: 0x0092642B File Offset: 0x0092462B
		public uint IdealWorkerLimit { get; set; }

		// Token: 0x170076B0 RID: 30384
		// (get) Token: 0x0601878A RID: 100234 RVA: 0x00926434 File Offset: 0x00924634
		// (set) Token: 0x0601878B RID: 100235 RVA: 0x0092643C File Offset: 0x0092463C
		public bool IsHidden { get; set; }

		// Token: 0x170076B1 RID: 30385
		// (get) Token: 0x0601878C RID: 100236 RVA: 0x00926445 File Offset: 0x00924645
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_created";
			}
		}

		// Token: 0x0601878D RID: 100237 RVA: 0x0092644C File Offset: 0x0092464C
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
