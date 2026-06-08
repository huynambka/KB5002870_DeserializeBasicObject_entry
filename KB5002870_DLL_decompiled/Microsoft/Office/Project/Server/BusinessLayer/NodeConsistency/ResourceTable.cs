using System;
using System.Collections;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class ResourceTable : IEnumerable
{
	private class TableEnumerator : IEnumerator
	{
		private ResourceTable _outer;

		private IEnumerator _enum;

		public object Current => (IResourceNodeConsistency)((DictionaryEntry)_enum.Current).Value;

		public void Reset()
		{
			_enum.Reset();
		}

		public bool MoveNext()
		{
			return _enum.MoveNext();
		}

		public TableEnumerator(ResourceTable outer)
		{
			_outer = outer;
			_enum = _outer._data.GetEnumerator();
		}
	}

	private Hashtable _data;

	public int Count => _data.Count;

	public IResourceNodeConsistency this[Guid guid] => _data[guid] as IResourceNodeConsistency;

	public ResourceTable()
	{
		_data = new Hashtable();
	}

	public void Insert(Resource resource)
	{
		if (!_data.ContainsKey(resource.guid))
		{
			resource.IsDirty = false;
			_data[resource.guid] = resource;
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
