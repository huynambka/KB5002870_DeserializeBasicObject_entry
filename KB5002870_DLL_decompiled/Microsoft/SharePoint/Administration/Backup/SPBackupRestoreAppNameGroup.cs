using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupRestoreAppNameGroup
{
	private Dictionary<string, ArrayList> m_Dict = new Dictionary<string, ArrayList>();

	private ArrayList m_NullAppPoolList = new ArrayList();

	internal void Add(string appPool, SPBackupRestoreObject node)
	{
		if (string.IsNullOrEmpty(appPool))
		{
			m_NullAppPoolList.Add(node);
			return;
		}
		ArrayList value = new ArrayList();
		if (!m_Dict.TryGetValue(appPool, out value))
		{
			value = new ArrayList();
			m_Dict.Add(appPool, value);
		}
		value.Add(node);
	}

	public string[] GetAppPools()
	{
		string[] array = new string[m_Dict.Keys.Count];
		int num = 0;
		foreach (string key in m_Dict.Keys)
		{
			array[num] = key;
			num++;
		}
		return array;
	}

	public SPBackupRestoreObject[] getRestoreObjectsByAppPool(string appPool)
	{
		return (SPBackupRestoreObject[])m_Dict[appPool].ToArray(typeof(SPBackupRestoreObject));
	}

	public SPBackupRestoreObject[] getNullAppPoolList()
	{
		return (SPBackupRestoreObject[])m_NullAppPoolList.ToArray(typeof(SPBackupRestoreObject));
	}
}
