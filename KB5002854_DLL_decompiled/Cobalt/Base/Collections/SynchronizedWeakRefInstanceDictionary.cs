using System;
using System.Threading;

namespace Cobalt.Base.Collections;

public class SynchronizedWeakRefInstanceDictionary<TKey, TType> where TType : class
{
	private readonly ReaderWriterLockSlim _lock;

	private readonly WeakRefInstanceDictionary<TKey, TType> _dictionary;

	public SynchronizedWeakRefInstanceDictionary()
	{
		_lock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
		_dictionary = new WeakRefInstanceDictionary<TKey, TType>();
	}

	public bool TryGetInstance(TKey key, out TType instance)
	{
		try
		{
			_lock.EnterReadLock();
			return _dictionary.TryGetInstance(key, out instance);
		}
		finally
		{
			_lock.ExitReadLock();
		}
	}

	public TType GetInstance(TKey key, Func<TType> createInstance)
	{
		if (TryGetInstance(key, out var instance))
		{
			return instance;
		}
		try
		{
			_lock.EnterWriteLock();
			if (_dictionary.TryGetInstance(key, out instance))
			{
				return instance;
			}
			instance = createInstance();
			_dictionary.Add(key, instance);
			return instance;
		}
		finally
		{
			_lock.ExitWriteLock();
		}
	}

	public void Add(TKey key, TType instance)
	{
		try
		{
			_lock.EnterWriteLock();
			_dictionary.Add(key, instance);
		}
		finally
		{
			_lock.ExitWriteLock();
		}
	}
}
