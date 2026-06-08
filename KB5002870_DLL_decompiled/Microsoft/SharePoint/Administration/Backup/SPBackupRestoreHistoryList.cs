using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupRestoreHistoryList
{
	private List<SPBackupRestoreHistoryObject> m_List;

	public int Count => m_List.Count;

	public SPBackupRestoreHistoryObject this[int index] => m_List[index];

	internal SPBackupRestoreHistoryList()
	{
		m_List = new List<SPBackupRestoreHistoryObject>();
	}

	internal void Clear()
	{
		m_List.Clear();
	}

	internal void Add(SPBackupRestoreHistoryObject treeNode)
	{
		m_List.Add(treeNode);
	}

	internal void Insert(int index, SPBackupRestoreHistoryObject treeNode)
	{
		m_List.Insert(index, treeNode);
	}
}
