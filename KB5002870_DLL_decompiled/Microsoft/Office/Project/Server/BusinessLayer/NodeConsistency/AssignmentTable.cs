using System;
using System.Collections;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class AssignmentTable : IEnumerable
{
	private class TableEnumerator : IEnumerator
	{
		private AssignmentTable _outer;

		private IEnumerator _enum;

		public object Current => (IAssignmentNodeConsistency)((DictionaryEntry)_enum.Current).Value;

		public void Reset()
		{
			_enum.Reset();
		}

		public bool MoveNext()
		{
			return _enum.MoveNext();
		}

		public TableEnumerator(AssignmentTable outer)
		{
			_outer = outer;
			_enum = _outer._data.GetEnumerator();
		}
	}

	private Hashtable _data;

	public Hashtable Data => _data;

	public int Count => _data.Count;

	public IAssignmentNodeConsistency this[Guid guid] => _data[guid] as IAssignmentNodeConsistency;

	public AssignmentTable()
	{
		_data = new Hashtable();
	}

	public void Insert(Assignment assignment)
	{
		if (!_data.ContainsKey(assignment.guid))
		{
			assignment.IsDirty = false;
			_data[assignment.guid] = assignment;
		}
	}

	public void Delete(Guid guid)
	{
		if (_data.ContainsKey(guid))
		{
			_data.Remove(guid);
		}
	}

	public bool Contains(Guid guid)
	{
		return _data.ContainsKey(guid);
	}

	public IEnumerator GetEnumerator()
	{
		return new TableEnumerator(this);
	}
}
