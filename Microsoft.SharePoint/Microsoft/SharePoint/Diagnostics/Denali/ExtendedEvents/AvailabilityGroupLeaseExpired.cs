using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002876 RID: 10358
	internal sealed class AvailabilityGroupLeaseExpired : SqlDenaliExtendedEvent
	{
		// Token: 0x17007788 RID: 30600
		// (get) Token: 0x06018959 RID: 100697 RVA: 0x009283E7 File Offset: 0x009265E7
		// (set) Token: 0x0601895A RID: 100698 RVA: 0x009283EF File Offset: 0x009265EF
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x17007789 RID: 30601
		// (get) Token: 0x0601895B RID: 100699 RVA: 0x009283F8 File Offset: 0x009265F8
		// (set) Token: 0x0601895C RID: 100700 RVA: 0x00928400 File Offset: 0x00926600
		public string AvailabilityGroupName { get; set; }

		// Token: 0x1700778A RID: 30602
		// (get) Token: 0x0601895D RID: 100701 RVA: 0x00928409 File Offset: 0x00926609
		public override string EventName
		{
			get
			{
				return "sqlserver.availability_group_lease_expired";
			}
		}

		// Token: 0x0601895E RID: 100702 RVA: 0x00928410 File Offset: 0x00926610
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AvailabilityGroupId = Guid.Parse(value);
				return;
			case 1:
				this.AvailabilityGroupName = value;
				return;
			default:
				return;
			}
		}
	}
}
