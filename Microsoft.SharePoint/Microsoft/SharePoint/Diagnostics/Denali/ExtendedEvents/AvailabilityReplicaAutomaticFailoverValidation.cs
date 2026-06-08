using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002877 RID: 10359
	internal sealed class AvailabilityReplicaAutomaticFailoverValidation : SqlDenaliExtendedEvent
	{
		// Token: 0x1700778B RID: 30603
		// (get) Token: 0x06018960 RID: 100704 RVA: 0x0092844A File Offset: 0x0092664A
		// (set) Token: 0x06018961 RID: 100705 RVA: 0x00928452 File Offset: 0x00926652
		public bool ForcedQuorum { get; set; }

		// Token: 0x1700778C RID: 30604
		// (get) Token: 0x06018962 RID: 100706 RVA: 0x0092845B File Offset: 0x0092665B
		// (set) Token: 0x06018963 RID: 100707 RVA: 0x00928463 File Offset: 0x00926663
		public bool JoinedAndSynchronized { get; set; }

		// Token: 0x1700778D RID: 30605
		// (get) Token: 0x06018964 RID: 100708 RVA: 0x0092846C File Offset: 0x0092666C
		// (set) Token: 0x06018965 RID: 100709 RVA: 0x00928474 File Offset: 0x00926674
		public bool PreviousPrimaryOrAutomaticFailoverTarget { get; set; }

		// Token: 0x1700778E RID: 30606
		// (get) Token: 0x06018966 RID: 100710 RVA: 0x0092847D File Offset: 0x0092667D
		// (set) Token: 0x06018967 RID: 100711 RVA: 0x00928485 File Offset: 0x00926685
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x1700778F RID: 30607
		// (get) Token: 0x06018968 RID: 100712 RVA: 0x0092848E File Offset: 0x0092668E
		// (set) Token: 0x06018969 RID: 100713 RVA: 0x00928496 File Offset: 0x00926696
		public string AvailabilityGroupName { get; set; }

		// Token: 0x17007790 RID: 30608
		// (get) Token: 0x0601896A RID: 100714 RVA: 0x0092849F File Offset: 0x0092669F
		// (set) Token: 0x0601896B RID: 100715 RVA: 0x009284A7 File Offset: 0x009266A7
		public Guid AvailabilityReplicaId { get; set; }

		// Token: 0x17007791 RID: 30609
		// (get) Token: 0x0601896C RID: 100716 RVA: 0x009284B0 File Offset: 0x009266B0
		public override string EventName
		{
			get
			{
				return "sqlserver.availability_replica_automatic_failover_validation";
			}
		}

		// Token: 0x0601896D RID: 100717 RVA: 0x009284B8 File Offset: 0x009266B8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ForcedQuorum = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.JoinedAndSynchronized = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PreviousPrimaryOrAutomaticFailoverTarget = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AvailabilityGroupId = Guid.Parse(value);
				return;
			case 4:
				this.AvailabilityGroupName = value;
				return;
			case 5:
				this.AvailabilityReplicaId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
