using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002933 RID: 10547
	internal sealed class HadrDatabaseReplicaDisjoinCompletion : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B92 RID: 31634
		// (get) Token: 0x0601922A RID: 102954 RVA: 0x00931814 File Offset: 0x0092FA14
		// (set) Token: 0x0601922B RID: 102955 RVA: 0x0093181C File Offset: 0x0092FA1C
		public uint DatabaseId { get; set; }

		// Token: 0x17007B93 RID: 31635
		// (get) Token: 0x0601922C RID: 102956 RVA: 0x00931825 File Offset: 0x0092FA25
		// (set) Token: 0x0601922D RID: 102957 RVA: 0x0093182D File Offset: 0x0092FA2D
		public string AvailabilityGroupName { get; set; }

		// Token: 0x17007B94 RID: 31636
		// (get) Token: 0x0601922E RID: 102958 RVA: 0x00931836 File Offset: 0x0092FA36
		// (set) Token: 0x0601922F RID: 102959 RVA: 0x0093183E File Offset: 0x0092FA3E
		public string DatabaseName { get; set; }

		// Token: 0x17007B95 RID: 31637
		// (get) Token: 0x06019230 RID: 102960 RVA: 0x00931847 File Offset: 0x0092FA47
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_database_replica_disjoin_completion";
			}
		}

		// Token: 0x06019231 RID: 102961 RVA: 0x00931850 File Offset: 0x0092FA50
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AvailabilityGroupName = value;
				return;
			case 2:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
