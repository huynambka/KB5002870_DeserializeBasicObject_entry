using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CA3 RID: 3235
	internal class SPBackupRestoreConsoleObjectCollection
	{
		// Token: 0x06008AD2 RID: 35538 RVA: 0x003D51F4 File Offset: 0x003D33F4
		internal SPBackupRestoreConsoleObjectCollection()
		{
			this.m_Collection = new Dictionary<Guid, SPBackupRestoreConsoleObject>();
		}

		// Token: 0x06008AD3 RID: 35539 RVA: 0x003D5207 File Offset: 0x003D3407
		internal Guid Add(SPBackupRestoreConsoleObject consoleObject)
		{
			this.m_Collection.Add(consoleObject.Id, consoleObject);
			return consoleObject.Id;
		}

		// Token: 0x1700297E RID: 10622
		internal SPBackupRestoreConsoleObject this[Guid key]
		{
			get
			{
				if (this.Contains(key))
				{
					return this.m_Collection[key];
				}
				return null;
			}
		}

		// Token: 0x06008AD5 RID: 35541 RVA: 0x003D523A File Offset: 0x003D343A
		internal bool Contains(Guid key)
		{
			return this.m_Collection.ContainsKey(key);
		}

		// Token: 0x06008AD6 RID: 35542 RVA: 0x003D5248 File Offset: 0x003D3448
		internal void Remove(Guid key)
		{
			this.m_Collection.Remove(key);
		}

		// Token: 0x06008AD7 RID: 35543 RVA: 0x003D5258 File Offset: 0x003D3458
		internal void Clean(DateTime oldest)
		{
			IDictionaryEnumerator dictionaryEnumerator = this.m_Collection.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = this[(Guid)dictionaryEnumerator.Key];
				if (spbackupRestoreConsoleObject.LastAccessed < oldest)
				{
					this.Remove((Guid)dictionaryEnumerator.Key);
				}
			}
		}

		// Token: 0x04004E00 RID: 19968
		private Dictionary<Guid, SPBackupRestoreConsoleObject> m_Collection;
	}
}
