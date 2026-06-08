using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001664 RID: 5732
	[SubsetCallableType]
	[ClientCallableType(Name = "SPMigrationJobStatusCollection", ServerTypeId = "{B584E7EA-7FC7-4DD7-AAA6-45A098E356A6}", CollectionChildItemType = typeof(SPMigrationJobStatus), SampleUrl = "{apiroot}/migration/GetMigrationJobStatus(({JobId})")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMigrationJobStatusCollection : SPBaseCollection, IEnumerable<SPMigrationJobStatus>, IEnumerable
	{
		// Token: 0x0600E8C0 RID: 59584 RVA: 0x005B1DD5 File Offset: 0x005AFFD5
		public SPMigrationJobStatusCollection()
		{
		}

		// Token: 0x0600E8C1 RID: 59585 RVA: 0x005B1DE8 File Offset: 0x005AFFE8
		internal SPMigrationJobStatusCollection(IEnumerable<SPMigrationJobStatus> states)
		{
			foreach (SPMigrationJobStatus spmigrationJobStatus in states)
			{
				this.m_dict.Add(spmigrationJobStatus.JobId, spmigrationJobStatus);
			}
		}

		// Token: 0x17004715 RID: 18197
		// (get) Token: 0x0600E8C2 RID: 59586 RVA: 0x005B1E4C File Offset: 0x005B004C
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17004716 RID: 18198
		// (get) Token: 0x0600E8C3 RID: 59587 RVA: 0x005B1E4F File Offset: 0x005B004F
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_dict.Values.Count;
			}
		}

		// Token: 0x0600E8C4 RID: 59588 RVA: 0x005B1E61 File Offset: 0x005B0061
		internal override void Undirty()
		{
		}

		// Token: 0x0600E8C5 RID: 59589 RVA: 0x005B1E63 File Offset: 0x005B0063
		internal override object ItemAtIndex(int i)
		{
			if (this.m_jobIdArray == null)
			{
				this.m_jobIdArray = this.m_dict.Keys.ToList<Guid>();
			}
			return this.m_dict[this.m_jobIdArray[i]];
		}

		// Token: 0x17004717 RID: 18199
		public SPMigrationJobStatus this[Guid id]
		{
			get
			{
				if (!this.m_dict.ContainsKey(id))
				{
					return new SPMigrationJobStatus();
				}
				return new SPMigrationJobStatus
				{
					JobId = id,
					JobState = this.m_dict[id].JobState
				};
			}
		}

		// Token: 0x0600E8C7 RID: 59591 RVA: 0x005B1EE2 File Offset: 0x005B00E2
		IEnumerator<SPMigrationJobStatus> IEnumerable<SPMigrationJobStatus>.GetEnumerator()
		{
			if (this.m_jobIdArray == null)
			{
				this.m_jobIdArray = this.m_dict.Keys.ToList<Guid>();
			}
			return base.GetTypedEnumerator<SPMigrationJobStatus>();
		}

		// Token: 0x04009269 RID: 37481
		private readonly Dictionary<Guid, SPMigrationJobStatus> m_dict = new Dictionary<Guid, SPMigrationJobStatus>();

		// Token: 0x0400926A RID: 37482
		private List<Guid> m_jobIdArray;
	}
}
