using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002949 RID: 10569
	internal sealed class HadrDbManagerUserControl : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C45 RID: 31813
		// (get) Token: 0x060193A6 RID: 103334 RVA: 0x00933148 File Offset: 0x00931348
		// (set) Token: 0x060193A7 RID: 103335 RVA: 0x00933150 File Offset: 0x00931350
		public uint DatabaseId { get; set; }

		// Token: 0x17007C46 RID: 31814
		// (get) Token: 0x060193A8 RID: 103336 RVA: 0x00933159 File Offset: 0x00931359
		// (set) Token: 0x060193A9 RID: 103337 RVA: 0x00933161 File Offset: 0x00931361
		public SqlserverHadrDbMgrEnableDisable UsersStatus { get; set; }

		// Token: 0x17007C47 RID: 31815
		// (get) Token: 0x060193AA RID: 103338 RVA: 0x0093316A File Offset: 0x0093136A
		// (set) Token: 0x060193AB RID: 103339 RVA: 0x00933172 File Offset: 0x00931372
		public SqlserverHadrDbMgrShutdown ShutdownType { get; set; }

		// Token: 0x17007C48 RID: 31816
		// (get) Token: 0x060193AC RID: 103340 RVA: 0x0093317B File Offset: 0x0093137B
		// (set) Token: 0x060193AD RID: 103341 RVA: 0x00933183 File Offset: 0x00931383
		public Guid GroupId { get; set; }

		// Token: 0x17007C49 RID: 31817
		// (get) Token: 0x060193AE RID: 103342 RVA: 0x0093318C File Offset: 0x0093138C
		// (set) Token: 0x060193AF RID: 103343 RVA: 0x00933194 File Offset: 0x00931394
		public Guid ReplicaId { get; set; }

		// Token: 0x17007C4A RID: 31818
		// (get) Token: 0x060193B0 RID: 103344 RVA: 0x0093319D File Offset: 0x0093139D
		// (set) Token: 0x060193B1 RID: 103345 RVA: 0x009331A5 File Offset: 0x009313A5
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007C4B RID: 31819
		// (get) Token: 0x060193B2 RID: 103346 RVA: 0x009331AE File Offset: 0x009313AE
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_user_control";
			}
		}

		// Token: 0x060193B3 RID: 103347 RVA: 0x009331B8 File Offset: 0x009313B8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.UsersStatus = (SqlserverHadrDbMgrEnableDisable)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ShutdownType = (SqlserverHadrDbMgrShutdown)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.GroupId = Guid.Parse(value);
				return;
			case 4:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 5:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
