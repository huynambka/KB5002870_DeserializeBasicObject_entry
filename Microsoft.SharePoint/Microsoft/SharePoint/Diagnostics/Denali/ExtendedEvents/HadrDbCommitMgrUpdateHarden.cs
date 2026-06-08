using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002937 RID: 10551
	internal sealed class HadrDbCommitMgrUpdateHarden : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BB0 RID: 31664
		// (get) Token: 0x0601926A RID: 103018 RVA: 0x00931C62 File Offset: 0x0092FE62
		// (set) Token: 0x0601926B RID: 103019 RVA: 0x00931C6A File Offset: 0x0092FE6A
		public uint DatabaseId { get; set; }

		// Token: 0x17007BB1 RID: 31665
		// (get) Token: 0x0601926C RID: 103020 RVA: 0x00931C73 File Offset: 0x0092FE73
		// (set) Token: 0x0601926D RID: 103021 RVA: 0x00931C7B File Offset: 0x0092FE7B
		public SqlserverHadrCommitPolicy CommitPolicy { get; set; }

		// Token: 0x17007BB2 RID: 31666
		// (get) Token: 0x0601926E RID: 103022 RVA: 0x00931C84 File Offset: 0x0092FE84
		// (set) Token: 0x0601926F RID: 103023 RVA: 0x00931C8C File Offset: 0x0092FE8C
		public uint Delay { get; set; }

		// Token: 0x17007BB3 RID: 31667
		// (get) Token: 0x06019270 RID: 103024 RVA: 0x00931C95 File Offset: 0x0092FE95
		// (set) Token: 0x06019271 RID: 103025 RVA: 0x00931C9D File Offset: 0x0092FE9D
		public ulong PriorHardenedLogBlock { get; set; }

		// Token: 0x17007BB4 RID: 31668
		// (get) Token: 0x06019272 RID: 103026 RVA: 0x00931CA6 File Offset: 0x0092FEA6
		// (set) Token: 0x06019273 RID: 103027 RVA: 0x00931CAE File Offset: 0x0092FEAE
		public ulong NewHardenedLogBlock { get; set; }

		// Token: 0x17007BB5 RID: 31669
		// (get) Token: 0x06019274 RID: 103028 RVA: 0x00931CB7 File Offset: 0x0092FEB7
		// (set) Token: 0x06019275 RID: 103029 RVA: 0x00931CBF File Offset: 0x0092FEBF
		public Guid GroupId { get; set; }

		// Token: 0x17007BB6 RID: 31670
		// (get) Token: 0x06019276 RID: 103030 RVA: 0x00931CC8 File Offset: 0x0092FEC8
		// (set) Token: 0x06019277 RID: 103031 RVA: 0x00931CD0 File Offset: 0x0092FED0
		public Guid ReplicaId { get; set; }

		// Token: 0x17007BB7 RID: 31671
		// (get) Token: 0x06019278 RID: 103032 RVA: 0x00931CD9 File Offset: 0x0092FED9
		// (set) Token: 0x06019279 RID: 103033 RVA: 0x00931CE1 File Offset: 0x0092FEE1
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007BB8 RID: 31672
		// (get) Token: 0x0601927A RID: 103034 RVA: 0x00931CEA File Offset: 0x0092FEEA
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_commit_mgr_update_harden";
			}
		}

		// Token: 0x0601927B RID: 103035 RVA: 0x00931CF4 File Offset: 0x0092FEF4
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
				this.Delay = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PriorHardenedLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.NewHardenedLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
