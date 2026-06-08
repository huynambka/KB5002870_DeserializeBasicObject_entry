using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public class XList<T> : AXList<T>
{
	private readonly List<T> _list;

	public override int Length => _list.Count;

	public override T this[int index]
	{
		get
		{
			if (index < 0 || index >= Length)
			{
				return default(T);
			}
			return _list[index];
		}
	}

	public XList(List<T> list = null)
	{
		_list = ((list == null) ? new List<T>() : new List<T>(list));
	}

	public override IXList<T> ShallowClone()
	{
		return new XList<T>(_list);
	}

	public override void Add(T item)
	{
		_list.Add(item);
	}

	public override void Insert(int index, T item)
	{
		if (IsInsertionIndexInvalid(index))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "ArgumentException: [index: {0}] [length: {1}] [item: {2}]", new object[3] { index, Length, item }));
		}
		_list.Insert(index, item);
	}

	public override void InsertRange(int index, IXList<T> list)
	{
		if (IsInsertionIndexInvalid(index))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "ArgumentException: [index: {0}] [length: {1}]", new object[2] { index, Length }));
		}
		checked
		{
			for (int num = list.Length - 1; num >= 0; num--)
			{
				_list.Insert(index, list.GetItemAt(num));
			}
		}
	}

	public override void DeleteAt(int index)
	{
		if (index < 0 || index >= Length)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "ArgumentException: [index: {0}] [length: {1}]", new object[2] { index, Length }));
		}
		_list.RemoveAt(index);
	}

	public override IXHashSet<T> ToHashSet()
	{
		IXHashSet<T> iXHashSet = new XHashSet<T>();
		FillHashSet(iXHashSet);
		return iXHashSet;
	}

	public override T[] ToArray()
	{
		return _list.ToArray();
	}

	public override void Reverse()
	{
		_list.Reverse();
	}

	public override void Clear()
	{
		_list.Clear();
	}

	public List<T> ToList()
	{
		return _list;
	}
}
