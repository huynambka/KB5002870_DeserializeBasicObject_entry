using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace Microsoft.Office.Project.Server.Library;

public class ViewFieldList : IEnumerable<ViewField>, IEnumerable
{
	private OrderedDictionary Fields { get; set; }

	public int Count => Fields.Count;

	public ViewField this[Guid uid] => (ViewField)Fields[uid];

	public ViewField this[int index] => (ViewField)Fields[index];

	public ViewFieldList()
	{
		Fields = new OrderedDictionary();
	}

	public ViewFieldList(IEnumerable<ViewField> fields)
		: this()
	{
		foreach (ViewField field in fields)
		{
			Fields.Add(field.Uid, field);
		}
	}

	public void Add(ViewField field)
	{
		Fields.Add(field.Uid, field);
	}

	public void Insert(int index, ViewField field)
	{
		Fields.Insert(index, field.Uid, field);
	}

	public void Remove(ViewField field)
	{
		Fields.Remove(field.Uid);
	}

	public IEnumerator<ViewField> GetEnumerator()
	{
		foreach (ViewField value in Fields.Values)
		{
			yield return value;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public ViewFieldList Clone()
	{
		return new ViewFieldList(Fields.Values.Cast<ViewField>());
	}
}
