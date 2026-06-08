using System;
using System.Collections;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class ScheduleContextHelper
{
	private class ContextEnumerator : IEnumerator
	{
		private ScheduleContextHelper _outer;

		private IEnumerator _enum;

		public object Current
		{
			get
			{
				Guid guid = (Guid)((DictionaryEntry)_enum.Current).Value;
				return new RelationshipData(guid, (RelationshipType)_outer._relationship[guid]);
			}
		}

		public void Reset()
		{
			_enum.Reset();
		}

		public bool MoveNext()
		{
			return _enum.MoveNext();
		}

		public ContextEnumerator(ScheduleContextHelper outer)
		{
			_outer = outer;
			_enum = _outer._context.GetEnumerator();
		}
	}

	private SortedList _context;

	private Hashtable _relationship;

	public ScheduleContextHelper()
	{
		_context = new SortedList();
		_relationship = new Hashtable();
	}

	public void Add(Guid item, RelationshipType relationship)
	{
		_context[item] = item;
		_relationship[item] = relationship;
	}

	public bool Contains(Guid item)
	{
		return _context.Contains(item);
	}

	public IEnumerator GetEnumerator()
	{
		return new ContextEnumerator(this);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(_context.Count);
		stringBuilder.Append("Context:");
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append("List:");
		stringBuilder.Append(Environment.NewLine);
		for (int i = 0; i < _context.Count; i++)
		{
			stringBuilder.Append(((Guid)_context.GetByIndex(i)).ToString(string.Empty, CultureInfo.InvariantCulture));
			stringBuilder.Append("  ");
			stringBuilder.Append(_relationship[(Guid)_context.GetByIndex(i)].ToString());
			stringBuilder.Append(Environment.NewLine);
		}
		return stringBuilder.ToString();
	}
}
