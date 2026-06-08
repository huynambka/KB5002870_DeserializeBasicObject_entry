using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingRoleCollection : IDataModelingObjectCollection<DataModelingRole>, ICollection<DataModelingRole>, IEnumerable<DataModelingRole>, IEnumerable, IDisposable
{
	private bool _disposed;

	private int _suspendedUpdateNestedCalls;

	private DataModelingSandbox _sandbox;

	protected Dictionary<string, DataModelingRole> roleList;

	public virtual DataModelingRole this[string id]
	{
		get
		{
			if (roleList.ContainsKey(id))
			{
				return roleList[id];
			}
			return null;
		}
	}

	public int Count => roleList.Count;

	public bool IsReadOnly => false;

	public DataModelingSandbox Sandbox => _sandbox;

	protected DataModelingRoleCollection(DataModelingSandbox sandbox)
	{
		_sandbox = sandbox;
		roleList = new Dictionary<string, DataModelingRole>(StringComparer.OrdinalIgnoreCase);
	}

	internal static DataModelingRoleCollection CreateInstance(DataModelingSandbox sandbox)
	{
		if (sandbox.IsTabularMetadata)
		{
			return new DataModelingRoleCollectionTabular(sandbox);
		}
		return new DataModelingRoleCollectionAmo(sandbox);
	}

	public abstract void Add(string id, string name, string description, IEnumerable<string> roleMembers, DataModelingRolePermission permission, Dictionary<string, string> tableDaxPairs);

	public abstract void WriteToServer();

	public abstract string GetNewID();

	public abstract string GetNewName(string roleNamePrefix);

	public abstract void Refresh();

	public void Add(DataModelingRole item)
	{
		roleList.Add(item.Id, item);
	}

	public bool Contains(DataModelingRole item)
	{
		return roleList.ContainsValue(item);
	}

	public bool ContainsRoleId(string id)
	{
		return this[id] != null;
	}

	public void Clear()
	{
		roleList.Clear();
	}

	public DataModelingRole GetRoleByName(string name)
	{
		DataModelingRole value = null;
		if (string.IsNullOrEmpty(name) || !roleList.TryGetValue(name, out value))
		{
			return null;
		}
		return value;
	}

	public virtual bool Remove(DataModelingRole item)
	{
		string id = item.Id;
		item.Delete();
		roleList.Remove(id);
		return true;
	}

	public void CopyTo(DataModelingRole[] array, int arrayIndex)
	{
		roleList.Values.CopyTo(array, arrayIndex);
	}

	public bool Contains(string name)
	{
		if (name != null)
		{
			return GetRoleByName(name) != null;
		}
		return false;
	}

	public bool TryGetObject(string name, out DataModelingRole dataModelingObject)
	{
		dataModelingObject = GetRoleByName(name);
		if (dataModelingObject != null)
		{
			return true;
		}
		return false;
	}

	public virtual bool Remove(string name)
	{
		if (TryGetObject(name, out var dataModelingObject))
		{
			return Remove(dataModelingObject);
		}
		return false;
	}

	public void SuspendUpdate()
	{
		_suspendedUpdateNestedCalls++;
	}

	public void ResumeUpdate()
	{
		_suspendedUpdateNestedCalls--;
	}

	public void ResumeUpdate(SandboxUpdateOptions updateOptions)
	{
	}

	public void UpdateNowOrLater()
	{
		WriteToServer();
	}

	public IEnumerator<DataModelingRole> GetEnumerator()
	{
		return roleList.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_sandbox = null;
			_disposed = true;
		}
	}
}
