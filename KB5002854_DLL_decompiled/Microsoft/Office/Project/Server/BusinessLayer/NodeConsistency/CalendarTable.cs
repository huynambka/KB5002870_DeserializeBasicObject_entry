using System;
using System.Collections;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class CalendarTable : IEnumerable
{
	private class TableEnumerator : IEnumerator
	{
		private CalendarTable _outer;

		private IEnumerator _enum;

		public object Current => (ICalendarNodeConsistency)((DictionaryEntry)_enum.Current).Value;

		public void Reset()
		{
			_enum.Reset();
		}

		public bool MoveNext()
		{
			return _enum.MoveNext();
		}

		public TableEnumerator(CalendarTable outer)
		{
			_outer = outer;
			_enum = _outer._data.GetEnumerator();
		}
	}

	private Hashtable _data;

	public int Count => _data.Count;

	public ICalendarNodeConsistency this[Guid guid] => _data[guid] as ICalendarNodeConsistency;

	public CalendarTable()
	{
		_data = new Hashtable();
	}

	public void Insert(Calendar calendar)
	{
		if (!_data.ContainsKey(calendar.guid))
		{
			calendar.IsDirty = false;
			_data[calendar.guid] = calendar;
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
