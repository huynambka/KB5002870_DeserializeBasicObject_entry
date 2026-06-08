using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupRestoreObjectCollection : IEnumerable
{
	private ArrayList m_List;

	public int Count => m_List.Count;

	public SPBackupRestoreObject this[int index] => (SPBackupRestoreObject)m_List[index];

	public SPBackupRestoreObjectCollection()
	{
		m_List = new ArrayList();
	}

	public void Add(SPBackupRestoreObject component)
	{
		m_List.Add(component);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator GetEnumerator()
	{
		return m_List.GetEnumerator();
	}

	internal void Remove(int index)
	{
		m_List.RemoveAt(index);
	}

	internal void Remove(SPBackupRestoreObject node)
	{
		m_List.Remove(node);
	}

	internal void AddFirst(SPBackupRestoreObject node)
	{
		m_List.Insert(0, node);
	}

	internal void Clear()
	{
		m_List.Clear();
	}
}
