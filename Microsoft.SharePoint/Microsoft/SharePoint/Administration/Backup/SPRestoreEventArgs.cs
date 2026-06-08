using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CC8 RID: 3272
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRestoreEventArgs : EventArgs
	{
		// Token: 0x06008CA7 RID: 36007 RVA: 0x003DC86B File Offset: 0x003DAA6B
		internal SPRestoreEventArgs(SPRestoreType type, SPBackupRestoreSettings settings)
		{
			this.m_RestoreType = type;
			this.m_Settings = settings;
			this.m_RestoreObjects = new List<SPBackupRestoreObject>();
			this.m_SiteUrl = string.Empty;
		}

		// Token: 0x17002A2A RID: 10794
		// (get) Token: 0x06008CA8 RID: 36008 RVA: 0x003DC897 File Offset: 0x003DAA97
		public SPRestoreType RestoreType
		{
			get
			{
				return this.m_RestoreType;
			}
		}

		// Token: 0x17002A2B RID: 10795
		// (get) Token: 0x06008CA9 RID: 36009 RVA: 0x003DC89F File Offset: 0x003DAA9F
		// (set) Token: 0x06008CAA RID: 36010 RVA: 0x003DC8A7 File Offset: 0x003DAAA7
		public string SiteCollectionUrl
		{
			get
			{
				return this.m_SiteUrl;
			}
			internal set
			{
				this.m_SiteUrl = value;
			}
		}

		// Token: 0x17002A2C RID: 10796
		// (get) Token: 0x06008CAB RID: 36011 RVA: 0x003DC8B0 File Offset: 0x003DAAB0
		public ReadOnlyCollection<SPBackupRestoreObject> RestoredObjects
		{
			get
			{
				return new ReadOnlyCollection<SPBackupRestoreObject>(this.m_RestoreObjects);
			}
		}

		// Token: 0x17002A2D RID: 10797
		// (get) Token: 0x06008CAC RID: 36012 RVA: 0x003DC8CA File Offset: 0x003DAACA
		public SPBackupRestoreSettings Settings
		{
			get
			{
				return this.m_Settings;
			}
		}

		// Token: 0x06008CAD RID: 36013 RVA: 0x003DC8D4 File Offset: 0x003DAAD4
		internal void AddItems(IDictionary list)
		{
			IDictionaryEnumerator enumerator = list.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
				if (spbackupRestoreObject.IBackupRestore != null && spbackupRestoreObject.CanRestoreIgnoreFailure)
				{
					this.m_RestoreObjects.Add(spbackupRestoreObject);
				}
			}
		}

		// Token: 0x04004EA1 RID: 20129
		private SPBackupRestoreSettings m_Settings;

		// Token: 0x04004EA2 RID: 20130
		private SPRestoreType m_RestoreType;

		// Token: 0x04004EA3 RID: 20131
		private List<SPBackupRestoreObject> m_RestoreObjects;

		// Token: 0x04004EA4 RID: 20132
		private string m_SiteUrl;
	}
}
