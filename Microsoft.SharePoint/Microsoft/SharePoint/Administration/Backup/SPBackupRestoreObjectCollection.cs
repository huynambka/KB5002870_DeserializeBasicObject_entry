using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CB5 RID: 3253
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBackupRestoreObjectCollection : IEnumerable
	{
		// Token: 0x06008BD4 RID: 35796 RVA: 0x003D89B1 File Offset: 0x003D6BB1
		public SPBackupRestoreObjectCollection()
		{
			this.m_List = new ArrayList();
		}

		// Token: 0x170029E9 RID: 10729
		// (get) Token: 0x06008BD5 RID: 35797 RVA: 0x003D89C4 File Offset: 0x003D6BC4
		public int Count
		{
			get
			{
				return this.m_List.Count;
			}
		}

		// Token: 0x170029EA RID: 10730
		public SPBackupRestoreObject this[int index]
		{
			get
			{
				return (SPBackupRestoreObject)this.m_List[index];
			}
		}

		// Token: 0x06008BD7 RID: 35799 RVA: 0x003D89E4 File Offset: 0x003D6BE4
		public void Add(SPBackupRestoreObject component)
		{
			this.m_List.Add(component);
		}

		// Token: 0x06008BD8 RID: 35800 RVA: 0x003D89F3 File Offset: 0x003D6BF3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator GetEnumerator()
		{
			return this.m_List.GetEnumerator();
		}

		// Token: 0x06008BD9 RID: 35801 RVA: 0x003D8A00 File Offset: 0x003D6C00
		internal void Remove(int index)
		{
			this.m_List.RemoveAt(index);
		}

		// Token: 0x06008BDA RID: 35802 RVA: 0x003D8A0E File Offset: 0x003D6C0E
		internal void Remove(SPBackupRestoreObject node)
		{
			this.m_List.Remove(node);
		}

		// Token: 0x06008BDB RID: 35803 RVA: 0x003D8A1C File Offset: 0x003D6C1C
		internal void AddFirst(SPBackupRestoreObject node)
		{
			this.m_List.Insert(0, node);
		}

		// Token: 0x06008BDC RID: 35804 RVA: 0x003D8A2B File Offset: 0x003D6C2B
		internal void Clear()
		{
			this.m_List.Clear();
		}

		// Token: 0x04004E54 RID: 20052
		private ArrayList m_List;
	}
}
