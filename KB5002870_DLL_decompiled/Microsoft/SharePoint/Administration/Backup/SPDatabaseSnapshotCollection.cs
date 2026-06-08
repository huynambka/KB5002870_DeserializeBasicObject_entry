using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseSnapshotCollection : SPAutoSerializingObject, IEnumerable<SPDatabaseSnapshot>, IEnumerable
{
	internal const short MaxSnapshotLimit = 100;

	internal const short MaxSnapshotCreationInterval = 168;

	internal const short MaxMaximumRetention = 500;

	internal const int SnapshotPathMaxLength = 259;

	[Persisted]
	private string m_Path;

	[Persisted]
	private bool m_EnabledManagement;

	[Persisted]
	private bool m_EnabledManagementInit;

	[Persisted]
	private short m_SnapshotLimit = 5;

	[Persisted]
	private short m_MaximumRetention = 12;

	[Persisted]
	private short m_CreationInterval;

	private List<SPDatabaseSnapshot> m_Snapshots;

	private SPDatabaseSnapshotter m_snapShotter;

	public string Path
	{
		get
		{
			return m_Path;
		}
		set
		{
			m_Path = value;
		}
	}

	public bool IsSnapshotSupported => m_snapShotter.IsSnapshotSupported(Database);

	internal SPDatabase Database => (SPDatabase)m_ContainingObject;

	public int Count
	{
		get
		{
			if (m_Snapshots == null)
			{
				RefreshSnapshots();
			}
			return m_Snapshots.Count;
		}
	}

	public SPDatabaseSnapshot this[int index]
	{
		get
		{
			if (m_Snapshots == null)
			{
				RefreshSnapshots();
			}
			return m_Snapshots[index];
		}
	}

	public SPDatabaseSnapshot this[string snapshotName]
	{
		get
		{
			for (int num = Count - 1; num >= 0; num--)
			{
				if (string.Equals(this[num].Name, snapshotName, StringComparison.OrdinalIgnoreCase))
				{
					return this[num];
				}
			}
			return null;
		}
	}

	public bool EnabledManagement
	{
		get
		{
			return m_EnabledManagement;
		}
		set
		{
			m_EnabledManagementInit = true;
			m_EnabledManagement = value;
			if (value)
			{
				SPDatabaseSnapshotJobDefinition.EnsureJobDefinition(Database.Farm.TimerService);
			}
		}
	}

	public short SnapshotLimit
	{
		get
		{
			return m_SnapshotLimit;
		}
		set
		{
			if (value < 0 || value > 100)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_SnapshotLimit = value;
		}
	}

	public short MaximumRetention
	{
		get
		{
			return m_MaximumRetention;
		}
		set
		{
			if (value < 0 || value > 500)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_MaximumRetention = value;
		}
	}

	public short CreationInterval
	{
		get
		{
			return m_CreationInterval;
		}
		set
		{
			if (value < 0 || value > 168)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_CreationInterval = value;
		}
	}

	public SPDatabaseSnapshotCollection()
	{
		m_snapShotter = new SPSqlDatabaseSnapshotter();
	}

	internal SPDatabaseSnapshotCollection(SPDatabase database)
	{
		m_ContainingObject = database;
		m_snapShotter = new SPSqlDatabaseSnapshotter();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		if (m_Snapshots == null)
		{
			RefreshSnapshots();
		}
		return m_Snapshots.GetEnumerator();
	}

	public IEnumerator<SPDatabaseSnapshot> GetEnumerator()
	{
		if (m_Snapshots == null)
		{
			RefreshSnapshots();
		}
		return m_Snapshots.GetEnumerator();
	}

	public void RefreshSnapshots()
	{
		m_Snapshots = m_snapShotter.GetSnapshots(Database);
	}

	public void DeleteSnapshots()
	{
		RefreshSnapshots();
		foreach (SPDatabaseSnapshot snapshot in m_Snapshots)
		{
			snapshot.Delete();
		}
		m_Snapshots.Clear();
	}

	public SPDatabaseSnapshot CreateSnapshot()
	{
		string snapshotName = m_snapShotter.CreateSnapshot(Database);
		RefreshSnapshots();
		SPDatabaseSnapshotJobDefinition.EnsureJobDefinition(Database.Farm.TimerService);
		if (!m_EnabledManagementInit)
		{
			EnabledManagement = true;
			UpdateParent();
		}
		return this[snapshotName];
	}
}
