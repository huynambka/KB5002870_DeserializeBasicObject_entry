using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C88 RID: 3208
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDatabaseSnapshotRestoreEvent
	{
		// Token: 0x060089A9 RID: 35241 RVA: 0x003CF25F File Offset: 0x003CD45F
		internal SPDatabaseSnapshotRestoreEvent(SPDatabaseSnapshot snapshot)
		{
			this.m_Snapshot = snapshot;
		}

		// Token: 0x17002919 RID: 10521
		// (get) Token: 0x060089AA RID: 35242 RVA: 0x003CF26E File Offset: 0x003CD46E
		public SPDatabaseSnapshot Snapshot
		{
			get
			{
				return this.m_Snapshot;
			}
		}

		// Token: 0x04004D87 RID: 19847
		private SPDatabaseSnapshot m_Snapshot;
	}
}
