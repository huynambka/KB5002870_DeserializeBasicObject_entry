using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingRoleExternalMemberCollection : ICollection<DataModelingRoleExternalMember>, IEnumerable<DataModelingRoleExternalMember>, IEnumerable, IDisposable
{
	private Dictionary<string, DataModelingRoleExternalMember> _idMemberDict;

	private DataModelingRole _parentRole;

	public int Count => _idMemberDict.Count;

	public bool IsReadOnly => true;

	protected DataModelingRoleExternalMemberCollection(DataModelingSandbox inputSandbox, DataModelingRole parentRole)
	{
		_idMemberDict = new Dictionary<string, DataModelingRoleExternalMember>();
		_parentRole = parentRole;
	}

	internal bool Remove(string name)
	{
		if (ContainsName(name))
		{
			_idMemberDict.Remove(name);
			return true;
		}
		return false;
	}

	internal bool ContainsName(string name)
	{
		return _idMemberDict.ContainsKey(name);
	}

	public IEnumerator<DataModelingRoleExternalMember> GetEnumerator()
	{
		return _idMemberDict.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _idMemberDict.GetEnumerator();
	}

	public void Dispose()
	{
		Clear();
	}

	public void Add(DataModelingRoleExternalMember item)
	{
		_idMemberDict.Add(item.Name, item);
	}

	public void Clear()
	{
		_idMemberDict.Clear();
	}

	public bool Contains(DataModelingRoleExternalMember item)
	{
		return _idMemberDict.ContainsKey(item.Name);
	}

	public void CopyTo(DataModelingRoleExternalMember[] array, int arrayIndex)
	{
		_idMemberDict.Values.CopyTo(array, arrayIndex);
	}

	public bool Remove(DataModelingRoleExternalMember item)
	{
		return Remove(item.Name);
	}
}
