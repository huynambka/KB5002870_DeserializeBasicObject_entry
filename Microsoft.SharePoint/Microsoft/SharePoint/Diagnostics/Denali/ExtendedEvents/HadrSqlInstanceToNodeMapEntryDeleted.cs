using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002963 RID: 10595
	internal sealed class HadrSqlInstanceToNodeMapEntryDeleted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CE2 RID: 31970
		// (get) Token: 0x060194FA RID: 103674 RVA: 0x0093477D File Offset: 0x0093297D
		// (set) Token: 0x060194FB RID: 103675 RVA: 0x00934785 File Offset: 0x00932985
		public string AvailabilityGroupId { get; set; }

		// Token: 0x17007CE3 RID: 31971
		// (get) Token: 0x060194FC RID: 103676 RVA: 0x0093478E File Offset: 0x0093298E
		// (set) Token: 0x060194FD RID: 103677 RVA: 0x00934796 File Offset: 0x00932996
		public string SqlInstanceName { get; set; }

		// Token: 0x17007CE4 RID: 31972
		// (get) Token: 0x060194FE RID: 103678 RVA: 0x0093479F File Offset: 0x0093299F
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_sql_instance_to_node_map_entry_deleted";
			}
		}

		// Token: 0x060194FF RID: 103679 RVA: 0x009347A8 File Offset: 0x009329A8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AvailabilityGroupId = value;
				return;
			case 1:
				this.SqlInstanceName = value;
				return;
			default:
				return;
			}
		}
	}
}
