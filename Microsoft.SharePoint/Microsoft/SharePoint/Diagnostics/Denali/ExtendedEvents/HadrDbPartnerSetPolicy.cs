using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200294A RID: 10570
	internal sealed class HadrDbPartnerSetPolicy : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C4C RID: 31820
		// (get) Token: 0x060193B5 RID: 103349 RVA: 0x0093324A File Offset: 0x0093144A
		// (set) Token: 0x060193B6 RID: 103350 RVA: 0x00933252 File Offset: 0x00931452
		public uint DatabaseId { get; set; }

		// Token: 0x17007C4D RID: 31821
		// (get) Token: 0x060193B7 RID: 103351 RVA: 0x0093325B File Offset: 0x0093145B
		// (set) Token: 0x060193B8 RID: 103352 RVA: 0x00933263 File Offset: 0x00931463
		public SqlserverHadrCommitPolicy CommitPolicy { get; set; }

		// Token: 0x17007C4E RID: 31822
		// (get) Token: 0x060193B9 RID: 103353 RVA: 0x0093326C File Offset: 0x0093146C
		// (set) Token: 0x060193BA RID: 103354 RVA: 0x00933274 File Offset: 0x00931474
		public SqlserverHadrCommitPolicy CommitPolicyTarget { get; set; }

		// Token: 0x17007C4F RID: 31823
		// (get) Token: 0x060193BB RID: 103355 RVA: 0x0093327D File Offset: 0x0093147D
		// (set) Token: 0x060193BC RID: 103356 RVA: 0x00933285 File Offset: 0x00931485
		public uint Delay { get; set; }

		// Token: 0x17007C50 RID: 31824
		// (get) Token: 0x060193BD RID: 103357 RVA: 0x0093328E File Offset: 0x0093148E
		// (set) Token: 0x060193BE RID: 103358 RVA: 0x00933296 File Offset: 0x00931496
		public Guid GroupId { get; set; }

		// Token: 0x17007C51 RID: 31825
		// (get) Token: 0x060193BF RID: 103359 RVA: 0x0093329F File Offset: 0x0093149F
		// (set) Token: 0x060193C0 RID: 103360 RVA: 0x009332A7 File Offset: 0x009314A7
		public Guid ReplicaId { get; set; }

		// Token: 0x17007C52 RID: 31826
		// (get) Token: 0x060193C1 RID: 103361 RVA: 0x009332B0 File Offset: 0x009314B0
		// (set) Token: 0x060193C2 RID: 103362 RVA: 0x009332B8 File Offset: 0x009314B8
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007C53 RID: 31827
		// (get) Token: 0x060193C3 RID: 103363 RVA: 0x009332C1 File Offset: 0x009314C1
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_partner_set_policy";
			}
		}

		// Token: 0x060193C4 RID: 103364 RVA: 0x009332C8 File Offset: 0x009314C8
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
				this.Delay = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.GroupId = Guid.Parse(value);
				return;
			case 5:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 6:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
