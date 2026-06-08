using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPBackupRestoreConsoleObjectCollection
{
	private Dictionary<Guid, SPBackupRestoreConsoleObject> m_Collection;

	internal SPBackupRestoreConsoleObject this[Guid key]
	{
		get
		{
			if (Contains(key))
			{
				return m_Collection[key];
			}
			return null;
		}
	}

	internal SPBackupRestoreConsoleObjectCollection()
	{
		m_Collection = new Dictionary<Guid, SPBackupRestoreConsoleObject>();
	}

	internal Guid Add(SPBackupRestoreConsoleObject consoleObject)
	{
		m_Collection.Add(consoleObject.Id, consoleObject);
		return consoleObject.Id;
	}

	internal bool Contains(Guid key)
	{
		return m_Collection.ContainsKey(key);
	}

	internal void Remove(Guid key)
	{
		m_Collection.Remove(key);
	}

	internal void Clean(DateTime oldest)
	{
		IDictionaryEnumerator dictionaryEnumerator = m_Collection.GetEnumerator();
		while (dictionaryEnumerator.MoveNext())
		{
			SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = this[(Guid)dictionaryEnumerator.Key];
			if (sPBackupRestoreConsoleObject.LastAccessed < oldest)
			{
				Remove((Guid)dictionaryEnumerator.Key);
			}
		}
	}
}
