using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002934 RID: 10548
	internal sealed class HadrDbCommitMgrHarden : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B96 RID: 31638
		// (get) Token: 0x06019233 RID: 102963 RVA: 0x0093189B File Offset: 0x0092FA9B
		// (set) Token: 0x06019234 RID: 102964 RVA: 0x009318A3 File Offset: 0x0092FAA3
		public uint DatabaseId { get; set; }

		// Token: 0x17007B97 RID: 31639
		// (get) Token: 0x06019235 RID: 102965 RVA: 0x009318AC File Offset: 0x0092FAAC
		// (set) Token: 0x06019236 RID: 102966 RVA: 0x009318B4 File Offset: 0x0092FAB4
		public SqlserverHadrCommitPolicy CommitPolicy { get; set; }

		// Token: 0x17007B98 RID: 31640
		// (get) Token: 0x06019237 RID: 102967 RVA: 0x009318BD File Offset: 0x0092FABD
		// (set) Token: 0x06019238 RID: 102968 RVA: 0x009318C5 File Offset: 0x0092FAC5
		public uint Delay { get; set; }

		// Token: 0x17007B99 RID: 31641
		// (get) Token: 0x06019239 RID: 102969 RVA: 0x009318CE File Offset: 0x0092FACE
		// (set) Token: 0x0601923A RID: 102970 RVA: 0x009318D6 File Offset: 0x0092FAD6
		public ulong TimeToCommit { get; set; }

		// Token: 0x17007B9A RID: 31642
		// (get) Token: 0x0601923B RID: 102971 RVA: 0x009318DF File Offset: 0x0092FADF
		// (set) Token: 0x0601923C RID: 102972 RVA: 0x009318E7 File Offset: 0x0092FAE7
		public uint Result { get; set; }

		// Token: 0x17007B9B RID: 31643
		// (get) Token: 0x0601923D RID: 102973 RVA: 0x009318F0 File Offset: 0x0092FAF0
		// (set) Token: 0x0601923E RID: 102974 RVA: 0x009318F8 File Offset: 0x0092FAF8
		public uint ValidLease { get; set; }

		// Token: 0x17007B9C RID: 31644
		// (get) Token: 0x0601923F RID: 102975 RVA: 0x00931901 File Offset: 0x0092FB01
		// (set) Token: 0x06019240 RID: 102976 RVA: 0x00931909 File Offset: 0x0092FB09
		public ulong WaitLogBlock { get; set; }

		// Token: 0x17007B9D RID: 31645
		// (get) Token: 0x06019241 RID: 102977 RVA: 0x00931912 File Offset: 0x0092FB12
		// (set) Token: 0x06019242 RID: 102978 RVA: 0x0093191A File Offset: 0x0092FB1A
		public ulong HardenedLogBlock { get; set; }

		// Token: 0x17007B9E RID: 31646
		// (get) Token: 0x06019243 RID: 102979 RVA: 0x00931923 File Offset: 0x0092FB23
		// (set) Token: 0x06019244 RID: 102980 RVA: 0x0093192B File Offset: 0x0092FB2B
		public Guid GroupId { get; set; }

		// Token: 0x17007B9F RID: 31647
		// (get) Token: 0x06019245 RID: 102981 RVA: 0x00931934 File Offset: 0x0092FB34
		// (set) Token: 0x06019246 RID: 102982 RVA: 0x0093193C File Offset: 0x0092FB3C
		public Guid ReplicaId { get; set; }

		// Token: 0x17007BA0 RID: 31648
		// (get) Token: 0x06019247 RID: 102983 RVA: 0x00931945 File Offset: 0x0092FB45
		// (set) Token: 0x06019248 RID: 102984 RVA: 0x0093194D File Offset: 0x0092FB4D
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007BA1 RID: 31649
		// (get) Token: 0x06019249 RID: 102985 RVA: 0x00931956 File Offset: 0x0092FB56
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_commit_mgr_harden";
			}
		}

		// Token: 0x0601924A RID: 102986 RVA: 0x00931960 File Offset: 0x0092FB60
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
				this.TimeToCommit = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Result = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ValidLease = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.WaitLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.HardenedLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.GroupId = Guid.Parse(value);
				return;
			case 9:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 10:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
