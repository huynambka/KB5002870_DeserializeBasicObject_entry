using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002930 RID: 10544
	internal sealed class HadrCaptureLogBlock : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B7C RID: 31612
		// (get) Token: 0x060191FB RID: 102907 RVA: 0x009314ED File Offset: 0x0092F6ED
		// (set) Token: 0x060191FC RID: 102908 RVA: 0x009314F5 File Offset: 0x0092F6F5
		public ulong LogBlockId { get; set; }

		// Token: 0x17007B7D RID: 31613
		// (get) Token: 0x060191FD RID: 102909 RVA: 0x009314FE File Offset: 0x0092F6FE
		// (set) Token: 0x060191FE RID: 102910 RVA: 0x00931506 File Offset: 0x0092F706
		public uint LogBlockSize { get; set; }

		// Token: 0x17007B7E RID: 31614
		// (get) Token: 0x060191FF RID: 102911 RVA: 0x0093150F File Offset: 0x0092F70F
		// (set) Token: 0x06019200 RID: 102912 RVA: 0x00931517 File Offset: 0x0092F717
		public ulong LogBlockSequence { get; set; }

		// Token: 0x17007B7F RID: 31615
		// (get) Token: 0x06019201 RID: 102913 RVA: 0x00931520 File Offset: 0x0092F720
		// (set) Token: 0x06019202 RID: 102914 RVA: 0x00931528 File Offset: 0x0092F728
		public ulong LogBlockAcknowledgmentSequence { get; set; }

		// Token: 0x17007B80 RID: 31616
		// (get) Token: 0x06019203 RID: 102915 RVA: 0x00931531 File Offset: 0x0092F731
		// (set) Token: 0x06019204 RID: 102916 RVA: 0x00931539 File Offset: 0x0092F739
		public uint QueueSize { get; set; }

		// Token: 0x17007B81 RID: 31617
		// (get) Token: 0x06019205 RID: 102917 RVA: 0x00931542 File Offset: 0x0092F742
		// (set) Token: 0x06019206 RID: 102918 RVA: 0x0093154A File Offset: 0x0092F74A
		public ushort Mode { get; set; }

		// Token: 0x17007B82 RID: 31618
		// (get) Token: 0x06019207 RID: 102919 RVA: 0x00931553 File Offset: 0x0092F753
		// (set) Token: 0x06019208 RID: 102920 RVA: 0x0093155B File Offset: 0x0092F75B
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x17007B83 RID: 31619
		// (get) Token: 0x06019209 RID: 102921 RVA: 0x00931564 File Offset: 0x0092F764
		// (set) Token: 0x0601920A RID: 102922 RVA: 0x0093156C File Offset: 0x0092F76C
		public Guid AvailabilityReplicaId { get; set; }

		// Token: 0x17007B84 RID: 31620
		// (get) Token: 0x0601920B RID: 102923 RVA: 0x00931575 File Offset: 0x0092F775
		// (set) Token: 0x0601920C RID: 102924 RVA: 0x0093157D File Offset: 0x0092F77D
		public Guid DatabaseReplicaId { get; set; }

		// Token: 0x17007B85 RID: 31621
		// (get) Token: 0x0601920D RID: 102925 RVA: 0x00931586 File Offset: 0x0092F786
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_capture_log_block";
			}
		}

		// Token: 0x0601920E RID: 102926 RVA: 0x00931590 File Offset: 0x0092F790
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogBlockSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LogBlockSequence = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LogBlockAcknowledgmentSequence = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.QueueSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Mode = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.AvailabilityGroupId = Guid.Parse(value);
				return;
			case 7:
				this.AvailabilityReplicaId = Guid.Parse(value);
				return;
			case 8:
				this.DatabaseReplicaId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
