using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CB6 RID: 3254
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBackupRestoreAppNameGroup
	{
		// Token: 0x06008BDE RID: 35806 RVA: 0x003D8A58 File Offset: 0x003D6C58
		internal void Add(string appPool, SPBackupRestoreObject node)
		{
			if (string.IsNullOrEmpty(appPool))
			{
				this.m_NullAppPoolList.Add(node);
				return;
			}
			ArrayList arrayList = new ArrayList();
			if (!this.m_Dict.TryGetValue(appPool, out arrayList))
			{
				arrayList = new ArrayList();
				this.m_Dict.Add(appPool, arrayList);
			}
			arrayList.Add(node);
		}

		// Token: 0x06008BDF RID: 35807 RVA: 0x003D8AAC File Offset: 0x003D6CAC
		public string[] GetAppPools()
		{
			string[] array = new string[this.m_Dict.Keys.Count];
			int num = 0;
			foreach (string text in this.m_Dict.Keys)
			{
				array[num] = text;
				num++;
			}
			return array;
		}

		// Token: 0x06008BE0 RID: 35808 RVA: 0x003D8B20 File Offset: 0x003D6D20
		public SPBackupRestoreObject[] getRestoreObjectsByAppPool(string appPool)
		{
			return (SPBackupRestoreObject[])this.m_Dict[appPool].ToArray(typeof(SPBackupRestoreObject));
		}

		// Token: 0x06008BE1 RID: 35809 RVA: 0x003D8B42 File Offset: 0x003D6D42
		public SPBackupRestoreObject[] getNullAppPoolList()
		{
			return (SPBackupRestoreObject[])this.m_NullAppPoolList.ToArray(typeof(SPBackupRestoreObject));
		}

		// Token: 0x04004E55 RID: 20053
		private Dictionary<string, ArrayList> m_Dict = new Dictionary<string, ArrayList>();

		// Token: 0x04004E56 RID: 20054
		private ArrayList m_NullAppPoolList = new ArrayList();
	}
}
