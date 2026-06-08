using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CA8 RID: 3240
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBackupRestoreHistoryList
	{
		// Token: 0x06008AF9 RID: 35577 RVA: 0x003D5B08 File Offset: 0x003D3D08
		internal SPBackupRestoreHistoryList()
		{
			this.m_List = new List<SPBackupRestoreHistoryObject>();
		}

		// Token: 0x1700298C RID: 10636
		// (get) Token: 0x06008AFA RID: 35578 RVA: 0x003D5B1B File Offset: 0x003D3D1B
		public int Count
		{
			get
			{
				return this.m_List.Count;
			}
		}

		// Token: 0x06008AFB RID: 35579 RVA: 0x003D5B28 File Offset: 0x003D3D28
		internal void Clear()
		{
			this.m_List.Clear();
		}

		// Token: 0x06008AFC RID: 35580 RVA: 0x003D5B35 File Offset: 0x003D3D35
		internal void Add(SPBackupRestoreHistoryObject treeNode)
		{
			this.m_List.Add(treeNode);
		}

		// Token: 0x06008AFD RID: 35581 RVA: 0x003D5B43 File Offset: 0x003D3D43
		internal void Insert(int index, SPBackupRestoreHistoryObject treeNode)
		{
			this.m_List.Insert(index, treeNode);
		}

		// Token: 0x1700298D RID: 10637
		public SPBackupRestoreHistoryObject this[int index]
		{
			get
			{
				return this.m_List[index];
			}
		}

		// Token: 0x04004E0A RID: 19978
		private List<SPBackupRestoreHistoryObject> m_List;
	}
}
