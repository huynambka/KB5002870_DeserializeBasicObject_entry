using System;

namespace Cobalt.Base;

public sealed class DisposalHolder<T> : IDisposable where T : IDisposable
{
	private readonly T _object;

	private bool _hasOwnership;

	public T Object => _object;

	public DisposalHolder(T obj)
	{
		_object = obj;
		_hasOwnership = true;
	}

	public void CancelOwnership()
	{
		_hasOwnership = false;
	}

	public void Dispose()
	{
		if (_hasOwnership && Object != null)
		{
			Object.Dispose();
		}
	}

	public static implicit operator T(DisposalHolder<T> disposalHolder)
	{
		return disposalHolder.Object;
	}
}
