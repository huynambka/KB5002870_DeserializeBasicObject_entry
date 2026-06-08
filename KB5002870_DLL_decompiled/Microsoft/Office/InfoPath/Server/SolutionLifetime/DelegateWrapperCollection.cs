using System;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DelegateWrapperCollection
{
	private class DelegateCounter
	{
		public Delegate _delegate;

		public uint _counter;

		public DelegateCounter(Delegate value)
		{
			_delegate = value;
			_counter = 1u;
		}
	}

	private Dictionary<object, DelegateCounter> _hashtable;

	public int Count => _hashtable.Count;

	public object this[object key] => _hashtable[key]._delegate;

	public DelegateWrapperCollection()
	{
		_hashtable = new Dictionary<object, DelegateCounter>();
	}

	public void Add(object key, Delegate value)
	{
		if (_hashtable.TryGetValue(key, out var value2))
		{
			value2._counter++;
		}
		else
		{
			_hashtable.Add(key, new DelegateCounter(value));
		}
	}

	public void Remove(object key)
	{
		if (_hashtable.TryGetValue(key, out var value))
		{
			value._counter--;
			if (value._counter == 0)
			{
				_hashtable.Remove(key);
			}
		}
	}
}
