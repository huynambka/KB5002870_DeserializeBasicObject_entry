using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace AbsBlobStore;

public class DisposalEscrow : IDisposable
{
	private class RefCounter
	{
		private int _refCount = 1;

		public int Increment()
		{
			return Interlocked.Increment(ref _refCount);
		}

		public int Decrement()
		{
			return Interlocked.Decrement(ref _refCount);
		}
	}

	private string _owner;

	private readonly RefCounter _refCounter;

	private ConcurrentBag<IDisposable> _disposables;

	private ConcurrentBag<IDisposable> _lastDisposables;

	private readonly ConcurrentBag<DisposalEscrow> _escrowsInEscrow;

	private bool _hasOwnership = true;

	public DisposalEscrow(string owner)
	{
		_owner = owner;
		_disposables = new ConcurrentBag<IDisposable>();
		_lastDisposables = new ConcurrentBag<IDisposable>();
		_escrowsInEscrow = new ConcurrentBag<DisposalEscrow>();
		_refCounter = new RefCounter();
	}

	public DisposalEscrow()
		: this("DisposalEscrow")
	{
	}

	private DisposalEscrow(DisposalEscrow original)
	{
		_refCounter = original._refCounter;
		_owner = original._owner;
		_disposables = original._disposables;
		_lastDisposables = original._lastDisposables;
		_hasOwnership = false;
	}

	public void Add(IDisposable disposable)
	{
		ThrowIfDisposed();
		if (disposable != null)
		{
			_disposables.Add(disposable);
		}
	}

	public void AddLast(IDisposable disposable)
	{
		ThrowIfDisposed();
		if (disposable != null)
		{
			_lastDisposables.Add(disposable);
		}
	}

	public void Add(object disposable)
	{
		ThrowIfDisposed();
		if (disposable != null)
		{
			if (disposable is IDisposable item)
			{
				_disposables.Add(item);
				return;
			}
			Log.WriteTag(9193434u, Log.Tag.Memory, Log.Level.Error, "non-IDisposable object {0} added to DisposalEscrow wasn't a com object", disposable.GetType().ToString());
		}
	}

	public void Add(params IDisposable[] disposablesToAdd)
	{
		if (disposablesToAdd != null)
		{
			foreach (IDisposable disposable in disposablesToAdd)
			{
				Add(disposable);
			}
		}
	}

	public void Add(params object[] disposablesToAdd)
	{
		if (disposablesToAdd != null)
		{
			foreach (object disposable in disposablesToAdd)
			{
				Add(disposable);
			}
		}
	}

	public void AddRange(IEnumerable<IDisposable> collection)
	{
		ThrowIfDisposed();
		foreach (IDisposable item in collection)
		{
			_disposables.Add(item);
		}
	}

	public void Release()
	{
		if (_disposables == null)
		{
			return;
		}
		lock (_escrowsInEscrow)
		{
			foreach (DisposalEscrow item in _escrowsInEscrow)
			{
				item.GrantOwnership();
			}
			_disposables = null;
			_lastDisposables = null;
			_refCounter.Decrement();
		}
	}

	public DisposalEscrow Transfer(string newOwner)
	{
		DisposalEscrow result = TransferOnRelease(newOwner);
		Release();
		return result;
	}

	public DisposalEscrow TransferOnRelease(string newOwner)
	{
		DisposalEscrow disposalEscrow = new DisposalEscrow(this);
		disposalEscrow._owner = _owner + "->" + newOwner;
		lock (_escrowsInEscrow)
		{
			_escrowsInEscrow.Add(disposalEscrow);
			return disposalEscrow;
		}
	}

	public DisposalEscrow AddReference()
	{
		return AddReference(string.Empty);
	}

	public DisposalEscrow AddReference(string newOwner)
	{
		DisposalEscrow disposalEscrow = new DisposalEscrow(this);
		disposalEscrow._owner = _owner + "->+" + newOwner;
		disposalEscrow.GrantOwnership();
		return disposalEscrow;
	}

	public void Dispose()
	{
		if (_disposables == null || !_hasOwnership)
		{
			return;
		}
		if (_refCounter.Decrement() <= 0)
		{
			foreach (IDisposable disposable in _disposables)
			{
				if (disposable != null && disposable != this)
				{
					try
					{
						disposable.Dispose();
					}
					catch (Exception ex)
					{
						Log.WriteTag(9193435u, Log.Tag.Memory, Log.Level.Error, "{0}.Dispose() threw an exception. {1}", _owner, ex.ToString());
					}
				}
			}
			foreach (IDisposable lastDisposable in _lastDisposables)
			{
				if (lastDisposable != null && lastDisposable != this)
				{
					try
					{
						lastDisposable.Dispose();
					}
					catch (Exception ex2)
					{
						Log.WriteTag(9193436u, Log.Tag.Memory, Log.Level.Error, "{0}.Dispose() threw an exception. {1}", _owner, ex2.ToString());
					}
				}
			}
		}
		_disposables = null;
		_lastDisposables = null;
	}

	public void ThrowIfDisposed()
	{
		if (_disposables == null)
		{
			throw new ObjectDisposedException(_owner);
		}
	}

	private void GrantOwnership()
	{
		if (_hasOwnership)
		{
			throw new InvalidOperationException("escrow ownership cannot be granted twice");
		}
		_refCounter.Increment();
		_hasOwnership = true;
	}
}
