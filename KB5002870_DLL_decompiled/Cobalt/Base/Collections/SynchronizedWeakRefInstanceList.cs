using System;
using System.Collections.Generic;
using System.Threading;

namespace Cobalt.Base.Collections;

public class SynchronizedWeakRefInstanceList<TType> where TType : class
{
	private readonly ReaderWriterLockSlim _lock;

	private readonly WeakRefInstanceList<TType> _nosynclist;

	public int MaxCount
	{
		get
		{
			try
			{
				_lock.EnterReadLock();
				return _nosynclist.MaxCount;
			}
			finally
			{
				_lock.ExitReadLock();
			}
		}
	}

	public SynchronizedWeakRefInstanceList()
	{
		_lock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
		_nosynclist = new WeakRefInstanceList<TType>();
	}

	public void Add(TType obj)
	{
		try
		{
			_lock.EnterWriteLock();
			_nosynclist.Add(obj);
		}
		finally
		{
			_lock.ExitWriteLock();
		}
	}

	public void Remove(TType obj)
	{
		try
		{
			_lock.EnterWriteLock();
			_nosynclist.Remove(obj);
		}
		finally
		{
			_lock.ExitWriteLock();
		}
	}

	public IList<TType> GetInstances()
	{
		try
		{
			_lock.EnterReadLock();
			return _nosynclist.GetInstances();
		}
		finally
		{
			_lock.ExitReadLock();
		}
	}

	public bool Any(Predicate<TType> predicate)
	{
		try
		{
			_lock.EnterReadLock();
			return _nosynclist.Any(predicate);
		}
		finally
		{
			_lock.ExitReadLock();
		}
	}
}
