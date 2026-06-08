using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002936 RID: 10550
	internal sealed class HadrDbCommitMgrSetPolicy : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BA9 RID: 31657
		// (get) Token: 0x0601925B RID: 103003 RVA: 0x00931B62 File Offset: 0x0092FD62
		// (set) Token: 0x0601925C RID: 103004 RVA: 0x00931B6A File Offset: 0x0092FD6A
		public uint DatabaseId { get; set; }

		// Token: 0x17007BAA RID: 31658
		// (get) Token: 0x0601925D RID: 103005 RVA: 0x00931B73 File Offset: 0x0092FD73
		// (set) Token: 0x0601925E RID: 103006 RVA: 0x00931B7B File Offset: 0x0092FD7B
		public SqlserverHadrCommitPolicy CommitPolicy { get; set; }

		// Token: 0x17007BAB RID: 31659
		// (get) Token: 0x0601925F RID: 103007 RVA: 0x00931B84 File Offset: 0x0092FD84
		// (set) Token: 0x06019260 RID: 103008 RVA: 0x00931B8C File Offset: 0x0092FD8C
		public uint Delay { get; set; }

		// Token: 0x17007BAC RID: 31660
		// (get) Token: 0x06019261 RID: 103009 RVA: 0x00931B95 File Offset: 0x0092FD95
		// (set) Token: 0x06019262 RID: 103010 RVA: 0x00931B9D File Offset: 0x0092FD9D
		public Guid GroupId { get; set; }

		// Token: 0x17007BAD RID: 31661
		// (get) Token: 0x06019263 RID: 103011 RVA: 0x00931BA6 File Offset: 0x0092FDA6
		// (set) Token: 0x06019264 RID: 103012 RVA: 0x00931BAE File Offset: 0x0092FDAE
		public Guid ReplicaId { get; set; }

		// Token: 0x17007BAE RID: 31662
		// (get) Token: 0x06019265 RID: 103013 RVA: 0x00931BB7 File Offset: 0x0092FDB7
		// (set) Token: 0x06019266 RID: 103014 RVA: 0x00931BBF File Offset: 0x0092FDBF
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007BAF RID: 31663
		// (get) Token: 0x06019267 RID: 103015 RVA: 0x00931BC8 File Offset: 0x0092FDC8
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_commit_mgr_set_policy";
			}
		}

		// Token: 0x06019268 RID: 103016 RVA: 0x00931BD0 File Offset: 0x0092FDD0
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
