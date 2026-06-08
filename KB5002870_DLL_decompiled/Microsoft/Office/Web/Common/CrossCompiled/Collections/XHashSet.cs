using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public class XHashSet<T> : AXHashSet<T>
{
	private readonly HashSet<T> _collection = new HashSet<T>();

	public override int Count
	{
		get
		{
			return _collection.Count;
		}
		protected set
		{
			throw new NotImplementedException();
		}
	}

	public override void Add(T val)
	{
		_collection.Add(val);
	}

	public override void Remove(T val)
	{
		_collection.Remove(val);
	}

	public override bool Contains(T val)
	{
		return _collection.Contains(val);
	}
}
