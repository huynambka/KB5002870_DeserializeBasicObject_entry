using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CBC RID: 3260
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDatabaseSnapshotCollection : SPAutoSerializingObject, IEnumerable<SPDatabaseSnapshot>, IEnumerable
	{
		// Token: 0x06008C32 RID: 35890 RVA: 0x003D979D File Offset: 0x003D799D
		public SPDatabaseSnapshotCollection()
		{
			this.m_snapShotter = new SPSqlDatabaseSnapshotter();
		}

		// Token: 0x06008C33 RID: 35891 RVA: 0x003D97BF File Offset: 0x003D79BF
		internal SPDatabaseSnapshotCollection(SPDatabase database)
		{
			this.m_ContainingObject = database;
			this.m_snapShotter = new SPSqlDatabaseSnapshotter();
		}

		// Token: 0x17002A0A RID: 10762
		// (get) Token: 0x06008C34 RID: 35892 RVA: 0x003D97E8 File Offset: 0x003D79E8
		// (set) Token: 0x06008C35 RID: 35893 RVA: 0x003D97F0 File Offset: 0x003D79F0
		public string Path
		{
			get
			{
				return this.m_Path;
			}
			set
			{
				this.m_Path = value;
			}
		}

		// Token: 0x17002A0B RID: 10763
		// (get) Token: 0x06008C36 RID: 35894 RVA: 0x003D97F9 File Offset: 0x003D79F9
		public bool IsSnapshotSupported
		{
			get
			{
				return this.m_snapShotter.IsSnapshotSupported(this.Database);
			}
		}

		// Token: 0x17002A0C RID: 10764
		// (get) Token: 0x06008C37 RID: 35895 RVA: 0x003D980C File Offset: 0x003D7A0C
		internal SPDatabase Database
		{
			get
			{
				return (SPDatabase)this.m_ContainingObject;
			}
		}

		// Token: 0x17002A0D RID: 10765
		// (get) Token: 0x06008C38 RID: 35896 RVA: 0x003D9819 File Offset: 0x003D7A19
		public int Count
		{
			get
			{
				if (this.m_Snapshots == null)
				{
					this.RefreshSnapshots();
				}
				return this.m_Snapshots.Count;
			}
		}

		// Token: 0x17002A0E RID: 10766
		public SPDatabaseSnapshot this[int index]
		{
			get
			{
				if (this.m_Snapshots == null)
				{
					this.RefreshSnapshots();
				}
				return this.m_Snapshots[index];
			}
		}

		// Token: 0x17002A0F RID: 10767
		public SPDatabaseSnapshot this[string snapshotName]
		{
			get
			{
				for (int i = this.Count - 1; i >= 0; i--)
				{
					if (string.Equals(this[i].Name, snapshotName, StringComparison.OrdinalIgnoreCase))
					{
						return this[i];
					}
				}
				return null;
			}
		}

		// Token: 0x17002A10 RID: 10768
		// (get) Token: 0x06008C3B RID: 35899 RVA: 0x003D988E File Offset: 0x003D7A8E
		// (set) Token: 0x06008C3C RID: 35900 RVA: 0x003D9896 File Offset: 0x003D7A96
		public bool EnabledManagement
		{
			get
			{
				return this.m_EnabledManagement;
			}
			set
			{
				this.m_EnabledManagementInit = true;
				this.m_EnabledManagement = value;
				if (value)
				{
					SPDatabaseSnapshotJobDefinition.EnsureJobDefinition(this.Database.Farm.TimerService);
				}
			}
		}

		// Token: 0x17002A11 RID: 10769
		// (get) Token: 0x06008C3D RID: 35901 RVA: 0x003D98BE File Offset: 0x003D7ABE
		// (set) Token: 0x06008C3E RID: 35902 RVA: 0x003D98C6 File Offset: 0x003D7AC6
		public short SnapshotLimit
		{
			get
			{
				return this.m_SnapshotLimit;
			}
			set
			{
				if (value < 0 || value > 100)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_SnapshotLimit = value;
			}
		}

		// Token: 0x17002A12 RID: 10770
		// (get) Token: 0x06008C3F RID: 35903 RVA: 0x003D98E3 File Offset: 0x003D7AE3
		// (set) Token: 0x06008C40 RID: 35904 RVA: 0x003D98EB File Offset: 0x003D7AEB
		public short MaximumRetention
		{
			get
			{
				return this.m_MaximumRetention;
			}
			set
			{
				if (value < 0 || value > 500)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_MaximumRetention = value;
			}
		}

		// Token: 0x17002A13 RID: 10771
		// (get) Token: 0x06008C41 RID: 35905 RVA: 0x003D990B File Offset: 0x003D7B0B
		// (set) Token: 0x06008C42 RID: 35906 RVA: 0x003D9913 File Offset: 0x003D7B13
		public short CreationInterval
		{
			get
			{
				return this.m_CreationInterval;
			}
			set
			{
				if (value < 0 || value > 168)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_CreationInterval = value;
			}
		}

		// Token: 0x06008C43 RID: 35907 RVA: 0x003D9933 File Offset: 0x003D7B33
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this.m_Snapshots == null)
			{
				this.RefreshSnapshots();
			}
			return this.m_Snapshots.GetEnumerator();
		}

		// Token: 0x06008C44 RID: 35908 RVA: 0x003D9953 File Offset: 0x003D7B53
		public IEnumerator<SPDatabaseSnapshot> GetEnumerator()
		{
			if (this.m_Snapshots == null)
			{
				this.RefreshSnapshots();
			}
			return this.m_Snapshots.GetEnumerator();
		}

		// Token: 0x06008C45 RID: 35909 RVA: 0x003D9973 File Offset: 0x003D7B73
		public void RefreshSnapshots()
		{
			this.m_Snapshots = this.m_snapShotter.GetSnapshots(this.Database);
		}

		// Token: 0x06008C46 RID: 35910 RVA: 0x003D998C File Offset: 0x003D7B8C
		public void DeleteSnapshots()
		{
			this.RefreshSnapshots();
			foreach (SPDatabaseSnapshot spdatabaseSnapshot in this.m_Snapshots)
			{
				spdatabaseSnapshot.Delete();
			}
			this.m_Snapshots.Clear();
		}

		// Token: 0x06008C47 RID: 35911 RVA: 0x003D99F0 File Offset: 0x003D7BF0
		public SPDatabaseSnapshot CreateSnapshot()
		{
			string text = this.m_snapShotter.CreateSnapshot(this.Database);
			this.RefreshSnapshots();
			SPDatabaseSnapshotJobDefinition.EnsureJobDefinition(this.Database.Farm.TimerService);
			if (!this.m_EnabledManagementInit)
			{
				this.EnabledManagement = true;
				this.UpdateParent();
			}
			return this[text];
		}

		// Token: 0x04004E73 RID: 20083
		internal const short MaxSnapshotLimit = 100;

		// Token: 0x04004E74 RID: 20084
		internal const short MaxSnapshotCreationInterval = 168;

		// Token: 0x04004E75 RID: 20085
		internal const short MaxMaximumRetention = 500;

		// Token: 0x04004E76 RID: 20086
		internal const int SnapshotPathMaxLength = 259;

		// Token: 0x04004E77 RID: 20087
		[Persisted]
		private string m_Path;

		// Token: 0x04004E78 RID: 20088
		[Persisted]
		private bool m_EnabledManagement;

		// Token: 0x04004E79 RID: 20089
		[Persisted]
		private bool m_EnabledManagementInit;

		// Token: 0x04004E7A RID: 20090
		[Persisted]
		private short m_SnapshotLimit = 5;

		// Token: 0x04004E7B RID: 20091
		[Persisted]
		private short m_MaximumRetention = 12;

		// Token: 0x04004E7C RID: 20092
		[Persisted]
		private short m_CreationInterval;

		// Token: 0x04004E7D RID: 20093
		private List<SPDatabaseSnapshot> m_Snapshots;

		// Token: 0x04004E7E RID: 20094
		private SPDatabaseSnapshotter m_snapShotter;
	}
}
