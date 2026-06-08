using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200294B RID: 10571
	internal sealed class HadrDbPartnerSetSyncState : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C54 RID: 31828
		// (get) Token: 0x060193C6 RID: 103366 RVA: 0x00933370 File Offset: 0x00931570
		// (set) Token: 0x060193C7 RID: 103367 RVA: 0x00933378 File Offset: 0x00931578
		public uint DatabaseId { get; set; }

		// Token: 0x17007C55 RID: 31829
		// (get) Token: 0x060193C8 RID: 103368 RVA: 0x00933381 File Offset: 0x00931581
		// (set) Token: 0x060193C9 RID: 103369 RVA: 0x00933389 File Offset: 0x00931589
		public SqlserverHadrCommitPolicy CommitPolicy { get; set; }

		// Token: 0x17007C56 RID: 31830
		// (get) Token: 0x060193CA RID: 103370 RVA: 0x00933392 File Offset: 0x00931592
		// (set) Token: 0x060193CB RID: 103371 RVA: 0x0093339A File Offset: 0x0093159A
		public SqlserverHadrCommitPolicy CommitPolicyTarget { get; set; }

		// Token: 0x17007C57 RID: 31831
		// (get) Token: 0x060193CC RID: 103372 RVA: 0x009333A3 File Offset: 0x009315A3
		// (set) Token: 0x060193CD RID: 103373 RVA: 0x009333AB File Offset: 0x009315AB
		public SqlserverHadrSyncState SyncState { get; set; }

		// Token: 0x17007C58 RID: 31832
		// (get) Token: 0x060193CE RID: 103374 RVA: 0x009333B4 File Offset: 0x009315B4
		// (set) Token: 0x060193CF RID: 103375 RVA: 0x009333BC File Offset: 0x009315BC
		public ulong SyncLogBlock { get; set; }

		// Token: 0x17007C59 RID: 31833
		// (get) Token: 0x060193D0 RID: 103376 RVA: 0x009333C5 File Offset: 0x009315C5
		// (set) Token: 0x060193D1 RID: 103377 RVA: 0x009333CD File Offset: 0x009315CD
		public Guid GroupId { get; set; }

		// Token: 0x17007C5A RID: 31834
		// (get) Token: 0x060193D2 RID: 103378 RVA: 0x009333D6 File Offset: 0x009315D6
		// (set) Token: 0x060193D3 RID: 103379 RVA: 0x009333DE File Offset: 0x009315DE
		public Guid ReplicaId { get; set; }

		// Token: 0x17007C5B RID: 31835
		// (get) Token: 0x060193D4 RID: 103380 RVA: 0x009333E7 File Offset: 0x009315E7
		// (set) Token: 0x060193D5 RID: 103381 RVA: 0x009333EF File Offset: 0x009315EF
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007C5C RID: 31836
		// (get) Token: 0x060193D6 RID: 103382 RVA: 0x009333F8 File Offset: 0x009315F8
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_partner_set_sync_state";
			}
		}

		// Token: 0x060193D7 RID: 103383 RVA: 0x00933400 File Offset: 0x00931600
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CommitPolicy = (SqlserverHadrCommitPolicy)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CommitPolicyTarget = (SqlserverHadrCommitPolicy)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.SyncState = (SqlserverHadrSyncState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SyncLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.GroupId = Guid.Parse(value);
				return;
			case 6:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 7:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
