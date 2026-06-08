using System;
using System.Collections;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class TaskTable : IEnumerable
{
	private class TableEnumerator : IEnumerator
	{
		private TaskTable _outer;

		private IEnumerator _enum;

		public object Current => (ITaskNodeConsistency)((DictionaryEntry)_enum.Current).Value;

		public void Reset()
		{
			_enum.Reset();
		}

		public bool MoveNext()
		{
			return _enum.MoveNext();
		}

		public TableEnumerator(TaskTable outer)
		{
			_outer = outer;
			_enum = _outer._data.GetEnumerator();
		}
	}

	private Hashtable _data;

	public int Count => _data.Count;

	public ITaskNodeConsistency this[Guid guid] => _data[guid] as ITaskNodeConsistency;

	public TaskTable()
	{
		_data = new Hashtable();
	}

	public void Insert(Task task)
	{
		if (!_data.ContainsKey(task.guid))
		{
			task.IsDirty = false;
			_data[task.guid] = task;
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
