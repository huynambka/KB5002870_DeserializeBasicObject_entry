using System;
using System.Collections;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class ProjectTable : IEnumerable
{
	private class TableEnumerator : IEnumerator
	{
		private ProjectTable _outer;

		private IEnumerator _enum;

		public object Current => (IProjectNodeConsistency)((DictionaryEntry)_enum.Current).Value;

		public void Reset()
		{
			_enum.Reset();
		}

		public bool MoveNext()
		{
			return _enum.MoveNext();
		}

		public TableEnumerator(ProjectTable outer)
		{
			_outer = outer;
			_enum = _outer._data.GetEnumerator();
		}
	}

	private Hashtable _data;

	public int Count => _data.Count;

	public IProjectNodeConsistency this[Guid guid] => _data[guid] as IProjectNodeConsistency;

	public ProjectTable()
	{
		_data = new Hashtable();
	}

	public void Insert(Project project)
	{
		if (!_data.ContainsKey(project.guid))
		{
			project.IsDirty = false;
			_data[project.guid] = project;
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
