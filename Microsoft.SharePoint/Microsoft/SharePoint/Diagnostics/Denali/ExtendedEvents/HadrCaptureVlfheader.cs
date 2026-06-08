using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002931 RID: 10545
	internal sealed class HadrCaptureVlfheader : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B86 RID: 31622
		// (get) Token: 0x06019210 RID: 102928 RVA: 0x00931664 File Offset: 0x0092F864
		// (set) Token: 0x06019211 RID: 102929 RVA: 0x0093166C File Offset: 0x0092F86C
		public ulong LogBlockId { get; set; }

		// Token: 0x17007B87 RID: 31623
		// (get) Token: 0x06019212 RID: 102930 RVA: 0x00931675 File Offset: 0x0092F875
		// (set) Token: 0x06019213 RID: 102931 RVA: 0x0093167D File Offset: 0x0092F87D
		public ushort FileId { get; set; }

		// Token: 0x17007B88 RID: 31624
		// (get) Token: 0x06019214 RID: 102932 RVA: 0x00931686 File Offset: 0x0092F886
		// (set) Token: 0x06019215 RID: 102933 RVA: 0x0093168E File Offset: 0x0092F88E
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x17007B89 RID: 31625
		// (get) Token: 0x06019216 RID: 102934 RVA: 0x00931697 File Offset: 0x0092F897
		// (set) Token: 0x06019217 RID: 102935 RVA: 0x0093169F File Offset: 0x0092F89F
		public Guid AvailabilityReplicaId { get; set; }

		// Token: 0x17007B8A RID: 31626
		// (get) Token: 0x06019218 RID: 102936 RVA: 0x009316A8 File Offset: 0x0092F8A8
		// (set) Token: 0x06019219 RID: 102937 RVA: 0x009316B0 File Offset: 0x0092F8B0
		public Guid DatabaseReplicaId { get; set; }

		// Token: 0x17007B8B RID: 31627
		// (get) Token: 0x0601921A RID: 102938 RVA: 0x009316B9 File Offset: 0x0092F8B9
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_capture_vlfheader";
			}
		}

		// Token: 0x0601921B RID: 102939 RVA: 0x009316C0 File Offset: 0x0092F8C0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AvailabilityGroupId = Guid.Parse(value);
				return;
			case 3:
				this.AvailabilityReplicaId = Guid.Parse(value);
				return;
			case 4:
				this.DatabaseReplicaId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
