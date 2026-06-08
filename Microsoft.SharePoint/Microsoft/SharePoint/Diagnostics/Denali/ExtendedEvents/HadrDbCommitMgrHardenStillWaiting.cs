using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002935 RID: 10549
	internal sealed class HadrDbCommitMgrHardenStillWaiting : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BA2 RID: 31650
		// (get) Token: 0x0601924C RID: 102988 RVA: 0x00931A60 File Offset: 0x0092FC60
		// (set) Token: 0x0601924D RID: 102989 RVA: 0x00931A68 File Offset: 0x0092FC68
		public uint DatabaseId { get; set; }

		// Token: 0x17007BA3 RID: 31651
		// (get) Token: 0x0601924E RID: 102990 RVA: 0x00931A71 File Offset: 0x0092FC71
		// (set) Token: 0x0601924F RID: 102991 RVA: 0x00931A79 File Offset: 0x0092FC79
		public ulong WaitTime { get; set; }

		// Token: 0x17007BA4 RID: 31652
		// (get) Token: 0x06019250 RID: 102992 RVA: 0x00931A82 File Offset: 0x0092FC82
		// (set) Token: 0x06019251 RID: 102993 RVA: 0x00931A8A File Offset: 0x0092FC8A
		public ulong WaitLogBlock { get; set; }

		// Token: 0x17007BA5 RID: 31653
		// (get) Token: 0x06019252 RID: 102994 RVA: 0x00931A93 File Offset: 0x0092FC93
		// (set) Token: 0x06019253 RID: 102995 RVA: 0x00931A9B File Offset: 0x0092FC9B
		public Guid GroupId { get; set; }

		// Token: 0x17007BA6 RID: 31654
		// (get) Token: 0x06019254 RID: 102996 RVA: 0x00931AA4 File Offset: 0x0092FCA4
		// (set) Token: 0x06019255 RID: 102997 RVA: 0x00931AAC File Offset: 0x0092FCAC
		public Guid ReplicaId { get; set; }

		// Token: 0x17007BA7 RID: 31655
		// (get) Token: 0x06019256 RID: 102998 RVA: 0x00931AB5 File Offset: 0x0092FCB5
		// (set) Token: 0x06019257 RID: 102999 RVA: 0x00931ABD File Offset: 0x0092FCBD
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007BA8 RID: 31656
		// (get) Token: 0x06019258 RID: 103000 RVA: 0x00931AC6 File Offset: 0x0092FCC6
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_commit_mgr_harden_still_waiting";
			}
		}

		// Token: 0x06019259 RID: 103001 RVA: 0x00931AD0 File Offset: 0x0092FCD0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.WaitTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.WaitLogBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
