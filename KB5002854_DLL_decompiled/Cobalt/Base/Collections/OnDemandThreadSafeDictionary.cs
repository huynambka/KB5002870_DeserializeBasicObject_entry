using System;
using System.Collections.Generic;
using System.Threading;

namespace Cobalt.Base.Collections;

public class OnDemandThreadSafeDictionary<TLookup, TObject>
{
	private readonly Func<TLookup, TObject> _createNew;

	private readonly ReaderWriterLockSlim _lock;

	private readonly Dictionary<TLookup, TObject> _dictionary;

	public OnDemandThreadSafeDictionary(Func<TLookup, TObject> createNew)
	{
		_createNew = createNew;
		_lock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
		_dictionary = new Dictionary<TLookup, TObject>();
	}

	public TObject Get(TLookup lookup)
	{
		try
		{
			_lock.EnterReadLock();
			if (_dictionary.TryGetValue(lookup, out var value))
			{
				return value;
			}
		}
		finally
		{
			_lock.ExitReadLock();
		}
		try
		{
			_lock.EnterWriteLock();
			if (_dictionary.TryGetValue(lookup, out var value2))
			{
				return value2;
			}
			value2 = _createNew(lookup);
			_dictionary.Add(lookup, value2);
			return value2;
		}
		finally
		{
			_lock.ExitWriteLock();
		}
	}
}
