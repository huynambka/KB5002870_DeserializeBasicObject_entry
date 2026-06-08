using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingRoleMemberCollection : ICollection<DataModelingRoleMember>, IEnumerable<DataModelingRoleMember>, IEnumerable, IDisposable
{
	private Dictionary<string, DataModelingRoleMember> _idMemberDict;

	public int Count => _idMemberDict.Count;

	public bool IsReadOnly => true;

	internal DataModelingRoleMemberCollection(DataModelingSandbox inputSandbox, DataModelingRole parentRole)
	{
		_idMemberDict = new Dictionary<string, DataModelingRoleMember>();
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

	public IEnumerator<DataModelingRoleMember> GetEnumerator()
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

	public void Add(DataModelingRoleMember item)
	{
		_idMemberDict.Add(item.Name, item);
	}

	public void Clear()
	{
		_idMemberDict.Clear();
	}

	public bool Contains(DataModelingRoleMember item)
	{
		return _idMemberDict.ContainsKey(item.Name);
	}

	public void CopyTo(DataModelingRoleMember[] array, int arrayIndex)
	{
		_idMemberDict.Values.CopyTo(array, arrayIndex);
	}

	public bool Remove(DataModelingRoleMember item)
	{
		return Remove(item.Name);
	}
}
