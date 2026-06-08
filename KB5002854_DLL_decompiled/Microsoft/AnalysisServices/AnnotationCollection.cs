using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("660FA3D1-97B1-4c33-86AF-8F4381D4317E")]
public sealed class AnnotationCollection : IList, ICollection, IEnumerable
{
	private ArrayList items = new ArrayList();

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	bool IList.IsFixedSize => false;

	bool IList.IsReadOnly => false;

	object IList.this[int index]
	{
		get
		{
			return items[index];
		}
		set
		{
			throw new InvalidOperationException(SR.Collections_CannotSetItems(typeof(AnnotationCollection).Name));
		}
	}

	public int Count => items.Count;

	public Annotation this[int index] => (Annotation)items[index];

	public Annotation this[string name]
	{
		get
		{
			int num = IndexOf(name);
			if (num == -1)
			{
				throw Utils.CreateItemNotFoundException(name, "Name", typeof(Annotation).Name);
			}
			return (Annotation)items[num];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return items.GetEnumerator();
	}

	int IList.Add(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_CannotAddANullItem);
		}
		if (!(value is Annotation item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		return Add(item);
	}

	bool IList.Contains(object value)
	{
		if (value is Annotation item)
		{
			return Contains(item);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (value is Annotation item)
		{
			return IndexOf(item);
		}
		return -1;
	}

	void IList.Insert(int index, object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_CannotAddANullItem);
		}
		if (!(value is Annotation item))
		{
			throw new ArgumentException(SR.Collections_AddingObjectOfInvalidType(value.GetType().Name), "value");
		}
		Insert(index, item);
	}

	void IList.Remove(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value", SR.Collections_RemoveNullObject(typeof(AnnotationCollection).Name));
		}
		if (!(value is Annotation item))
		{
			throw new ArgumentException(SR.Collections_RemoveObjectOfInvalidType(typeof(AnnotationCollection).Name, value.GetType().Name));
		}
		Remove(item);
	}

	public Annotation Find(string name)
	{
		int num = IndexOf(name);
		if (num != -1)
		{
			return (Annotation)items[num];
		}
		return null;
	}

	public int Add(Annotation item)
	{
		int count = Count;
		Insert(count, item);
		return count;
	}

	public Annotation Add(string name, string value)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		Annotation annotation = new Annotation(name, value);
		Add(annotation);
		return annotation;
	}

	public void Insert(int index, Annotation item)
	{
		if (index < 0 || index > items.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		if (item.owningCollection == this)
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInCollectionException(item.Name, typeof(Annotation).Name, typeof(AnnotationCollection).Name));
		}
		if (item.owningCollection != null)
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInAnotherCollection(typeof(Annotation).Name, typeof(AnnotationCollection).Name));
		}
		if (item.Name == null)
		{
			throw new ArgumentException(SR.ValueIsRequired("Name"), "item");
		}
		if (Contains(item.Name))
		{
			throw new InvalidOperationException(SR.Collections_NameIsNotUnique(item.Name, typeof(Annotation).Name));
		}
		items.Insert(index, item);
		item.owningCollection = this;
	}

	public Annotation Insert(int index, string name, string value)
	{
		if (index < 0 || index > items.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		Annotation annotation = new Annotation(name, value);
		Insert(index, annotation);
		return annotation;
	}

	public void Remove(Annotation item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_RemoveNullObject(typeof(AnnotationCollection).Name));
		}
		int num = items.IndexOf(item);
		if (num == -1)
		{
			throw new ArgumentException(SR.Collections_RemoveInexistentObject(typeof(AnnotationCollection).Name), "item");
		}
		items.RemoveAt(num);
		item.owningCollection = null;
	}

	public void Remove(string name)
	{
		int num = IndexOf(name);
		if (num != -1)
		{
			RemoveAt(num);
		}
	}

	public void RemoveAt(int index)
	{
		((Annotation)items[index]).owningCollection = null;
		items.RemoveAt(index);
	}

	public void Clear()
	{
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			this[i].owningCollection = null;
		}
		items.Clear();
	}

	public bool Contains(Annotation item)
	{
		if (item != null)
		{
			return item.owningCollection == this;
		}
		return false;
	}

	public bool Contains(string name)
	{
		return IndexOf(name) != -1;
	}

	public int IndexOf(Annotation item)
	{
		if (item != null && item.owningCollection == this)
		{
			return items.IndexOf(item);
		}
		return -1;
	}

	public int IndexOf(string name)
	{
		name = Utils.Trim(name);
		if (name == null)
		{
			return -1;
		}
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			if (string.Compare(Utils.Trim(((Annotation)items[i]).Name), name, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public void CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	public void CopyTo(AnnotationCollection col)
	{
		if (col == null)
		{
			throw new ArgumentNullException("col");
		}
		if (col != this)
		{
			col.Clear();
			int i = 0;
			for (int count = items.Count; i < count; i++)
			{
				col.Insert(i, this[i].Clone());
			}
		}
	}

	public string GetText(string name)
	{
		return Find(name)?.TextValue;
	}

	public void SetText(string name, string text, bool removeIfNull)
	{
		if (removeIfNull && text == null)
		{
			Annotation annotation = Find(name);
			if (annotation != null)
			{
				Remove(name);
			}
		}
		else
		{
			SetText(name, text);
		}
	}

	public void SetText(string name, string text)
	{
		Annotation annotation = Find(name);
		if (annotation == null)
		{
			Add(name, text);
		}
		else
		{
			annotation.TextValue = text;
		}
	}

	public void SetText(string name, bool value)
	{
		SetText(name, XmlConvert.ToString(value));
	}

	public void SetText(string name, int value)
	{
		SetText(name, XmlConvert.ToString(value));
	}
}
